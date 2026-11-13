import json, subprocess, time
from pathlib import Path
r=Path('/home/dev/codes/coh/coh2/herocity2-unity2017');v=r/'Verification';name='background-contact-exit-repair-20261110'
t=time.monotonic()
with (v/(name+'.stdout')).open('w') as out:
 p=subprocess.Popen(['nice','-n','10','/home/dev/tools/unity/2017.4.40f1/unity2017','-batchmode','-nographics','-projectPath',str(r),'-executeMethod','HeroCity2017Build.BatchDevelopmentPlayerOnly','-quit','-logFile',str(v/(name+'.log'))],stdout=out,stderr=subprocess.STDOUT)
 (v/(name+'-process.json')).write_text(json.dumps({'status':'running','pid':p.pid})+'\n')
 code=p.wait()
(v/(name+'-process.json')).write_text(json.dumps({'status':'finished','pid':p.pid,'exit_code':code,'elapsed_seconds':round(time.monotonic()-t,1)})+'\n')
