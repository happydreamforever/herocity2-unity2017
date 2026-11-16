"""Prepare/review or apply an approved image to a recovered model Texture2D.

Only FFmpeg converts/flips/scales image samples. Python serializes their RGBA32
mip chain into one existing YAML Texture2D; GUIDs, file IDs, materials, meshes,
animations and other textures are preserved byte for byte. Default is a dry run.
This does not approve clothing, UV placement, alpha coverage or rendered results.
An optional source_texture is an existing ordinary TGA. source_image can name a
separately approved composite over that TGA's original pixels, so compression
differences between the two original routes need not alter protected regions.
"""
import argparse
import hashlib
import json
import math
import os
from pathlib import Path
import re
import shutil
import subprocess
import tempfile


HEADER = re.compile(rb"(?m)^--- !u!(\d+) &(-?\d+)(?: stripped)?\r?\n")
CHANGED = ("m_CompleteImageSize", "m_TextureFormat", "image data", "_typelessdata")


def sha(data):
    return hashlib.sha256(data).hexdigest()


def checked_path(root, value, suffixes):
    path = (root / value).resolve()
    if not path.is_relative_to(root / "Assets") or path.suffix.lower() not in suffixes:
        raise ValueError("Expected an existing in-project asset: " + value)
    if not path.is_file() or not Path(str(path) + ".meta").is_file():
        raise ValueError("Asset and existing meta are required: " + value)
    return path


def dimensions(path):
    command = ["ffprobe", "-v", "error", "-select_streams", "v:0", "-show_entries",
               "stream=width,height", "-of", "json", str(path)]
    stream = json.loads(subprocess.run(command, check=True, capture_output=True).stdout)["streams"]
    if len(stream) != 1:
        raise ValueError("Expected exactly one image: " + str(path))
    return stream[0]["width"], stream[0]["height"]


def rgba(path, width, height, flip=False):
    filters = "scale=%d:%d:flags=lanczos,format=rgba" % (width, height)
    if flip:
        filters += ",vflip"
    command = ["ffmpeg", "-hide_banner", "-loglevel", "error", "-nostdin", "-threads", "1",
               "-i", str(path), "-vf", filters, "-frames:v", "1", "-threads", "1",
               "-f", "rawvideo", "-pix_fmt", "rgba", "pipe:1"]
    data = subprocess.run(command, check=True, capture_output=True).stdout
    if len(data) != width * height * 4:
        raise ValueError("FFmpeg returned the wrong RGBA size")
    return data


def field(block, key):
    matches = re.findall(rb"(?m)^  " + re.escape(key.encode()) + rb": ([^\r\n]*)", block)
    if len(matches) != 1:
        raise ValueError("Expected exactly one Texture2D field: " + key)
    return matches[0]


def replace_field(block, key, value):
    expression = rb"(?m)^(  " + re.escape(key.encode()) + rb": )[^\r\n]*"
    result, count = re.subn(expression, lambda m: m[1] + str(value).encode(), block)
    if count != 1:
        raise ValueError("Expected exactly one replacement: " + key)
    return result


def objects(data):
    found = list(HEADER.finditer(data))
    result = {}
    for index, match in enumerate(found):
        key = (int(match[1]), int(match[2]))
        if key in result:
            raise ValueError("Duplicate serialized object identity")
        end = found[index + 1].start() if index + 1 < len(found) else len(data)
        result[key] = (match.start(), end, data[match.start():end])
    return result


