"""Exercise production NGUI registration/material/geometry methods with managed Unity boundaries."""
import argparse
import hashlib
import json
import re
from pathlib import Path
import subprocess
import tempfile

ROOT = Path(__file__).resolve().parents[1]
PANEL = ROOT / 'Assets/Extends/NGUI/Scripts/UI/UIPanel.cs'
WIDGET = ROOT / 'Assets/Extends/NGUI/Scripts/Internal/UIWidget.cs'
INTERNAL = ROOT / 'Assets/Extends/NGUI/Scripts/Internal'


def block(source, signature):
    start = source.index(signature)
    opening = source.index('{', start)
    depth, quote, escaped, line_comment, comment = 0, None, False, False, False
    i = opening
    while i < len(source):
        c, pair = source[i], source[i:i + 2]
        if line_comment:
            if c == '\n':
                line_comment = False
        elif comment:
            if pair == '*/':
                comment = False
                i += 1
        elif quote:
            if escaped:
                escaped = False
            elif c == '\\':
                escaped = True
            elif c == quote:
                quote = None
        elif pair == '//':
            line_comment = True
            i += 1
        elif pair == '/*':
            comment = True
            i += 1
        elif c in ('"', "'"):
            quote = c
        elif c == '{':
            depth += 1
        elif c == '}':
            depth -= 1
            if depth == 0:
                return source[start:i + 1]
        i += 1
    raise ValueError('Unterminated production block: ' + signature)


