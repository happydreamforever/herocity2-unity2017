import hashlib, json, shutil, subprocess, time
from pathlib import Path
r=Path('/home/dev/codes/coh/coh2/herocity2-unity2017');v=r/'Verification';name='background-clean-win64-20261110'
c=Path('/home/dev/codes/coh/migration-runtime/unity2017-clean-win64-20261110');t=time.monotonic();report={'status':'copying','project':str(c),'library_reused':False,'steps':[]}
def save(): (v/(name+'-process.json')).write_text(json.dumps(report,indent=2)+'\n')
save()
try:
 c.mkdir(exist_ok=False)
 for directory in ['Assets','ProjectSettings','Migration','Tools']: shutil.copytree(r/directory,c/directory)
 (c/'Verification').mkdir()
 for p in (r/'Verification').glob('*.json'): shutil.copy2(p,c/'Verification'/p.name)
 files={}
 for directory in ['Assets','ProjectSettings']:
  for p in sorted((c/directory).rglob('*')):
   if p.is_file():files[str(p.relative_to(c))]=hashlib.sha256(p.read_bytes()).hexdigest()
 (v/'clean-win64-input-manifest-20261110.json').write_text(json.dumps(files,indent=2)+'\n')
 report.update(status='building',snapshot_files=len(files));save()
 for method,label in [('HeroCity2017Build.BatchDevelopmentBuild','development'),('HeroCity2017Build.BatchReleasePlayerOnly','release')]:
  log=v/(name+'-'+label+'.log')
  with (v/(name+'-'+label+'.stdout')).open('w') as out:
   p=subprocess.Popen(['nice','-n','10','/home/dev/tools/unity/2017.4.40f1/unity2017','-batchmode','-nographics','-buildTarget','Win64','-projectPath',str(c),'-executeMethod',method,'-quit','-logFile',str(log)],stdout=out,stderr=subprocess.STDOUT)
   step={'method':method,'pid':p.pid,'log':str(log)};report['steps'].append(step);save();code=p.wait();step['exit_code']=code;save()
  if code:raise RuntimeError(label+' build failed with exit '+str(code))
 report.update(status='finished',exit_code=0)
except Exception as error:report.update(status='failed',error=str(error),exit_code=1)
report['elapsed_seconds']=round(time.monotonic()-t,1);save()
