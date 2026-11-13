import json,subprocess,time
from pathlib import Path
r=Path('/home/dev/codes/coh/coh2/herocity2-unity2017');v=r/'Verification';p=v/'background-native-animation-win64-20261110-process.json';t=time.monotonic()
with (v/'background-native-animation-win64-20261110.stdout').open('w') as out:
 child=subprocess.Popen(['/home/dev/tools/coh-migration-tools/bin/python',str(r/'Tools/verify_built_animation_variants.py'),'--target','StandaloneWindows64','--content','/home/dev/codes/coh/migration-runtime/unity2017-clean-win64-20261110/Assets/StreamingAssets','--report',str(v/'native-animation-variants-win64-20261110.json')],stdout=out,stderr=subprocess.STDOUT)
 p.write_text(json.dumps({'status':'running','pid':child.pid},indent=2)+'\n');code=child.wait()
p.write_text(json.dumps({'status':'finished' if code==0 else 'failed','exit_code':code,'elapsed_seconds':round(time.monotonic()-t,1)},indent=2)+'\n')
