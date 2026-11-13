"""Null dangling texture slots unused by source shaders and all shipped variants."""
import json
import re
from pathlib import Path
from repair_stale_avatar_references import yaml_objects

ROOT=Path(__file__).resolve().parents[1]


def texenvs(material):
    values=material['m_SavedProperties']['m_TexEnvs']
    if isinstance(values,list): return [(k,v) for item in values for k,v in item.items()]
    if not values:return []
    entries=values['data']
    if isinstance(entries,dict):entries=[entries]
    return [(item['first']['name'],item['second']) for item in entries]


def main():
    report_path=ROOT/'Migration/unused-material-texture-cleanup.json'
    previous=json.loads(report_path.read_text()) if report_path.exists() else {'rows':[]}
    missing=json.loads((ROOT/'Verification/asset-reference-audit.json').read_text())['required_missing_guids']
    current=json.loads((ROOT/'Verification/material-source-audit.json').read_text());assert not current['errors']
    shipped=json.loads((ROOT/'Verification/shipped-material-index.json').read_text())['rows']
    code='\n'.join(p.read_text(errors='replace') for p in (ROOT/'Assets').rglob('*.cs'))
    rows,plans=[],[]
    for row in current['rows']:
        before=(ROOT/row['asset']).read_text();_,objects=yaml_objects(before)
        material=next(d for k,d,_ in objects.values() if k==21)
        variants=[v for v in shipped if v['name']==row['name']]
        after=before
        for prop,entry in texenvs(material):
            guid=entry['m_Texture'].get('guid')
            if guid not in missing or prop in row['properties']:continue
            if not variants or any(prop in v['textures'] for v in variants):continue
            # No runtime script refers to this property, including shader swaps.
            if prop in code:
                # Generic scripts mention _MainTex, but a procedural shader with
                # no texture slots and identical texture-free shipped variants
                # cannot sample this unresolved saved pointer.
                if prop!='_MainTex' or any(v['textures'] or v['shader']!=row['shader'] for v in variants):continue
            pattern=r'\{fileID: 2800000,\s*guid: '+guid+r',\s*type: 3\}'
            after,count=re.subn(pattern,'{fileID: 0}',after);assert count>=1
            rows.append({'asset':row['asset'],'property':prop,'old_guid':guid,'source_shader':row['shader'],
                         'shipped_materials':[{'source':v['source'],'file_id':v['file_id'],'shader':v['shader']} for v in variants],
                         'reason':'Property is absent from the active shader, all shipped material texture tables, and runtime script references'})
        if after!=before:
            backup=ROOT/'Migration/before-unused-material-texture-cleanup'/row['asset'];assert not backup.exists()
            plans.append((row['asset'],before,after,backup))
    for asset,before,after,backup in plans:
        backup.parent.mkdir(parents=True,exist_ok=True);backup.write_text(before);(ROOT/asset).write_text(after)
    report_path.write_text(json.dumps({'rows':previous['rows']+rows,'native_verification_pending':bool(rows) or previous.get('native_verification_pending',False)},indent=2)+'\n')
    print('Cleared unused saved texture slots:',len(rows))


if __name__=='__main__':main()
