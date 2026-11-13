"""Compare NGUI widget fields with the shipped player's exact serialized layout.

Only replace audited dangling pointers with null when the shipped counterpart
has null, and its color, pivot, depth, sprite/rectangle and class match the source.
The decoder validates complete UITexture/UISprite payload lengths and headers.
"""
import json
import math
import re
import struct
from pathlib import Path
import UnityPy
from repair_stale_avatar_references import yaml_objects

ROOT = Path(__file__).resolve().parents[1]
PLAYER = ROOT.parent / 'coh2/extracted/full/fwd/HC2_neiwang/HeroCity2_Data/resources.assets'


def decode(obj, class_name):
    raw = obj.get_raw_data()
    header = obj.read_typetree(check_read=False)
    assert header['m_Name'] == '' and struct.unpack_from('<i', raw, 20)[0] == 0
    assert struct.unpack_from('<ii', raw, 0) == tuple(header['m_GameObject'][k] for k in ('m_FileID', 'm_PathID'))
    assert struct.unpack_from('<ii', raw, 12) == tuple(header['m_Script'][k] for k in ('m_FileID', 'm_PathID'))
    result = {'class': class_name, 'object_id': obj.path_id,
              'mMat': struct.unpack_from('<ii', raw, 24), 'mTex': struct.unpack_from('<ii', raw, 32),
              'mColor': struct.unpack_from('<4f', raw, 40), 'mPivot': struct.unpack_from('<i', raw, 56)[0],
              'mDepth': struct.unpack_from('<i', raw, 60)[0]}
    if class_name == 'UITexture':
        assert len(raw) == 96
        result['mRect'] = struct.unpack_from('<4f', raw, 64)
        result['mTexture'] = struct.unpack_from('<ii', raw, 88)
    else:
        result['mAtlas'] = struct.unpack_from('<ii', raw, 64)
        length = struct.unpack_from('<i', raw, 72)[0]
        assert 0 <= length < 1024
        result['mSpriteName'] = raw[76:76+length].decode('utf8')
        offset = (76 + length + 3) & ~3
        assert len(raw) == offset + 20
        result.update(mFillCenter=bool(raw[offset]), mType=struct.unpack_from('<i', raw, offset+4)[0],
                      mFillDirection=struct.unpack_from('<i', raw, offset+8)[0],
                      mFillAmount=struct.unpack_from('<f', raw, offset+12)[0], mInvert=bool(raw[offset+16]))
    return result


