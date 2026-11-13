import hashlib, json, shutil, subprocess, time
from pathlib import Path
r=Path('/home/dev/codes/coh/coh2/herocity2-unity2017');v=r/'Verification'
c=Path('/home/dev/codes/coh/migration-runtime/unity2017-clean-win64-20261110')
name='background-win64-source-reconcile-20261110';started=time.monotonic()
state={'status':'waiting_for_clean_build','project':str(c),'steps':[],'promoted':False}
def save(): (v/(name+'-process.json')).write_text(json.dumps(state,indent=2)+'\n')
def sha(p): return hashlib.sha256(p.read_bytes()).hexdigest()
def excluded(n): return n.startswith(('Assets/StreamingAssets','Assets/MigrationGenerated'))
save()
try:
 while True:
  first=json.loads((v/'background-clean-win64-20261110-process.json').read_text())
  if first['status']=='failed': raise RuntimeError('The clean build failed; source reconciliation will not hide it.')
  if first['status']=='finished':
   if first.get('exit_code')!=0: raise RuntimeError('Clean build has no successful exit code.')
   break
  time.sleep(20)
 # The prior driver has closed both editor processes before reporting finished.
 manifest=json.loads((v/'clean-win64-input-manifest-20261110.json').read_text())
 allowed=set(json.loads((v/'clean-win64-pending-source-update-20261110.json').read_text())['files'])
 changed=[];missing=[]
 for n,h in manifest.items():
  if excluded(n): continue
  p=r/n
  if not p.is_file(): missing.append(n)
  elif sha(p)!=h: changed.append(n)
 added=[str(p.relative_to(r)) for folder in ('Assets','ProjectSettings') for p in (r/folder).rglob('*') if p.is_file() and str(p.relative_to(r)) not in manifest and not excluded(str(p.relative_to(r)))]
 unexpected=sorted((set(changed+added)-allowed)|set(missing))
 state.update(status='checking_source',changed=changed,added=added,missing=missing,unexpected=unexpected);save()
 if unexpected: raise RuntimeError('Unexpected source changes require review: '+', '.join(unexpected))
 copied={}
 for n in sorted(allowed):
  if not (r/n).is_file(): raise RuntimeError('Pending source file is missing: '+n)
  (c/n).parent.mkdir(parents=True,exist_ok=True);shutil.copy2(r/n,c/n);copied[n]=sha(r/n)
 state.update(status='building_current_players',synchronized_sha256=copied);save()
 for method,label in [('HeroCity2017Audit.RecheckAssets','native-assets'),('HeroCity2017SceneAudit.Run','scenes'),('HeroCity2017Build.BatchDevelopmentPlayerOnly','development'),('HeroCity2017Build.BatchReleasePlayerOnly','release')]:
  with (v/(name+'-'+label+'.stdout')).open('w') as out:
   cmd=['nice','-n','10','/home/dev/tools/unity/2017.4.40f1/unity2017','-batchmode','-nographics','-buildTarget','Win64','-projectPath',str(c),'-executeMethod',method,'-quit','-logFile',str(v/(name+'-'+label+'.log'))]
   proc=subprocess.Popen(cmd,stdout=out,stderr=subprocess.STDOUT);step={'method':method,'pid':proc.pid};state['steps'].append(step);save();step['exit_code']=proc.wait();save()
  if step['exit_code']: raise RuntimeError(label+' current-source player failed')
 for n,h in copied.items():
  if sha(r/n)!=h: raise RuntimeError('Source changed during Windows build: '+n)
 for audit_name in ('native-assets-audit','scene-prefab-audit'):
  shutil.copy2(c/'Verification'/(audit_name+'.json'),v/(audit_name+'-clean-win64-20261110.json'))
 for label in ('Development','Release'):
  content=c/'Builds/StandaloneWindows64'/label/'HeroCity2_Data/StreamingAssets'
  report=v/('player-content-current-win64-'+label.lower()+'-20261110.json')
  proc=subprocess.run(['python3',str(c/'Tools/verify_built_content.py'),'--target','StandaloneWindows64','--content',str(content),'--report',str(report)],stdout=subprocess.PIPE,stderr=subprocess.STDOUT,text=True)
  if proc.returncode: raise RuntimeError('Independent '+label+' Windows content verification failed; see '+str(report))
 state.update(status='promoting_verified_outputs');save()
 dest=r/'Builds/StandaloneWindows64';stage=dest.with_name('StandaloneWindows64.staging-20261110');backup=dest.with_name('StandaloneWindows64.previous-20261110')
 if stage.exists() or backup.exists(): raise RuntimeError('Promotion staging/backup already exists; manual review required.')
 shutil.copytree(c/'Builds/StandaloneWindows64',stage)
 if dest.exists():dest.rename(backup)
 stage.rename(dest)
 for n in ('bundle-build-StandaloneWindows64.json','player-build-StandaloneWindows64-development.txt','player-build-StandaloneWindows64-release.txt'):
  shutil.copy2(c/'Verification'/n,v/n)
 pending=json.loads((v/'clean-win64-pending-source-update-20261110.json').read_text());pending.update(promotion_allowed=True,reconciled_by=name+'-process.json');(v/'clean-win64-pending-source-update-20261110.json').write_text(json.dumps(pending,indent=2)+'\n')
 state.update(status='finished',exit_code=0,promoted=True,output=str(dest),runtime_verification='pending')
except Exception as e:
 state.update(status='failed',exit_code=1,error=str(e))
state['elapsed_seconds']=round(time.monotonic()-started,1);save()
