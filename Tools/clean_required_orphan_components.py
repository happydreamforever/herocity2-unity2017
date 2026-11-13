"""Clean two empty orphan components with source/scene evidence and backups."""
import hashlib
import json
import math
import re
from pathlib import Path
import UnityPy
from repair_stale_avatar_references import yaml_objects

ROOT = Path(__file__).resolve().parents[1]


def active_code(text):
    text = re.sub(r'/\*.*?\*/', '', text, flags=re.S)
    return '\n'.join(line for line in text.splitlines() if not line.lstrip().startswith('//'))


def main():
    report_path = ROOT / 'Migration/required-orphan-component-cleanup.json'
    assert not report_path.exists()
    source = ROOT / 'Assets/Scripts/UI/MagicTower/InitToMagicTower.cs'
    original = ROOT.parent / 'coh2/extracted/full/Client/Assets/Scripts/UI/MagicTower/InitToMagicTower.cs'
    try: original_text=original.read_text(encoding='utf-8-sig')
    except UnicodeDecodeError: original_text=original.read_text(encoding='gb18030')
    assert not active_code(source.read_text()).strip() and not active_code(original_text).strip()
    assert source.read_text()==original_text
    for script in (ROOT / 'Assets').rglob('*.cs'):
        assert not re.search(r'\bInitToMagicTower\b', active_code(script.read_text(errors='replace'))), script
    level = ROOT.parent / 'coh2/extracted/full/fwd/HC2_neiwang/HeroCity2_Data/level1'
    env = UnityPy.load(str(level));file=env.objects[0].assets_file
    floors=[o.read_typetree() for o in env.objects if o.type.name=='GameObject' and o.read_typetree()['m_Name']=='Floor']
    assert len(floors)==1 and sorted(k for k,_ in floors[0]['m_Component'])==[4,23,33,65]
    collider=file.objects[next(p['m_PathID'] for k,p in floors[0]['m_Component'] if k==65)].read_typetree()
    specs=[('Assets/Resources/UI/Prefab/MagicTowerPanel.prefab','8cd9c9fd9c487854889b21fc6c0894e5',
            'Original and migrated class source are fully commented out; no active source reference exists'),
           ('Assets/Prefabs/Maps/Terrain/Floor.prefab','8dddc60e53271104f821104849a0295e',
            'Shipped Floor has the same four working component types and matching collider geometry, with no MonoBehaviour')]
    rows,plans=[],[]
    header={'m_ObjectHideFlags','m_PrefabParentObject','m_PrefabInternal','m_GameObject','m_Enabled',
            'm_EditorHideFlags','m_Script','m_Name','m_EditorClassIdentifier'}
    for asset,guid,reason in specs:
        before=(ROOT/asset).read_text();parts,objects=yaml_objects(before)
        missing=[(oid,d,i) for oid,(k,d,i) in objects.items() if k==114 and d['m_Script'].get('guid')==guid]
        assert len(missing)==1
        oid,data,index=missing[0];assert set(data)<=header and not data.get('m_Name')
        go_id=data['m_GameObject']['fileID'];go=objects[go_id][1]
        if guid.startswith('8ddd'):
            assert go['m_Name']=='Floor'
            assert sorted(int(k) for item in go['m_Component'] for k in item)==[4,23,33,65,114]
            actual=next(d for k,d,_ in objects.values() if k==65)
            for field in ('m_Size','m_Center'):
                assert all(math.isclose(actual[field][axis],collider[field][axis],rel_tol=1e-6,abs_tol=1e-6) for axis in ('x','y','z'))
            assert actual['m_IsTrigger']==collider['m_IsTrigger'] and actual['m_Enabled']==collider['m_Enabled']
        parts[objects[go_id][2]],count=re.subn(r'^  - 114: \{fileID: '+str(oid)+r'\}\n','',parts[objects[go_id][2]],flags=re.M)
        assert count==1;parts[index]=''
        after=''.join(parts);backup=ROOT/'Migration/before-required-orphan-cleanup'/asset;assert not backup.exists()
        plans.append((asset,before,after,backup));rows.append({'asset':asset,'component_file_id':oid,'game_object_file_id':go_id,'script_guid':guid,'reason':reason})
    for asset,before,after,backup in plans:
        backup.parent.mkdir(parents=True,exist_ok=True);backup.write_text(before);(ROOT/asset).write_text(after)
    report_path.write_text(json.dumps({'rows':rows,'disabled_source_sha256':hashlib.sha256(source.read_bytes()).hexdigest(),
                                      'original_scene':str(level),'native_verification_pending':True},indent=2)+'\n')
    print('Removed two empty orphan components; working components and fields retained')


if __name__=='__main__': main()