def main():
    report_path = ROOT / 'Migration/widget-null-reference-repair.json'
    assert not report_path.exists()
    env = UnityPy.load(str(PLAYER))
    file = env.objects[0].assets_file
    scripts = UnityPy.load(str(PLAYER.parent / 'sharedassets0.assets')).objects[0].assets_file
    baseline = {}
    def walk(go_id, parent):
        go = file.objects[go_id].read_typetree()
        path = parent + '/' + go['m_Name'] if parent else go['m_Name']
        children = []
        for kind, pointer in go['m_Component']:
            if kind not in (4, 114) or not pointer['m_PathID']: continue
            assert pointer['m_FileID'] == 0
            obj = file.objects[pointer['m_PathID']]
            data = obj.read_typetree(check_read=kind != 114)
            if kind == 4: children = data['m_Children']
            elif data['m_Script']['m_FileID'] == 4:
                name = scripts.objects[data['m_Script']['m_PathID']].read_typetree()['m_ClassName']
                if name in ('UITexture', 'UISprite'): baseline.setdefault(path, []).append(decode(obj, name))
        for p in children:
            transform = file.objects[p['m_PathID']].read_typetree()
            walk(transform['m_GameObject']['m_PathID'], path)
    for obj in env.objects:
        if obj.type.name != 'GameObject': continue
        go = obj.read_typetree()
        if go['m_Name'] not in ('WorldMap', 'MailBox', '210015'): continue
        transform_ptr = next(p for kind, p in go['m_Component'] if kind == 4)
        if file.objects[transform_ptr['m_PathID']].read_typetree()['m_Father']['m_PathID'] == 0:
            walk(obj.path_id, '')
    audit = json.loads((ROOT / 'Verification/scene-prefab-audit.json').read_text())
    targets = [r for r in audit['findings'] if r['component'] in ('UITexture', 'UISprite')]
    script_classes = {}
    for class_name in ('UITexture', 'UISprite'):
        for meta in (ROOT / 'Assets').rglob(class_name + '.cs.meta'):
            guid = re.search(r'^guid: (\w+)', meta.read_text(), re.M)[1]
            script_classes[guid] = class_name
    rows, skipped, plans = [], [], []
    close = lambda a,b: math.isclose(a,b,rel_tol=1e-6,abs_tol=1e-6)
    for asset in sorted({r['asset'] for r in targets}):
        before = (ROOT / asset).read_text()
        parts, objects = yaml_objects(before)
        transforms = {d['m_GameObject']['fileID']: d for k,d,_ in objects.values() if k == 4}
        def path(go_id):
            name = str(objects[go_id][1]['m_Name']); parent = transforms[go_id]['m_Father']['fileID']
            return path(objects[parent][1]['m_GameObject']['fileID']) + '/' + name if parent else name
        for obj_id,(kind,data,index) in objects.items():
            if kind != 114: continue
            source_class = script_classes.get(data['m_Script'].get('guid'))
            if source_class is None: continue
            hierarchy = path(data['m_GameObject']['fileID'])
            findings = [r for r in targets if r['asset'] == asset and r['gameObject'] == hierarchy]
            if not findings: continue
            candidates = [b for b in baseline.get(hierarchy,[]) if b['class'] == source_class]
            if len(candidates) != 1:
                skipped.append({'asset':asset,'hierarchy':hierarchy,'reason':'No unique shipped widget counterpart'});continue
            b = candidates[0]
            assert all(close(data['mColor'][k],v) for k,v in zip(('r','g','b','a'), b['mColor']))
            assert data['mPivot'] == b['mPivot'] and data['mDepth'] == b['mDepth']
            if b['class'] == 'UISprite':
                assert data['mSpriteName'] == b['mSpriteName'], (hierarchy,data['mSpriteName'],b['mSpriteName'])
                for key in ('mFillCenter','mType','mFillDirection','mFillAmount','mInvert'): assert close(data[key],b[key])
            else: assert all(close(data['mRect'][k],v) for k,v in zip(('x','y','width','height'),b['mRect']))
            for finding in findings:
                field = finding['property']
                assert field in ('mMat','mTex','mTexture')
                if b[field] != (0,0):
                    skipped.append({'asset':asset,'hierarchy':hierarchy,'property':field,'reason':'Shipped pointer is non-null'});continue
                parts[index], count = re.subn(r'^  '+field+r': \{[^\n]+\}$','  '+field+': {fileID: 0}',parts[index],flags=re.M)
                assert count == 1
                rows.append({'asset':asset,'hierarchy':hierarchy,'component_file_id':obj_id,'field':field,'shipped_object_id':b['object_id'],'old_reference':data[field]})
        after = ''.join(parts)
        if before != after:
            backup = ROOT / 'Migration/before-widget-reference-repair' / asset
            assert not backup.exists()
            plans.append((asset,before,after,backup))
    for asset,before,after,backup in plans:
        backup.parent.mkdir(parents=True,exist_ok=True);backup.write_text(before);(ROOT/asset).write_text(after)
    report_path.write_text(json.dumps({'rows':rows,'skipped':skipped,'native_verification_pending':True},indent=2)+'\n')
    (ROOT/'Verification/shipped-widget-baseline.json').write_text(json.dumps(baseline,indent=2)+'\n')
    print('Verified widget pointer repairs:',len(rows),'retained:',len(skipped))


if __name__ == '__main__': main()
