"""Restore missing original combat XML families to the loopback test database."""
import argparse
import hashlib
import json
from pathlib import Path
import subprocess
import xml.etree.ElementTree as ET

ROOT = Path(__file__).resolve().parents[1]
parser = argparse.ArgumentParser(description=__doc__)
parser.add_argument('--runtime', type=Path, default=ROOT.parents[1] / 'migration-runtime')
parser.add_argument('--apply', action='store_true')
args = parser.parse_args()
runtime = args.runtime.resolve()
credentials = runtime / 'database-admin.cnf'
assert credentials.is_file()
# Override any defaults-file endpoint: this tool only targets the isolated DB.
client = ['mariadb', '--defaults-file=' + str(credentials), '--protocol=TCP',
          '--host=127.0.0.1', '--port=33306', '--default-character-set=utf8mb4',
          '--database=hero2db', '--batch', '--raw', '--skip-column-names']


def query(sql):
    return subprocess.run(client, input=sql, text=True, capture_output=True, check=True).stdout.strip()


def literal(value):
    return 'CONVERT(0x' + value.encode('utf-8').hex() + ' USING utf8mb4)'


source = ROOT.parent / 'coh2/extracted/full/Client/Assets/Resources/Config/Games'
protected = json.loads((ROOT / 'Migration/source-manifest.json').read_text())
families = {'ArmySkill': 81, 'MonsterHero': 180, 'HeroMagic': 33}
rows = []
proof = []
for name, count in families.items():
    path = source / (name + '.xml')
    checksum = hashlib.sha256(path.read_bytes()).hexdigest()
    assert checksum == protected['original/Assets/Resources/Config/Games/' + path.name]
    root = ET.parse(path).getroot()
    records = list(root)
    assert root.tag == name and len(records) == count
    assert int(query('SELECT COUNT(*) FROM game_config WHERE UPPER(S_XML_NAME)=' + literal(name.upper()) + ';')) == 0, name
    for record in records:
        number = record.get('No', '')
        assert record.tag == 'Property' and number.isdigit() and not list(record)
        identity = name.upper() + '_' + number
        rows.append((name.upper(), identity, record.get('Name', ''), ET.tostring(record, encoding='unicode')))
    proof.append({'family': name.upper(), 'source': str(path), 'sha256': checksum, 'records': count})
assert len(rows) == 294 and len({r[1] for r in rows}) == 294
ids = ','.join(literal(r[1]) for r in rows)
assert int(query('SELECT COUNT(*) FROM game_config WHERE UPPER(S_ID) IN (' + ids + ');')) == 0
report = {'endpoint': '127.0.0.1:33306/hero2db', 'families': proof, 'rows': len(rows),
          'role_or_progress_rows_modified': False, 'applied': False}
if args.apply:
    backup = runtime / 'database/game-config-before-combat-seed-20261109.json'
    assert not backup.exists()
    backup.parent.mkdir(parents=True, exist_ok=True)
    # The workspace has the core MariaDB client but no dump binary. Export
    # typed JSON rows through that client, including every existing field.
    columns = ('N_ID', 'S_XML_NAME', 'S_ID', 'S_NAME', 'S_XML', 'S_XML_MOD', 'N_DEL_FLAG')
    fields = ','.join("'" + column + "'," + column for column in columns)
    snapshot = [json.loads(line) for line in query('SELECT JSON_OBJECT(' + fields + ') FROM game_config ORDER BY N_ID;').splitlines()]
    assert len(snapshot) == int(query('SELECT COUNT(*) FROM game_config;'))
    with backup.open('x', encoding='utf-8') as output:
        json.dump({'schema': query('SHOW CREATE TABLE game_config;'), 'rows': snapshot}, output, ensure_ascii=False, indent=2)
        output.write('\n')
    assert len(json.loads(backup.read_text())['rows']) == len(snapshot)
    values = ',\n'.join('(' + ','.join(literal(v) for v in row) + ',NULL,0)' for row in rows)
    query('START TRANSACTION;\nINSERT INTO game_config (S_XML_NAME,S_ID,S_NAME,S_XML,S_XML_MOD,N_DEL_FLAG) VALUES\n' + values + ';\nCOMMIT;')
    assert int(query('SELECT COUNT(*) FROM game_config WHERE UPPER(S_ID) IN (' + ids + ');')) == len(rows)
    assert int(query('SELECT COUNT(*) FROM game_config;')) == len(snapshot) + len(rows)
    rollback = runtime / 'database/rollback-combat-seed-20261109.sql'
    assert not rollback.exists()
    rollback.write_text('START TRANSACTION;\nDELETE FROM game_config WHERE UPPER(S_ID) IN (' + ids + ');\nCOMMIT;\n')
    report.update(applied=True, backup=str(backup), backup_rows=len(snapshot), rollback_sql=str(rollback))
(ROOT / 'Verification/local-combat-config-recovery.json').write_text(json.dumps(report, indent=2) + '\n')
print('Original combat definitions:', len(rows), 'applied:', report['applied'])