BOUNDARIES = r'''
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using UnityEngine;
namespace UnityEngine {
 public struct Vector2 { public float x,y; public static Vector2 one {get{return new Vector2{x=1,y=1};}} }
 public struct Vector3 {public float x,y,z; public static bool operator==(Vector3 a,Vector3 b){return a.x==b.x&&a.y==b.y&&a.z==b.z;}public static bool operator!=(Vector3 a,Vector3 b){return !(a==b);}public override bool Equals(object o){return o is Vector3&&this==(Vector3)o;}public override int GetHashCode(){return 0;}}
 public struct Quaternion {public static bool operator==(Quaternion a,Quaternion b){return true;}public static bool operator!=(Quaternion a,Quaternion b){return false;}public override bool Equals(object o){return o is Quaternion;}public override int GetHashCode(){return 0;}}
 public struct Vector4 {} public struct Color32 {}
 public struct Matrix4x4 {public static Matrix4x4 operator*(Matrix4x4 a,Matrix4x4 b){return a;}}
 public static class Mathf {public static int Max(int a,int b){return Math.Max(a,b);}}
 public static class Application {public static bool isPlaying=true;}
 public static class Debug {public static List<string> Errors=new List<string>();public static void LogError(string message,object context){Errors.Add(message.StartsWith("No transform found")?"missing widget transform":message.StartsWith("Unable to find an appropriate root")?"invalid widget root":"other source error");}}
}
public class GameObject {public string name;public bool active=true;public Transform transform;public UIWidget widget;public GameObject(string n){name=n;transform=new Transform(this);}}
public class Transform {public GameObject gameObject;public UIPanel panel;Transform parentValue;public List<Transform> children=new List<Transform>();public Transform(GameObject g){gameObject=g;}public Transform parent {get{return parentValue;}set{if(parentValue!=null)parentValue.children.Remove(this);parentValue=value;if(value!=null)value.children.Add(this);}}public int childCount{get{return children.Count;}}public bool IsChildOf(Transform t){for(var p=this;p!=null;p=p.parent)if(p==t)return true;return false;}public Vector3 localPosition,localScale;public Quaternion localRotation;public bool hasChanged=true;public Matrix4x4 localToWorldMatrix;}
public class Material {}
static class NGUITools {public static T FindInParents<T>(GameObject g) where T:class{for(var t=g.transform;t!=null;t=t.parent)if(t.gameObject.widget is T)return t.gameObject.widget as T;return null;}public static bool GetActive(GameObject g){return g.active;}public static string GetHierarchy(GameObject g){return g.name;}public static void DestroyImmediate(GameObject g){g.active=false;}}
class Geometry {public BetterList<Vector3> verts=new BetterList<Vector3>();public BetterList<Vector2> uvs=new BetterList<Vector2>();public BetterList<Color32> cols=new BetterList<Color32>();public bool hasVertices{get{return verts.size!=0;}}public void Clear(){verts.Clear();uvs.Clear();cols.Clear();}public void ApplyOffset(Vector3 v){}public void ApplyTransform(Matrix4x4 m,bool n){}public void WriteToBuffers(BetterList<Vector3> v,BetterList<Vector2> u,BetterList<Color32> c,BetterList<Vector3> n,BetterList<Vector4> t){for(int i=0;i<verts.size;i++){v.Add(verts[i]);u.Add(new Vector2());c.Add(new Color32());}}}
class UIDrawCall {public GameObject gameObject=new GameObject("draw");public bool depthPass;public int vertices;public void Set(BetterList<Vector3> v,BetterList<Vector3> n,BetterList<Vector4> t,BetterList<Vector2> u,BetterList<Color32> c){vertices=v.size;}}
public class UIWidget {
 public GameObject gameObject;public Transform cachedTransform{get{return gameObject.transform;}}public bool enabled=true,isVisible=true;public int visibleFlag=1;public float finalAlpha=1;Material mMat;UIPanel mPanel;object mTex;public bool mChanged=true;Geometry mGeom=new Geometry();public int fills;public Action<UIWidget> fillCallback;public Vector3 pivotOffset;public Vector2 relativeSize=Vector2.one;bool keepMaterial{get{return false;}}
 public UIWidget(GameObject g){gameObject=g;g.widget=this;}void CheckLayer(){}public bool OnUpdate(){return false;}public void OnFill(BetterList<Vector3> v,BetterList<Vector2> u,BetterList<Color32> c){fills++;if(fillCallback!=null)fillCallback(this);v.Add(new Vector3());}public void Disable(){enabled=false;OnDisable();}public void MarkAsChanged(){mChanged=true;}
 __MATERIAL__
 __CREATE_PANEL__
 __UPDATE_GEOMETRY__
 __WRITE_BUFFERS__
 __DISABLE_WIDGET__
}
public class UIPanel {
#if USE_SIMPLE_DICTIONARY
 Dictionary<Transform,UINode> mChildren=new Dictionary<Transform,UINode>();
#else
 OrderedDictionary mChildren=new OrderedDictionary();
#endif
 BetterList<UIWidget> mWidgets=new BetterList<UIWidget>();BetterList<Material> mChanged=new BetterList<Material>();BetterList<UIDrawCall> mDrawCalls=new BetterList<UIDrawCall>();Dictionary<Material,UIDrawCall> calls=new Dictionary<Material,UIDrawCall>();BetterList<Vector3> mVerts=new BetterList<Vector3>(),mNorms=new BetterList<Vector3>();BetterList<Vector2> mUvs=new BetterList<Vector2>();BetterList<Color32> mCols=new BetterList<Color32>();BetterList<Vector4> mTans=new BetterList<Vector4>();bool mChangedLastFrame,mDepthChanged,mWidgetsAdded,mRebuildAll,generateNormals,depthPass;Matrix4x4 mWorldToLocal;Transform mTrans;public Transform cachedTransform{get{return mTrans;}}
 public UIPanel(){mTrans=new GameObject("panel").transform;mTrans.panel=this;}public static UIPanel Find(Transform t){for(;t!=null;t=t.parent)if(t.panel!=null)return t.panel;return null;}
 UIDrawCall GetDrawCall(Material m,bool create){UIDrawCall dc;if(calls.TryGetValue(m,out dc))return dc;if(!create)return null;dc=new UIDrawCall();calls.Add(m,dc);mDrawCalls.Add(dc);return dc;}
 __PANEL_METHODS__
 static void Check(bool v,string name){if(!v)throw new Exception(name);}
 GameObject Group(string name,Transform parent){var g=new GameObject(name);g.transform.parent=parent;return g;}
 UIWidget Add(string name,Transform parent,Material m){var g=Group(name,parent);var w=new UIWidget(g);w.material=m;return w;}
 void Invariants(){for(int i=0;i<mWidgets.size;i++){var w=mWidgets[i];if(w==null)continue;var n=GetNode(w.cachedTransform);Check(n!=null&&object.ReferenceEquals(n.widget,w),"registered widget node ownership");for(var t=w.cachedTransform;t!=null&&t!=cachedTransform;t=t.parent)Check(GetNode(t)!=null,"registered ancestor dependency");}}
 void Render(Material mat){UpdateWidgets();Fill(mat);Check(!Debug.Errors.Contains("missing widget transform"),"Fill missing widget transform");}
 static void NestedChildRemoval(){var p=new UIPanel();var a=new Material();var b=new Material();var owner=p.Add("owner",p.cachedTransform,a);var container=p.Group("__EnglishTextRegions",owner.cachedTransform);var label=p.Add("label",container.transform,b);label.Disable();p.Render(a);p.Invariants();Check(p.GetNode(owner.cachedTransform).widget==owner,"owner preserved");}
 static void NestedParentRemoval(){var p=new UIPanel();var a=new Material();var b=new Material();var owner=p.Add("owner",p.cachedTransform,a);var label=p.Add("label",owner.cachedTransform,b);owner.Disable();p.Invariants();Check(p.GetNode(owner.cachedTransform).widget==null,"removed owner detached from retained dependency");p.Render(b);Check(p.mChanged.Contains(a),"old owner material dirty");label.Disable();Check(p.mChildren.Count==0,"unused nested path pruned");}
 static void SharedAncestor(){var p=new UIPanel();var m=new Material();var g=p.Group("shared",p.cachedTransform);var a=p.Add("a",g.transform,m);var b=p.Add("b",g.transform,m);a.Disable();p.Invariants();p.Render(m);Check(p.GetNode(g.transform)!=null&&p.GetNode(b.cachedTransform)!=null,"shared path retained");b.Disable();Check(p.mChildren.Count==0,"last shared path removed");}
 static void MaterialChangeDuringGeometry(){var p=new UIPanel();var a=new Material();var b=new Material();var c=new Material();var owner=p.Add("owner",p.cachedTransform,a);var label=p.Add("label",owner.cachedTransform,b);bool once=true;label.fillCallback=w=>{if(once){once=false;w.material=c;}};p.UpdateWidgets();p.Invariants();Check(p.mChanged.Contains(b)&&p.mChanged.Contains(c),"old and new materials dirty");p.Render(a);p.Render(c);Check(label.fills==2,"new registration drawn on next pass");}
 static void ChildRemovalDuringOwnerGeometry(){var p=new UIPanel();var m=new Material();var owner=p.Add("owner",p.cachedTransform,m);var label=p.Add("label",owner.cachedTransform,m);owner.fillCallback=w=>{label.Disable();};p.Render(m);p.Invariants();Check(label.fills==0,"removed child skipped by snapshot");}
 static void SelfRemovalDuringGeometry(){var p=new UIPanel();var m=new Material();var owner=p.Add("owner",p.cachedTransform,m);var label=p.Add("label",owner.cachedTransform,m);label.fillCallback=w=>w.Disable();p.Render(m);p.Invariants();Check(p.mWidgets.size==1&&p.GetNode(owner.cachedTransform)!=null,"self removal leaves parent registered");}
 static void PanelReenable(){var p=new UIPanel();var m=new Material();var owner=p.Add("owner",p.cachedTransform,m);p.Add("label",owner.cachedTransform,m);p.OnDisable();Check(p.mChildren.Count==0,"disabled panel clears nodes");p.OnEnable();p.Invariants();p.Render(m);}
 static void ReparentAndMaterialChange(){var p=new UIPanel();var m=new Material();var a=p.Add("a",p.cachedTransform,m);var b=p.Add("b",p.cachedTransform,m);var label=p.Add("label",a.cachedTransform,m);label.cachedTransform.parent=b.cachedTransform;label.material=new Material();p.Invariants();p.Render(m);label.Disable();p.Invariants();p.Render(m);}
 static void CallbackReentry(){var p=new UIPanel();var m=new Material();var owner=p.Add("owner",p.cachedTransform,m);var label=p.Add("label",owner.cachedTransform,m);bool once=true;owner.fillCallback=w=>{if(once){once=false;label.Disable();p.UpdateWidgets();}};p.Render(m);p.Invariants();}
 static void InvalidRootStillErrors(){var p=new UIPanel();p.Add("valid",p.cachedTransform,new Material());var bad=new UIWidget(p.cachedTransform.gameObject);p.AddWidget(bad);Check(Debug.Errors.Contains("invalid widget root"),"invalid root diagnostic retained");Check(!p.mWidgets.Contains(bad),"invalid widget not registered");Debug.Errors.Clear();p.Invariants();}
 public static int Main(){int failed=0;var cases=new Dictionary<string,Action>{{"nested child removal",NestedChildRemoval},{"nested parent removal",NestedParentRemoval},{"shared ancestor",SharedAncestor},{"material callback during geometry",MaterialChangeDuringGeometry},{"child removal during owner geometry",ChildRemovalDuringOwnerGeometry},{"self removal during geometry",SelfRemovalDuringGeometry},{"panel disable/reenable",PanelReenable},{"reparent/material update",ReparentAndMaterialChange},{"callback reentry",CallbackReentry},{"invalid root diagnostic",InvalidRootStillErrors}};foreach(var c in cases){Debug.Errors.Clear();try{c.Value();Console.WriteLine("CASE|"+c.Key+"|PASS");}catch(Exception e){failed++;Console.WriteLine("CASE|"+c.Key+"|FAIL|"+e.GetType().Name+"|"+e.Message);}}return failed==0?0:1;}
}
'''


