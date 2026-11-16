"""Generate reviewed English UI label overlays from local OCR/provenance data.

This never edits source atlas pixels or renames sprites. Exact game identifiers
remain unchanged. Compound artwork is retained outside reviewed text rectangles.
"""
import collections
import hashlib
import json
from pathlib import Path
import re
import uuid
import xml.etree.ElementTree as ET
import numpy as np
from PIL import Image
ROOT=Path(__file__).resolve().parents[1]
CJK=re.compile('[\u3400-\u9fff]')
FALSE_ATLASES={'PublicSceneAtlas':'Decorative arrows/buttons and star-burst icons, visually reviewed; no Chinese writing.','ChatAtlas':'Arrow and face icons, visually reviewed; no Chinese writing.','Army':'Army icons mistaken for lettering.','ResourceEffect':'Animated resource icons mistaken for lettering.','MonsterEffect':'Animated monster icon effect mistaken for lettering.'}

def read(name):
 p=ROOT/'Localization/en'/name
 return json.loads(p.read_text()) if p.exists() else {}

def main():
 inv=read('ui-ocr-refined.json');translations={}
 for f in ['game-data.json','game-glossary.json','system-ui.json','ui-texture-translations.json','ui-assets.json']:
  translations.update(read(f))
 tips=collections.defaultdict(collections.Counter)
 for p in (ROOT/'Assets/Resources/Config/Maps').glob('*.xml'):
  for node in ET.parse(p).iter():
   key=node.get('tips');name=node.get('Name')
   if key and name and key.startswith('hero_name_'):tips[key][name]+=1
 for key,name in read('pve-sprite-source-names.json').items():tips[key]=collections.Counter({name:1})
 source_override={'hero_bingzhongzhaomu_yizhaohuan_08':'已召唤','hero_fanhui_up_11':'返回','hero_name_07':'尸巫王'}
 opaque_icons={'CityAtlas','NewWorldAtlas','CreactRoleAtlas','MogicTowerAtlas','MineCompete','Gift','WarCollegeAtlas','PublicAtlas'}
 rows=[];excluded=[];missing=[];corrected=[]
 for entry in inv['sprites']:
  atlas=entry['atlas'];sprite=str(entry['sprite'])
  if atlas in FALSE_ATLASES:
   excluded.append({'atlas':atlas,'sprite':sprite,'reason':FALSE_ATLASES[atlas]});continue
  # Crosses/plus signs can look like the Chinese numeral ten.
  regions=[r for r in entry['regions'] if r['source'] not in ['十','三','真']]
  if atlas=='PVEWord':regions=regions[:1]
  if not regions:
   excluded.append({'atlas':atlas,'sprite':sprite,'reason':'Decorative symbol recognized as a Chinese character; not player copy.'});continue
  hide=(entry['opaque_fraction']<0.56 and atlas not in opaque_icons) or atlas=='PVEWord'
  row={'atlas':atlas,'sprite':sprite,'hideOriginal':hide,'regions':[]}
  image=Image.open(ROOT/entry['image']).convert('RGBA');o=entry['outer'];ox,oy,ow,oh=[o[k] for k in ['x','y','width','height']]
  for region in regions:
   text=region['source'];reviewed=source_override.get(sprite,text)
   if atlas=='PVEWord' and tips.get(sprite):reviewed=tips[sprite].most_common(1)[0][0]
   if atlas=='HeroLevelUpEffect':reviewed='英雄升级！'
   if atlas=='KnightUpEffect':reviewed='主城升级！'
   if atlas=='MissionCompleteEffect':reviewed='任务完成！'
   if atlas=='zhangjiekaiqiAtlas':reviewed='新章节开启！'
   if reviewed!=text:corrected.append({'atlas':atlas,'sprite':sprite,'ocr':text,'reviewed':reviewed})
   target=translations.get(reviewed,reviewed if not CJK.search(reviewed) else None)
   if not target or CJK.search(target):missing.append({'atlas':atlas,'sprite':sprite,'source':text,'reviewed':reviewed});continue
   x=max(0,region['x']-2/ow);y=max(0,region['y']-2/oh);w=min(1-x,region['width']+4/ow);h=min(1-y,region['height']+4/oh)
   if atlas=='PVEWord':x,y,w,h=0,0,1,1
   if hide:
    # Keep text inside its original normalized widget rectangle; runtime
    # English typography wraps and scales instead of overlapping neighbors.
    factor=1.0;nx=x+w*0.5-w*factor*0.5;w*=factor;x=nx
   pixels=np.asarray(image.crop((ox+max(0,x)*ow,oy+max(0,y)*oh,ox+min(1,x+w)*ow,oy+min(1,y+h)*oh)))
   rgb=np.median(pixels[:,:,:3].reshape(-1,3),axis=0)/255 if pixels.size else np.asarray([.1,.08,.06])
   row['regions'].append({'source':reviewed,'target':target,'x':round(x,6),'y':round(y,6),'width':round(w,6),'height':round(h,6),'mask':not hide,'red':round(float(rgb[0]),4),'green':round(float(rgb[1]),4),'blue':round(float(rgb[2]),4)})
  if row['regions']:rows.append(row)
 # Loading-panel variants are reviewed as whole paragraphs, rather than OCR
 # line fragments, so all numeric skill effects and source typography are kept.
 textures={entry['texture']:entry for entry in inv['textures']}
 for entry in read('loading-background-reviewed.json').get('variants',[]) + read('ui-standalone-reviewed.json').get('textures',[]):
  if entry.get('regions'):textures[entry['texture']]=entry
 for entry in textures.values():
  row={'texture':entry['texture'],'hideOriginal':entry['texture'] in ('hero_login04','loading-logo'),'regions':[]};image=Image.open(ROOT/entry['image']).convert('RGBA')
  for region in entry['regions']:
   text=region['source'];target=region.get('target') or translations.get(text)
   if not target or CJK.search(target):missing.append({'texture':entry['texture'],'source':text});continue
   x=max(0,region['x']-2/entry['width']);y=max(0,region['y']-2/entry['height']);w=min(1-x,region['width']+4/entry['width']);h=min(1-y,region['height']+4/entry['height'])
   pixels=np.asarray(image.crop((x*image.width,y*image.height,(x+w)*image.width,(y+h)*image.height)));rgb=np.median(pixels[:,:,:3].reshape(-1,3),axis=0)/255 if pixels.size else np.asarray([.1,.08,.06])
   row['regions'].append({'source':text,'target':target,'x':round(x,6),'y':round(y,6),'width':round(w,6),'height':round(h,6),'mask':not row['hideOriginal'],'red':round(float(rgb[0]),4),'green':round(float(rgb[1]),4),'blue':round(float(rgb[2]),4)})
  if row['regions']:rows.append(row)
 # Include faint/early text-animation frames that OCR could not read.
 # Preserve the original exact frame identifiers (YAML generic integer parsing
 # must never normalize names such as 0_00007 into the integer 7).
 animations={'HeroLevelUpEffect':'英雄升级！','KnightUpEffect':'主城升级！','MissionCompleteEffect':'任务完成！','zhangjiekaiqiAtlas':'新章节开启！'}
 known={(v.get('atlas'),v.get('sprite')) for v in rows if 'sprite' in v}
 atlas_inventory=read('ui-inventory.json')
 animation_rows=0
 for atlas in atlas_inventory['atlases']:
  if atlas['atlas'] not in animations:continue
  seeds=[v for v in rows if v.get('atlas')==atlas['atlas']]
  seed=seeds[0]['regions'][0] if seeds else {'x':0.05,'y':0.2,'width':0.9,'height':0.6}
  for sprite in atlas['sprites']:
   key=(atlas['atlas'],str(sprite['name']))
   if key in known:continue
   region=dict(seed);region.update(source=animations[atlas['atlas']],target=translations[animations[atlas['atlas']]],mask=False)
   rows.append({'atlas':atlas['atlas'],'sprite':str(sprite['name']),'hideOriginal':True,'regions':[region]});known.add(key);animation_rows+=1
 # Manual visual review overrides OCR classification/region fragments, and
 # supplies small lettering missed by OCR. Provenance hashes detect stale art.
 reviewed=read('ui-sprites-reviewed.json').get('sprites',[])
 for entry in reviewed:
  image=ROOT/entry['image']
  if hashlib.sha256(image.read_bytes()).hexdigest()!=entry['image_sha256']:
   raise ValueError('Reviewed source artwork changed: '+entry['image'])
  row={key:entry[key] for key in ('atlas','sprite','hideOriginal','regions')}
  for region in row['regions']:
   if not region.get('target') or CJK.search(region['target']):raise ValueError('Reviewed target is missing or untranslated: '+row['sprite'])
   if not (0<=region['x']<1 and 0<=region['y']<1 and 0<region['width']<=1-region['x']+0.000001 and 0<region['height']<=1-region['y']+0.000001):raise ValueError('Reviewed region exceeds source bounds: '+row['sprite'])
  for index,value in enumerate(rows):
   if (value.get('atlas'),value.get('sprite'))==(row['atlas'],row['sprite']):
    rows[index]=row;break
  else:rows.append(row)
 # Some original bundle variants use another atlas object name for the same
 # unique sprite. Use a fallback only when every reviewed caption agrees.
 groups=collections.defaultdict(list)
 for row in rows:
  if 'sprite' in row:groups[row['sprite']].append(row)
 wildcard=[]
 for sprite,values in groups.items():
  targets={tuple(r['target'] for r in v['regions']) for v in values}
  if len(targets)==1:
   v=dict(values[0]);v['atlas']='*';wildcard.append(v)
 report={'scope':'Source atlas and standalone UI textures inventoried by local OCR; false-positive icon shapes excluded after review. This generator does not alter source artwork. Wardrobe source changes are tracked separately with protected text-region checks.','sprite_rows':sum('sprite'in x for x in rows),'texture_rows':sum('texture'in x for x in rows),'translated_regions':sum(len(x['regions']) for x in rows),'fallback_sprite_rows':len(wildcard),'additional_animation_frames':animation_rows,'manual_reviewed_sprites':len(reviewed),'ocr_corrections':corrected,'excluded_nontext':excluded,'missing_translations':missing,'passed':not missing}
 (ROOT/'Localization/en/ui-assets-review.json').write_text(json.dumps(report,ensure_ascii=True,indent=2)+'\n')
 if missing:
  print(json.dumps({'missing':missing},ensure_ascii=True,indent=2));raise SystemExit(1)
 dest=ROOT/'Assets/Resources/Localization/EnglishSpriteLabels.json';dest.parent.mkdir(parents=True,exist_ok=True);dest.write_text(json.dumps({'rows':rows+wildcard},ensure_ascii=True,indent=2)+'\n')
 meta=dest.with_suffix('.json.meta')
 if not meta.exists():meta.write_text('fileFormatVersion: 2\nguid: '+uuid.uuid4().hex+'\nTextScriptImporter:\n  userData: \n  assetBundleName: \n  assetBundleVariant: \n')
 print(json.dumps({k:report[k] for k in ['sprite_rows','texture_rows','translated_regions','fallback_sprite_rows','passed']}))
if __name__=='__main__':main()
