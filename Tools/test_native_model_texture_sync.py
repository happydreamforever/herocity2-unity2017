"""Exercise the real FFmpeg/YAML synchronization tool without game assets."""
import json
from pathlib import Path
import struct
import subprocess
import tempfile
import unittest
import zlib

import sync_native_model_texture as sync


def png(path, width, height, pixels):
    def chunk(kind, data):
        return struct.pack(">I", len(data)) + kind + data + struct.pack(">I", zlib.crc32(kind + data) & 0xffffffff)
    rows = b"".join(b"\0" + pixels[y * width * 4:(y + 1) * width * 4] for y in range(height))
    path.write_bytes(b"\x89PNG\r\n\x1a\n" + chunk(b"IHDR", struct.pack(">IIBBBBB", width, height, 8, 6, 0, 0, 0)) +
                     chunk(b"IDAT", zlib.compress(rows)) + chunk(b"IEND", b""))


class TextureSyncTests(unittest.TestCase):
    def setUp(self):
        self.temp = tempfile.TemporaryDirectory()
        self.root = Path(self.temp.name)
        (self.root / "Assets").mkdir()
        self.asset = self.root / "Assets/model.asset"
        self.original = ("%YAML 1.1\n%TAG !u! tag:unity3d.com,2011:\n"
                         "--- !u!21 &2\nMaterial:\n  m_Name: body\n  m_Texture: {fileID: 4}\n"
                         "--- !u!28 &4\nTexture2D:\n  m_Name: body\n  m_Width: 2\n  m_Height: 2\n"
                         "  m_CompleteImageSize: 32\n  m_TextureFormat: 12\n  m_MipCount: 2\n"
                         "  m_ImageCount: 1\n  m_TextureDimension: 2\n  m_ColorSpace: 1\n"
                         "  m_TextureSettings:\n    m_FilterMode: 1\n  image data: 32\n"
                         "  _typelessdata: " + "ab" * 32 + "\n"
                         "  m_StreamData:\n    offset: 0\n    size: 0\n    path: \n"
                         "--- !u!28 &5\nTexture2D:\n  m_Name: shadow\n  _typelessdata: 00deadbeef\n"
                         "--- !u!43 &7\nMesh:\n  m_Name: immutable mesh\n  m_VertexData: untouched\n").encode()
        self.asset.write_bytes(self.original)
        Path(str(self.asset) + ".meta").write_text("guid: fixed-native-guid\nNativeFormatImporter:\n  mainObjectFileID: 245\n")
        self.image = self.root / "approved.png"
        self.pixels = bytes([255, 0, 0, 255, 0, 255, 0, 255,
                             0, 0, 255, 255, 255, 255, 255, 255])
        png(self.image, 2, 2, self.pixels)
        self.row = {"asset": "Assets/model.asset", "texture_file_id": 4, "image": str(self.image)}

    def tearDown(self):
        self.temp.cleanup()

    def run_recipe(self, name, rows=None, apply=False):
        recipe = self.root / (name + "-recipe.json")
        recipe.write_text(json.dumps({"rows": rows if rows is not None else [self.row]}))
        return sync.run(self.root, recipe, self.root / (name + ".json"), apply,
                        self.root / (name + "-backups") if apply else None)

    def test_dry_run_protects_assets_objects_meta_and_orientation(self):
        meta = Path(str(self.asset) + ".meta").read_bytes()
        result = self.run_recipe("dry")
        self.assertEqual(self.asset.read_bytes(), self.original)
        self.assertEqual(Path(str(self.asset) + ".meta").read_bytes(), meta)
        row = result["rows"][0]
        after = Path(row["candidate_asset"]).read_bytes()
        original_objects, updated_objects = sync.objects(self.original), sync.objects(after)
        self.assertEqual(set(original_objects), set(updated_objects))
        for identity in [(21, 2), (28, 5), (43, 7)]:
            self.assertEqual(original_objects[identity][2], updated_objects[identity][2])
        block = updated_objects[(28, 4)][2]
        samples = bytes.fromhex(sync.field(block, "_typelessdata").decode())
        self.assertEqual(samples[:16], self.pixels[8:] + self.pixels[:8])
        self.assertEqual(len(samples), 20)
        self.assertEqual(sync.field(block, "m_TextureFormat"), b"4")
        self.assertEqual([(m["width"], m["height"], m["bytes"]) for m in row["mips"]], [(2, 2, 16), (1, 1, 4)])

    def test_apply_backs_up_native_and_tga_with_identical_metas(self):
        tga = self.root / "Assets/body.tga"
        subprocess.run(["ffmpeg", "-v", "error", "-i", str(self.image), "-pix_fmt", "bgra", str(tga)], check=True)
        Path(str(tga) + ".meta").write_text("guid: fixed-tga-guid\nTextureImporter: {}\n")
        self.row["source_texture"] = "Assets/body.tga"
        source_before = tga.read_bytes()
        metas = [Path(str(p) + ".meta").read_bytes() for p in [self.asset, tga]]
        result = self.run_recipe("apply", apply=True)
        self.assertEqual(result["status"], "applied")
        self.assertNotEqual(self.asset.read_bytes(), self.original)
        self.assertEqual((self.root / "apply-backups/Assets/model.asset").read_bytes(), self.original)
        self.assertEqual((self.root / "apply-backups/Assets/body.tga").read_bytes(), source_before)
        self.assertEqual([Path(str(p) + ".meta").read_bytes() for p in [self.asset, tga]], metas)
        self.assertEqual(sync.rgba(tga, 2, 2), self.pixels)

    def test_wrong_dimensions_and_missing_object_do_not_mutate(self):
        bad = self.root / "wrong.png"
        png(bad, 1, 1, bytes([3, 4, 5, 255]))
        with self.assertRaisesRegex(ValueError, "exact native dimensions"):
            self.run_recipe("wrong", [dict(self.row, image=str(bad))], True)
        with self.assertRaisesRegex(ValueError, "file ID is absent"):
            self.run_recipe("missing", [dict(self.row, texture_file_id=99)], True)
        self.assertEqual(self.asset.read_bytes(), self.original)

    def test_distinct_route_bases_preserve_their_approved_pixels(self):
        # Native DXT-decoded samples can differ from the original TGA samples.
        ordinary = self.root / "ordinary-approved.png"
        ordinary_pixels = bytes([251, 2, 3, 255]) + self.pixels[4:]
        png(ordinary, 2, 2, ordinary_pixels)
        tga = self.root / "Assets/body.tga"
        subprocess.run(["ffmpeg", "-v", "error", "-i", str(self.image), "-pix_fmt", "bgra", str(tga)], check=True)
        Path(str(tga) + ".meta").write_text("guid: fixed-tga-guid\nTextureImporter: {}\n")
        self.row.update(source_texture="Assets/body.tga", source_image=str(ordinary))
        result = self.run_recipe("distinct", apply=True)
        self.assertFalse(result["rows"][0]["ordinary_and_native_image_are_same"])
        self.assertEqual(sync.rgba(tga, 2, 2), ordinary_pixels)
        block = sync.objects(self.asset.read_bytes())[(28, 4)][2]
        native = bytes.fromhex(sync.field(block, "_typelessdata").decode())
        self.assertEqual(native[:16], self.pixels[8:] + self.pixels[:8])

    def test_later_invalid_recipe_row_prevents_earlier_writes(self):
        with self.assertRaisesRegex(ValueError, "file ID is absent"):
            self.run_recipe("two", [self.row, dict(self.row, texture_file_id=99)], True)
        self.assertEqual(self.asset.read_bytes(), self.original)
        self.assertFalse((self.root / "two-backups").exists())

    def test_external_stream_and_duplicate_asset_are_rejected(self):
        external = self.original.replace(b"    path: \n", b"    path: library/stream.resS\n")
        self.asset.write_bytes(external)
        with self.assertRaisesRegex(ValueError, "External Texture2D"):
            self.run_recipe("external", apply=True)
        self.assertEqual(self.asset.read_bytes(), external)
        self.asset.write_bytes(self.original)
        with self.assertRaisesRegex(ValueError, "more than once"):
            self.run_recipe("duplicate", [self.row, self.row], True)
        self.assertEqual(self.asset.read_bytes(), self.original)


if __name__ == "__main__":
    unittest.main(verbosity=2)