def preprocess(source, simple, editor_play):
    defines = {'USE_SIMPLE_DICTIONARY'} if simple else set()
    if editor_play:
        defines.add('UNITY_EDITOR')
    active, stack, result = True, [], []
    def expression(text):
        text = re.sub(r'\b[A-Za-z_]\w*\b', lambda m: str(m[0] in defines), text)
        return bool(eval(text.replace('&&', ' and ').replace('||', ' or ').replace('!', ' not '), {'__builtins__': {}}, {}))
    for line in source.splitlines():
        directive = line.strip()
        if directive.startswith('#if '):
            condition = expression(directive[4:])
            stack.append((active, condition))
            active = active and condition
        elif directive == '#else':
            outer, condition = stack[-1]
            active = outer and not condition
        elif directive == '#endif':
            active, _ = stack.pop()
        elif directive.startswith('#define '):
            if active:
                defines.add(directive[8:])
        elif active:
            result.append(line)
    return '\n'.join(result)


def generated(panel, simple, editor_play):
    panel = preprocess(panel, simple, editor_play)
    methods = [block(panel, signature) for signature in (
        'UINode GetNode (Transform t)', 'UINode AddTransform (Transform t)',
        'void RemoveTransform (Transform t)', 'public void AddWidget (UIWidget w)',
        'public void RemoveWidget (UIWidget w)', 'void UpdateWidgets ()',
        'void Fill (Material mat)', 'void OnEnable ()', 'void OnDisable ()')]
    if 'bool IsTransformRequired (Transform t)' in panel:
        methods.insert(2, block(panel, 'bool IsTransformRequired (Transform t)'))
    result = BOUNDARIES.replace('__PANEL_METHODS__', '\n'.join(methods))
    widget = WIDGET.read_text()
    for token, signature in (
        ('__MATERIAL__', 'public virtual Material material'),
        ('__CREATE_PANEL__', 'public void CreatePanel ()'),
        ('__UPDATE_GEOMETRY__', 'public bool UpdateGeometry ('),
        ('__WRITE_BUFFERS__', 'public void WriteToBuffers ('),
        ('__DISABLE_WIDGET__', 'void OnDisable ()')):
        result = result.replace(token, block(widget, signature))
    for name in ('BetterList.cs', 'UINode.cs'):
        text = (INTERNAL / name).read_text(encoding='utf-8-sig')
        # Keep source classes intact inside their own namespace so later using
        # directives remain legal; boundary types resolve from the global scope.
        result += '\nnamespace SourceCollections {\n' + text + '\n}\n'
    return 'using SourceCollections;\n' + result


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--editor', type=Path, default=Path('/home/dev/tools/unity/2017.4.40f1/Editor'))
    parser.add_argument('--baseline', type=Path)
    parser.add_argument('--report', type=Path, required=True)
    args = parser.parse_args()
    data = args.editor / 'Data'
    mono = data / 'MonoBleedingEdge/bin/mono'
    compiler = data / 'MonoBleedingEdge/lib/mono/4.5/mcs.exe'
    report = {'scope': 'Exact production UIPanel add/remove/lookup/snapshot/fill/panel-enable methods; actual UIWidget material/CreatePanel/UpdateGeometry/WriteToBuffers/OnDisable methods; actual UINode and BetterList classes. Only Unity/native geometry boundaries are managed stubs. This is registration regression evidence, not native rendering or gameplay acceptance.',
              'source_sha256': {str(p.relative_to(ROOT)): hashlib.sha256(p.read_bytes()).hexdigest() for p in (PANEL, WIDGET, INTERNAL / 'UINode.cs', INTERNAL / 'BetterList.cs')},
              'runs': [], 'passed': False}
    variants = [('current', PANEL.read_text(), True)]
    if args.baseline:
        report['baseline_sha256'] = hashlib.sha256(args.baseline.read_bytes()).hexdigest()
        variants.insert(0, ('before_registration_fix', args.baseline.read_text(), False))
    with tempfile.TemporaryDirectory(prefix='coh-ngui-registration-') as temp:
        folder = Path(temp)
        for label, source, expected in variants:
            profiles = [('OrderedDictionary', False), ('Dictionary', False)]
            if expected:
                profiles += [('OrderedDictionary', True), ('Dictionary', True)]
            for collection, editor_play in profiles:
                symbols = (['USE_SIMPLE_DICTIONARY'] if collection == 'Dictionary' else []) + (['UNITY_EDITOR'] if editor_play else [])
                defines = ['-define:' + ','.join(symbols)] if symbols else []
                cs = folder / (label + collection + ('EditorPlay' if editor_play else '') + '.cs')
                exe = cs.with_suffix('.exe')
                cs.write_text(generated(source, collection == 'Dictionary', editor_play))
                compile_result = subprocess.run([str(mono), str(compiler), '-langversion:6', '-out:' + str(exe)] + defines + [str(cs)], capture_output=True, text=True)
                if compile_result.returncode:
                    raise RuntimeError(compile_result.stdout + compile_result.stderr)
                run = subprocess.run([str(mono), str(exe)], capture_output=True, text=True)
                cases = []
                for line in run.stdout.splitlines():
                    if line.startswith('CASE|'):
                        fields = line.split('|')
                        cases.append({'case': fields[1], 'passed': fields[2] == 'PASS', 'failure_type': fields[3] if len(fields) > 3 else None, 'invariant': fields[4] if len(fields) > 4 else None})
                okay = run.returncode == 0
                report['runs'].append({'source': label, 'collection': collection, 'editor_play': editor_play, 'expected_pass': expected, 'exit_code': run.returncode, 'expectation_met': okay == expected, 'cases': cases})
                print(label, collection, 'EditorPlay' if editor_play else 'Player', 'PASS' if okay else 'FAIL (expected baseline)' if not expected else 'FAIL', flush=True)
                if len(cases) != 10 or okay != expected:
                    args.report.parent.mkdir(parents=True, exist_ok=True)
                    args.report.write_text(json.dumps(report, indent=2) + '\n')
                    raise AssertionError(run.stdout + run.stderr)
    report['passed'] = True
    args.report.parent.mkdir(parents=True, exist_ok=True)
    args.report.write_text(json.dumps(report, indent=2) + '\n')
    return 0


if __name__ == '__main__':
    raise SystemExit(main())
