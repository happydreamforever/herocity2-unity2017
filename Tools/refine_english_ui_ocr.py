"""Read-only local OCR refinement: batch-recognize each detected sprite text crop."""
import argparse
import json
from pathlib import Path
import re
import numpy as np
from PIL import Image
from rapidocr_onnxruntime import RapidOCR
ROOT=Path(__file__).resolve().parents[1]
CJK=re.compile('[\u3400-\u9fff]')

def canvas(image, factor=1):
    image=image.convert('RGBA');out=Image.new('RGBA',image.size,(24,24,24,255));out.alpha_composite(image)
    if factor>1:out=out.resize((out.width*factor,out.height*factor))
    return np.asarray(out.convert('RGB'))

def main():
    p=argparse.ArgumentParser(description=__doc__);p.add_argument('--inventory',required=True,type=Path);p.add_argument('--output',required=True,type=Path);a=p.parse_args()
    inv=json.loads(a.inventory.read_text());engine=RapidOCR(intra_op_num_threads=2,inter_op_num_threads=1)
    result={'scope':'Local OCR batch recognition of separately clipped sprite text and standalone UI textures. No source images modified.','sprites':[],'textures':[]}
    for atlas in inv['atlases']:
        detected=[r for r in inv['ocr'] if r['atlas']==atlas['atlas']]
        if not detected or not atlas['image_exists']:continue
        image=Image.open(ROOT/atlas['image']).convert('RGBA');crops=[];refs=[];rows=[]
        for sprite in atlas['sprites']:
            rect=sprite['outer'];x,y,w,h=[rect[k] for k in ['x','y','width','height']]
            row={'atlas':atlas['atlas'],'sprite':sprite['name'],'image':atlas['image'],'outer':rect,'opaque_fraction':float((np.asarray(image.crop((x,y,x+w,y+h)))[:,:,3]>220).mean()),'regions':[]}
            rows.append(row)
            for det in detected:
                x0=max(x,min(v[0] for v in det['box']));y0=max(y,min(v[1] for v in det['box']));x1=min(x+w,max(v[0] for v in det['box']));y1=min(y+h,max(v[1] for v in det['box']))
                if x1-x0<5 or y1-y0<7:continue
                crops.append(canvas(image.crop((max(x,x0-1),max(y,y0-1),min(x+w,x1+1),min(y+h,y1+1))),2));refs.append((row,x0,y0,x1,y1,x,y,w,h,det['source']))
        recognized,_=engine.text_rec(crops,False) if crops else ([],0)
        for (row,x0,y0,x1,y1,x,y,w,h,whole),(text,confidence) in zip(refs,recognized):
            if CJK.search(text):row['regions'].append({'source':text,'confidence':float(confidence),'x':(x0-x)/w,'y':(y0-y)/h,'width':(x1-x0)/w,'height':(y1-y0)/h,'whole_atlas_source':whole})
        result['sprites'].extend(r for r in rows if r['regions'])
        a.output.write_text(json.dumps(result,indent=2,ensure_ascii=False)+'\n');print(json.dumps({'atlas':atlas['atlas'],'sprites':len(result['sprites'])}),flush=True)
    images=set((ROOT/'Assets/Resources/UI/Texture').glob('*.png'));images.update((ROOT/'Assets/Resources/UI/Texture').glob('*.jpg'));images.update((ROOT/'Assets/Resources/UI/Atlas/login').glob('*.png'))
    images.update(x for x in (ROOT/'Assets/Resources/Panel').rglob('*') if x.is_file() and x.suffix.lower() in ('.png','.jpg','.jpeg'))
    atlas_images={str((ROOT/x['image']).resolve()) for x in inv['atlases']}
    for path in sorted(images):
        if str(path.resolve()) in atlas_images:continue
        image=Image.open(path).convert('RGBA');found,_=engine(canvas(image));regions=[]
        for points,text,confidence in found or []:
            if CJK.search(text):regions.append({'source':text,'confidence':float(confidence),'x':min(p[0] for p in points)/image.width,'y':min(p[1] for p in points)/image.height,'width':(max(p[0] for p in points)-min(p[0] for p in points))/image.width,'height':(max(p[1] for p in points)-min(p[1] for p in points))/image.height})
        if regions:result['textures'].append({'texture':path.stem,'image':str(path.relative_to(ROOT)),'width':image.width,'height':image.height,'regions':regions})
        a.output.write_text(json.dumps(result,indent=2,ensure_ascii=False)+'\n')
    print(json.dumps({'sprites':len(result['sprites']),'textures':len(result['textures'])}))
if __name__=='__main__':main()
