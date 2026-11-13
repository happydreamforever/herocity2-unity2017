"""Inspect original player component identities, reading only MonoBehaviour headers.

The old player stripped custom script type trees. We deliberately do not decode
or claim to validate the remaining script-specific field bytes.
"""
import argparse
import json
from pathlib import Path
import UnityPy

parser = argparse.ArgumentParser(description=__doc__)
parser.add_argument('resources', type=Path)
args = parser.parse_args()
root = Path(__file__).resolve().parents[1]
env = UnityPy.load(str(args.resources))
file = env.objects[0].assets_file
targets = {'HeroBackpackPanel', 'HeroPanel', 'HumanGameObject', 'EidolonGameObject',
           'BrutehoodGameObject', 'DeathGameObject', 'barracksPanel', 'WorldMap', 'AudioManager', 'MagicTowerPanel'}
report = []
external_files = {}


def tree(pointer):
    if not pointer['m_PathID']:
        return None
    owner = file
    if pointer['m_FileID']:
        external = file.externals[pointer['m_FileID'] - 1].path
        path = args.resources.parent / Path(external).name
        if not path.is_file():
            raise ValueError('External object requires unresolved file: ' + external)
        if external not in external_files:
            loaded = UnityPy.load(str(path))
            external_files[external] = loaded.objects[0].assets_file
        owner = external_files[external]
    obj = owner.objects[pointer['m_PathID']]
    return obj.read_typetree(check_read=obj.type.name != 'MonoBehaviour')


def walk(go_id, path):
    go = file.objects[go_id].read_typetree()
    path = path + '/' + go['m_Name'] if path else go['m_Name']
    children, scripts = [], []
    for class_id, pointer in go['m_Component']:
        if class_id not in (4, 114):
            continue
        data = tree(pointer)
        if data is None:
            scripts.append({'component_type': class_id, 'pointer': pointer, 'missing': True})
        elif class_id == 4:
            children = data['m_Children']
        else:
            script = tree(data['m_Script'])
            scripts.append({'script': script.get('m_ClassName', script.get('m_Name', '')) if script else None,
                            'script_pointer': data['m_Script'], 'object_id': pointer['m_PathID']})
    if scripts:
        report.append({'path': path, 'scripts': scripts})
    for pointer in children:
        transform = tree(pointer)
        if transform:
            walk(transform['m_GameObject']['m_PathID'], path)


for obj in env.objects:
    if obj.type.name == 'GameObject' and obj.read_typetree()['m_Name'] in targets:
        walk(obj.path_id, '')
(root / 'Verification/original-player-component-baseline.json').write_text(json.dumps({
    'source': str(args.resources), 'script_payloads_decoded': False, 'rows': report}, indent=2) + '\n')
for row in report:
    if row['path'].endswith(('UIGrid', 'CityBG')) or any(s.get('missing') or s.get('script') is None for s in row['scripts']):
        print(row)
