"""Read live private test records and publish complete JSON snapshots."""
import json
import time
from pathlib import Path


def read_record(path):
    # Older launchers wrote in place; tolerate only their brief JSON truncation.
    for attempt in range(6):
        try:
            return json.loads(Path(path).read_text())
        except json.JSONDecodeError:
            if attempt == 5:
                raise
            time.sleep(0.05)


def write_record(path, data):
    path=Path(path)
    pending=path.with_name(path.name+'.pending')
    pending.write_text(json.dumps(data,indent=2)+'\n')
    pending.replace(path)
