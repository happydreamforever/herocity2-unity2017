import json, subprocess, time
from pathlib import Path
r=Path('/home/dev/codes/coh/coh2/herocity2-unity2017');v=r/'Verification';name='background-runtime-audio-20261110';t=time.monotonic();report={'status':'running','steps':[]}
def save(): (v/(name+'-process.json')).write_text(json.dumps(report,indent=2)+'\n')
save()
try:
 for method,label in [('HeroCity2017Build.BatchDevelopmentPlayerOnly','development'),('HeroCity2017Build.BatchReleasePlayerOnly','release')]:
  with (v/(name+'-'+label+'.stdout')).open('w') as out:
   p=subprocess.Popen(['nice','-n','10','/home/dev/tools/unity/2017.4.40f1/unity2017','-batchmode','-nographics','-projectPath',str(r),'-executeMethod',method,'-quit','-logFile',str(v/(name+'-'+label+'.log'))],stdout=out,stderr=subprocess.STDOUT)
   step={'method':method,'pid':p.pid};report['steps'].append(step);save();code=p.wait();step['exit_code']=code;save()
  if code:raise RuntimeError(label+' failed with '+str(code))
 report.update(status='finished',exit_code=0)
except Exception as error:report.update(status='failed',exit_code=1,error=str(error))
report['elapsed_seconds']=round(time.monotonic()-t,1);save()
