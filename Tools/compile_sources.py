"""Compile actual Unity assemblies without importing assets; not a player/build smoke test."""
import argparse, os, subprocess
from pathlib import Path
p=argparse.ArgumentParser();p.add_argument('--editor',required=True);p.add_argument('--mono',default='mono');p.add_argument('--compiler');p.add_argument('--mono-config');p.add_argument('--editor-mode',action='store_true');a=p.parse_args()
root=Path(__file__).resolve().parents[1];data=Path(a.editor)/'Data';out=root/('Verification/Assemblies/Editor' if a.editor_mode else 'Verification/Assemblies/Player');out.mkdir(parents=True,exist_ok=True)
framework=data/'MonoBleedingEdge/lib/mono/4.5'
refs=[framework/(n+'.dll') for n in ['mscorlib','System','System.Core','System.Xml','System.Xml.Linq','System.Security','System.Configuration','System.Runtime.Serialization']]
refs += list((data/'Managed/UnityEngine').glob('*.dll'))
if not any(x.name=='UnityEngine.dll' for x in refs):refs.append(data/'Managed/UnityEngine.dll')
phases={'firstpass':[],'runtime':[],'editor':[]}
for f in sorted((root/'Assets').rglob('*.cs')):
 rel=f.relative_to(root/'Assets')
 if 'Editor' in rel.parts:phase='editor'
 elif rel.parts[0] in ['Plugins','Standard Assets','Pro Standard Assets']:phase='firstpass'
 else:phase='runtime'
 phases[phase].append(f)
extra=[]
for phase,files in phases.items():
 if not files:continue
 dest=out/('Assembly-CSharp'+('-firstpass' if phase=='firstpass' else '-Editor' if phase=='editor' or a.editor_mode else '')+'.dll')
 args=['-target:library','-langversion:6','-nostdlib','-out:'+str(dest),'-define:UNITY_2017,UNITY_2017_4,UNITY_5_3_OR_NEWER,UNITY_STANDALONE,UNITY_STANDALONE_WIN'+(',UNITY_EDITOR,UNITY_EDITOR_WIN' if phase=='editor' or a.editor_mode else '')]
 args+=['-r:'+str(x) for x in refs+extra+([data/'Managed/UnityEditor.dll'] if phase=='editor' or a.editor_mode else [])]
 response=out/(phase+'.rsp');response.write_text('\n'.join('"'+x+'"' for x in args+list(map(str,files)))+'\n')
 run=subprocess.run([a.mono]+(['--config',a.mono_config] if a.mono_config else [])+[str(a.compiler or framework/'mcs.exe'),'@'+str(response)],cwd=root,text=True,stdout=subprocess.PIPE,stderr=subprocess.STDOUT)
 (root/'Verification'/('compile-'+phase+'.log')).write_text(run.stdout)
 print(phase,len(files),'sources', 'PASS' if run.returncode==0 else 'FAIL',flush=True)
 if run.returncode:print('\n'.join(l for l in run.stdout.splitlines() if 'error ' in l));raise SystemExit(run.returncode)
 extra.append(dest)