def prepare(root, row, output):
    asset = checked_path(root, row["asset"], {".asset"})
    image = Path(row["image"]).resolve()
    if not image.is_file():
        raise ValueError("Approved image does not exist: " + str(image))
    before = asset.read_bytes()
    if not before.startswith(b"%YAML"):
        raise ValueError("Only already-upgraded Unity YAML assets are supported")
    identity = (28, int(row["texture_file_id"]))
    prior = objects(before)
    if identity not in prior:
        raise ValueError("Requested Texture2D file ID is absent")
    start, end, block = prior[identity]
    if not block.splitlines()[1:2] == [b"Texture2D:"]:
        raise ValueError("Target is not a Texture2D")
    width, height = int(field(block, "m_Width")), int(field(block, "m_Height"))
    count = int(field(block, "m_MipCount"))
    if count not in (1, int(math.log2(max(width, height))) + 1):
        raise ValueError("Only one mip or a complete original mip chain is supported")
    if dimensions(image) != (width, height):
        raise ValueError("Approved image must have exact native dimensions; normalize/review it first")
    if int(field(block, "m_TextureDimension")) != 2 or int(field(block, "m_ImageCount")) != 1:
        raise ValueError("Only a single ordinary 2D texture is supported")
    if re.search(rb"(?m)^    path: (?!['\"]?['\"]?\s*$).+", block):
        raise ValueError("External Texture2D stream data is not supported")
    stream_size = re.search(rb"(?ms)^  m_StreamData:\r?\n(?:(?!^  \S).)*?^    size: (\d+)", block)
    if stream_size and int(stream_size[1]) != 0:
        raise ValueError("External Texture2D stream data is not supported")
    original_pixels = bytes.fromhex(field(block, "_typelessdata").decode())
    if len(original_pixels) != int(field(block, "m_CompleteImageSize")):
        raise ValueError("Original texture payload length is inconsistent")
    if int(field(block, "image data")) != len(original_pixels):
        raise ValueError("Original image data field differs from payload length")
    levels, payload = [], bytearray()
    for level in range(count):
        w, h = max(1, width >> level), max(1, height >> level)
        samples = rgba(image, w, h, True)
        levels.append({"level": level, "width": w, "height": h,
                       "offset": len(payload), "bytes": len(samples), "sha256": sha(samples)})
        payload.extend(samples)
    after_block = block
    for key, value in (("m_CompleteImageSize", len(payload)), ("m_TextureFormat", 4),
                       ("image data", len(payload)), ("_typelessdata", payload.hex())):
        after_block = replace_field(after_block, key, value)
    left, right = block, after_block
    for key in CHANGED:
        left, right = replace_field(left, key, "REVIEWED"), replace_field(right, key, "REVIEWED")
    if left != right:
        raise ValueError("A protected Texture2D field changed")
    after = before[:start] + after_block + before[end:]
    current = objects(after)
    if set(prior) != set(current) or any(prior[k][2] != current[k][2] for k in prior if k != identity):
        raise ValueError("A different serialized object changed")
    name = field(block, "m_Name").decode()
    token = "%s-%d-%s" % (asset.stem, identity[1], sha(str(asset).encode())[:10])
    proposal = output / (token + ".asset")
    proposal.write_bytes(after)
    raw = output / (token + ".rgba")
    raw.write_bytes(payload)
    pending = [(asset, before, after)]
    source = None
    source_image = None
    if row.get("source_texture"):
        source = checked_path(root, row["source_texture"], {".tga"})
        source_image = Path(row.get("source_image", image)).resolve()
        if not source_image.is_file() or dimensions(source_image) != (width, height):
            raise ValueError("Approved ordinary-source image must match native dimensions")
        if dimensions(source) != (width, height):
            raise ValueError("Ordinary TGA must match native texture dimensions")
        tga = output / (token + ".tga")
        subprocess.run(["ffmpeg", "-hide_banner", "-loglevel", "error", "-nostdin", "-y",
                        "-i", str(source_image), "-frames:v", "1", "-c:v", "targa", "-pix_fmt", "bgra", str(tga)],
                       check=True, capture_output=True)
        if rgba(tga, width, height) != rgba(source_image, width, height):
            raise ValueError("TGA conversion changed the approved level-zero pixels")
        pending.append((source, source.read_bytes(), tga.read_bytes()))
    metas = [(Path(str(p) + ".meta"), Path(str(p) + ".meta").read_bytes()) for p, _, _ in pending]
    proof = {"asset": str(asset.relative_to(root)), "texture_file_id": identity[1], "name": name,
             "width": width, "height": height, "mip_count": count, "mips": levels,
             "approved_image": str(image), "approved_image_sha256": sha(image.read_bytes()),
             "original_asset_sha256": sha(before), "candidate_asset_sha256": sha(after),
             "original_format": int(field(block, "m_TextureFormat")), "candidate_format": 4,
             "payload_bytes": len(payload), "payload_sha256": sha(payload),
             "serialized_objects": len(prior), "other_objects_byte_identical": True,
             "unchanged_objects": [{"type": k[0], "file_id": k[1], "sha256": sha(prior[k][2])}
                                   for k in sorted(prior) if k != identity],
             "protected_texture_fields_byte_identical": True, "changed_texture_fields": list(CHANGED),
             "meta_sha256": [{"asset": str(p.relative_to(root)), "sha256": sha(data)} for p, data in metas],
             "source_texture": str(source.relative_to(root)) if source else None,
             "ordinary_tga_level_zero_exact": bool(source), "candidate_asset": str(proposal),
             "ordinary_approved_image": str(source_image) if source_image else None,
             "ordinary_approved_image_sha256": sha(source_image.read_bytes()) if source_image else None,
             "ordinary_and_native_image_are_same": source_image == image if source_image else None,
             "source_texture_sha256": sha(source.read_bytes()) if source else None}
    return pending, metas, proof


