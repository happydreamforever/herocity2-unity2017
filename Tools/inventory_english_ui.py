"""Read-only inventory of serialized labels and OCR text in source UI atlases.

OCR is local. The optional rapidocr-onnxruntime dependency is a tooling dependency,
not part of the game. Source images and asset files are never modified.
"""
import argparse
import collections
import json
from pathlib import Path
import re
import yaml

ROOT = Path(__file__).resolve().parents[1]
CJK = re.compile(r"[\u3400-\u9fff]")

def atlas_records():
    guids = {}
    for p in (ROOT / 'Assets').rglob('*.meta'):
        m = re.search(r'(?m)^guid: ([0-9a-f]{32})', p.read_text(errors='replace'))
        if m:
            guids[m[1]] = p.with_suffix('')
    atlas_guid = re.search(r'(?m)^guid: (\w+)', (ROOT / 'Assets/Extends/NGUI/Scripts/UI/UIAtlas.cs.meta').read_text())[1]
    result = []
    for path in (ROOT / 'Assets').rglob('*.prefab'):
        source = path.read_text(errors='replace')
        if atlas_guid not in source:
            continue
        source = re.sub(r'^%.*\n', '', source, flags=re.M)
        source = re.sub(r'^--- !u!.*$', '---', source, flags=re.M)
        for doc in yaml.safe_load_all(source):
            if not doc or 'MonoBehaviour' not in doc:
                continue
            obj = doc['MonoBehaviour']
            if obj.get('m_Script', {}).get('guid') != atlas_guid or not obj.get('sprites'):
                continue
            mat = guids.get(obj.get('material', {}).get('guid'))
            image = None
            if mat and mat.is_file():
                m = re.search(r'- _MainTex:\s+m_Texture: \{fileID: [^,]+, guid: ([0-9a-f]{32})', mat.read_text(errors='replace'))
                if m:
                    image = guids.get(m[1])
            if image is None or image.suffix.lower() not in ('.png', '.jpg', '.jpeg', '.tga', '.bmp'):
                image = path.with_suffix('.png')
            raw_names = re.findall(r'(?m)^  - name: (.*)$', source)
            if len(raw_names) == len(obj['sprites']):
                for sprite, name in zip(obj['sprites'], raw_names):
                    sprite['name'] = yaml.safe_load(name) if name[:1] in ('\"', chr(39)) else name
            result.append({'atlas': path.stem, 'asset': str(path.relative_to(ROOT)), 'image': str(image.relative_to(ROOT)), 'image_exists': image.is_file(), 'sprites': obj['sprites']})
    return result

def serialized_labels():
    labels = collections.defaultdict(set)
    for path in (ROOT / 'Assets').rglob('*'):
        if not path.is_file() or path.suffix not in ('.prefab', '.unity', '.asset'):
            continue
        with path.open('rb') as stream:
            if not stream.read(12).startswith(b'%YAML'):
                continue
        for value in re.findall(r'(?m)^  mText: (.+)$', path.read_text(errors='replace')):
            try:
                text = yaml.safe_load(value)
            except yaml.YAMLError:
                continue
            if isinstance(text, str) and CJK.search(text):
                labels[text].add(str(path.relative_to(ROOT)))
    return [{'source': k, 'assets': sorted(v)} for k, v in sorted(labels.items())]

def main():
    p = argparse.ArgumentParser(description=__doc__)
    p.add_argument('--output', type=Path, required=True)
    p.add_argument('--ocr', action='store_true')
    args = p.parse_args()
    result = {'scope': 'Source UIAtlas prefab images and YAML UILabel.mText fields; binary recovered graphs need native audit.', 'serialized_labels': serialized_labels(), 'atlases': atlas_records(), 'ocr': []}
    if args.ocr:
        import numpy as np
        from PIL import Image
        from rapidocr_onnxruntime import RapidOCR
        engine = RapidOCR(intra_op_num_threads=2, inter_op_num_threads=1)
        for atlas in result['atlases']:
            if not atlas['image_exists']:
                continue
            image = Image.open(ROOT / atlas['image']).convert('RGBA')
            canvas = Image.new('RGBA', image.size, (24, 24, 24, 255))
            canvas.alpha_composite(image)
            found, _ = engine(np.asarray(canvas.convert('RGB')))
            for box, text, confidence in found or []:
                if not CJK.search(text):
                    continue
                x0 = min(v[0] for v in box); x1 = max(v[0] for v in box)
                y0 = min(v[1] for v in box); y1 = max(v[1] for v in box)
                cx, cy = (x0+x1)/2, (y0+y1)/2
                sprites = []
                for sprite in atlas['sprites']:
                    r = sprite['outer']
                    if r['x'] <= cx <= r['x']+r['width'] and r['y'] <= cy <= r['y']+r['height']:
                        sprites.append(sprite['name'])
                result['ocr'].append({'atlas': atlas['atlas'], 'image': atlas['image'], 'source': text, 'confidence': float(confidence), 'sprites': sprites, 'box': box})
            args.output.parent.mkdir(parents=True, exist_ok=True)
            args.output.write_text(json.dumps(result, indent=2, ensure_ascii=False)+'\n')
            print(json.dumps({'atlas': atlas['atlas'], 'ocr_regions': len(found or [])}), flush=True)
    args.output.parent.mkdir(parents=True, exist_ok=True)
    args.output.write_text(json.dumps(result, indent=2, ensure_ascii=False)+'\n')
    print(json.dumps({'atlases': len(result['atlases']), 'serialized_chinese_labels': len(result['serialized_labels']), 'chinese_ocr_regions': len(result['ocr'])}))

if __name__ == '__main__':
    main()
