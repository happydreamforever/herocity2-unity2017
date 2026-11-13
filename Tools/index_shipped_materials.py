"""Index shipped material property pointers without decoding or replacing art."""
import gc
import json
import re
from pathlib import Path
import UnityPy

root=Path(__file__).resolve().parents[1]
player=root.parent/'coh2/extracted/full/fwd/HC2_neiwang/HeroCity2_Data'
default=UnityPy.load(str(player/'Resources/unity default resources'))
defaults=default.objects[0].assets_file
shader_names={}
def shader_name(file,pointer):
    if not pointer['m_PathID']:return 'missing'
    owner=file
    if pointer['m_FileID']:
        external=file.externals[pointer['m_FileID']-1].path.lower()
        if 'unity default resources' not in external:return 'external:'+external
        owner=defaults
    key=(id(owner),pointer['m_PathID'])
    if key not in shader_names:
        obj=owner.objects.get(pointer['m_PathID'])
        if obj is None:return 'unavailable'
        tree=obj.read_typetree();match=re.search(r'Shader\s+"([^"]+)"',tree.get('m_Script',''))
        shader_names[key]=match[1] if match else tree.get('m_Name','')
    return shader_names[key]

manifest=json.loads((root/'Migration/bundles.json').read_text())
files=[player/'resources.assets']+sorted(player.glob('sharedassets*.assets'))+sorted(player.glob('level*'))
original=root.parent/'coh2/extracted/full/Client/Assets/StreamingAssets'
files.extend(original/r['output'] for r in manifest['rows'])
rows=[]
def properties_map(values):
    return {(k['name'] if isinstance(k,dict) else k):v for k,v in values}
for index,path in enumerate(files):
    env=UnityPy.load(str(path))
    # Cache only within this environment; Python may reuse object identities.
    shader_names={}
    for obj in env.objects:
        if obj.type.name!='Material':continue
        tree=obj.read_typetree();properties=tree['m_SavedProperties']
        rows.append({'source':str(path),'file_id':obj.path_id,'name':tree['m_Name'],
                     'shader':shader_name(obj.assets_file,tree['m_Shader']),
                     'textures':properties_map(properties['m_TexEnvs']),
                     'floats':properties_map(properties['m_Floats']),'colors':properties_map(properties['m_Colors'])})
    del env
    if index%20==0:
        gc.collect();print('Indexed',index+1,'of',len(files),'files;',len(rows),'materials',flush=True)
(root/'Verification/shipped-material-index.json').write_text(json.dumps({'rows':rows},indent=2)+'\n')
print('Material index complete:',len(rows))