def run(root, recipe, report, apply=False, backup=None):
    root = Path(root).resolve()
    report = Path(report).resolve()
    if report.is_relative_to(root / "Assets"):
        raise ValueError("Evidence/candidates must be outside Assets")
    if report.exists():
        raise ValueError("Use a new evidence report path")
    report.parent.mkdir(parents=True, exist_ok=True)
    output = report.parent / (report.stem + "-candidates")
    output.mkdir(mode=0o700)
    rows = json.loads(Path(recipe).read_text())["rows"]
    if not rows:
        raise ValueError("Recipe must contain at least one explicitly approved texture")
    writes, metas, proofs = [], [], []
    for row in rows:
        changes, protected, proof = prepare(root, row, output)
        writes.extend(changes); metas.extend(protected); proofs.append(proof)
    if len({p for p, _, _ in writes}) != len(writes):
        raise ValueError("A recipe cannot target one asset more than once")
    if apply:
        for entry in Path("/proc").glob("[0-9]*/cmdline"):
            try:
                command = entry.read_bytes().split(b"\0")
            except OSError:
                continue
            if b"-projectPath" in command and os.fsencode(root) in command:
                raise ValueError("Close the project editor before applying texture changes")
        if backup is None:
            raise ValueError("--apply requires a new --backup directory")
        backup = Path(backup).resolve()
        if backup.is_relative_to(root / "Assets"):
            raise ValueError("Backups must be outside Assets")
        backup.mkdir(mode=0o700, parents=True, exist_ok=False)
        for p, before, after in writes:
            if p.read_bytes() != before:
                raise ValueError("Asset changed since preparation: " + str(p))
        for p, data in metas:
            if p.read_bytes() != data:
                raise ValueError("Meta changed since preparation: " + str(p))
        # Prepare every file and back up every original before replacing any.
        staged = []
        try:
            for p, before, after in writes:
                saved = backup / p.relative_to(root)
                saved.parent.mkdir(parents=True, exist_ok=True)
                saved.write_bytes(before)
                shutil.copyfile(str(p) + ".meta", str(saved) + ".meta")
                fd, temp = tempfile.mkstemp(prefix="." + p.name + "-", dir=p.parent)
                with os.fdopen(fd, "wb") as stream:
                    stream.write(after)
                os.chmod(temp, p.stat().st_mode & 0o777)
                staged.append((p, Path(temp)))
            for p, temp in staged:
                os.replace(temp, p)
        finally:
            for _, temp in staged:
                if temp.exists():
                    temp.unlink()
        for p, _, after in writes:
            if p.read_bytes() != after:
                raise ValueError("Written asset differs from reviewed candidate")
    for p, data in metas:
        if p.read_bytes() != data:
            raise ValueError("Meta must remain byte identical")
    result = {"status": "applied" if apply else "dry_run_only", "rows": proofs,
              "scope": "Explicit approved images only; FFmpeg conversion/Lanczos mips/vertical orientation, RGBA32 serialization. No mesh, material, shader, animation, GUID, file-ID or other-texture changes.",
              "native_import_render_build_verified": False,
              "limits": ["Clothing and UV correspondence require independent rendered review.",
                         "RGBA32 intentionally increases texture memory versus original DXT5.",
                         "A full affected bundle and Resources/player rebuild is required.",
                         "Each file replacement is atomic; multi-file replacement is not a filesystem transaction. Originals are backed up before any replacement."],
              "ffmpeg": subprocess.run(["ffmpeg", "-version"], check=True, capture_output=True, text=True).stdout.splitlines()[0]}
    report.write_text(json.dumps(result, indent=2) + "\n")
    return result


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--project", type=Path, default=Path(__file__).resolve().parents[1])
    parser.add_argument("--recipe", type=Path, required=True,
                        help='JSON {"rows":[{"asset":"Assets/...asset","texture_file_id":4,"image":"/native-approved.png","source_texture":"Assets/...tga","source_image":"/ordinary-approved.png"}]}')
    parser.add_argument("--report", type=Path, required=True)
    parser.add_argument("--apply", action="store_true")
    parser.add_argument("--backup", type=Path)
    args = parser.parse_args()
    result = run(args.project, args.recipe, args.report, args.apply, args.backup)
    print(json.dumps({"status": result["status"], "textures": len(result["rows"]), "report": str(args.report)}))


if __name__ == "__main__":
    main()
