"""Audit Unity errors without printing network/authentication payloads."""
import argparse
import hashlib
import json
from pathlib import Path
import re


def audit(path):
    lines = path.read_text(errors='replace').splitlines()
    errors = []
    logged_errors = []
    native_errors = []
    severity_errors = []
    application_quit = False
    for index, line in enumerate(lines):
        if line == 'OnApplicationQuit':
            application_quit = True
        # Collection failures include System namespaces; ordinary Unity
        # NullReferenceException lines usually have no namespace prefix.
        match = re.match(r'^([\w.]+Exception):', line)
        # EventManager catches exceptions and logs Message + StackTrace without
        # the exception type. These are errors even without an Exception header.
        custom_error = re.match(r'^\d{4}-\d{2}-\d{2} .*\[logs\]-\[error\]', line)
        native_error = line.startswith('AsyncUploadManager: Failed to close file')
        severity_error = re.match(r'^MigrationRuntimeFault type=(Error|Assert|Exception) sequence=(\d+) fingerprint=([0-9a-f]{16})$', line)
        if native_error:
            native_errors.append({'type': 'AsyncUploadManager', 'line': index + 1,
                                  'after_application_quit': application_quit})
        if severity_error:
            severity_errors.append({'type': severity_error[1], 'sequence': int(severity_error[2]),
                                    'fingerprint': severity_error[3],
                                    'line': index + 1, 'after_application_quit': application_quit})
        if not match and not custom_error:
            continue
        stack = []
        for following in lines[index + 1:index + 16]:
            if not following.strip():
                break
            if following.lstrip().startswith('at '):
                stack.append(following.strip())
        if match:
            errors.append({'type': match[1], 'line': index + 1, 'stack': stack,
                           'after_application_quit': application_quit})
        if custom_error:
            logged_errors.append({'line': index + 1, 'stack': stack,
                                  'after_application_quit': application_quit})
    # The severity callback covers native errors too. Correlate its markers
    # with the original entries instead of counting the same fault twice.
    counted = list(severity_errors)
    unmatched_markers = list(severity_errors)
    for entry in errors + logged_errors + native_errors:
        fingerprint = hashlib.sha256(lines[entry['line'] - 1].encode()).hexdigest()[:16]
        matching = next((marker for marker in unmatched_markers if marker['fingerprint'] == fingerprint), None)
        if matching is not None:
            unmatched_markers.remove(matching)
        else:
            counted.append(entry)
    return {'log': str(path.resolve()), 'exception_count': len(errors),
            'exception_types': sorted({e['type'] for e in errors}), 'exceptions': errors,
            'logged_error_count': len(logged_errors), 'logged_errors': logged_errors,
            'native_error_count': len(native_errors), 'native_errors': native_errors,
            'severity_error_count': len(severity_errors), 'severity_errors': severity_errors,
            'severity_capture_enabled': 'MigrationRuntimeAudit active' in lines,
            'runtime_error_count': sum(not e['after_application_quit']
                                       for e in counted),
            'after_application_quit_error_count': sum(e['after_application_quit']
                                                      for e in counted),
            'gameplay_verified': False}


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--log', type=Path, required=True)
    parser.add_argument('--report', type=Path, required=True)
    args = parser.parse_args()
    report = audit(args.log)
    args.report.write_text(json.dumps(report, indent=2) + '\n')
    print(json.dumps({k: report[k] for k in
                      ('log', 'exception_count', 'exception_types', 'logged_error_count', 'native_error_count', 'severity_error_count',
                       'runtime_error_count', 'after_application_quit_error_count')}, indent=2))
    return 1 if report['runtime_error_count'] or report['after_application_quit_error_count'] else 0


if __name__ == '__main__':
    raise SystemExit(main())
