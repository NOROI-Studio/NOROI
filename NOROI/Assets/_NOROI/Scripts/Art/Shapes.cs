using UnityEngine;
using System.Collections.Generic;
namespace Noroi {
public static class Shapes {
 public const string Ink="141524",Wood="503537",Stone="616575",Red="9B2934",Paper="F2D7B1",Ice="79EFFF",Gold="FFAD55";
 static readonly Dictionary<string,Material> cache=new Dictionary<string,Material>();
 public static Color Tint(string hex){ColorUtility.TryParseHtmlString("#"+hex,out Color c);return c;}
 public static Material Mat(string hex,bool glow=false,string family=""){
    string key=family+hex+(glow?"!":"");
    if(!cache.TryGetValue(key,out var m)||!m){
       m=new Material(Resources.Load<Material>(glow?"Spirit":"Lit")){color=Tint(hex),enableInstancing=true};
       SurfaceLibrary.Apply(m,family);
       if(glow){m.EnableKeyword("_EMISSION");m.SetColor("_EmissionColor",Tint(hex)*2);}
       cache[key]=m;
    }return m;
 }
 public static Transform Group(string name,Transform parent=null,float x=0,float y=0,float z=0){
    var t=new GameObject(name).transform;t.SetParent(parent,false);t.localPosition=new Vector3(x,y,z);return t;
 }
 public static Transform Part(Transform p,string color,float x,float y,float z,float sx,float sy,float sz,bool wall=false,PrimitiveType shape=PrimitiveType.Cube,bool glow=false,string family=""){
    var t=GameObject.CreatePrimitive(shape).transform;t.SetParent(p,false);
    t.localPosition=new Vector3(x,y,z);t.localScale=new Vector3(sx,sy,sz);
    t.GetComponent<Renderer>().sharedMaterial=Mat(color,glow,family);
    if(!wall){var c=t.GetComponent<Collider>();c.enabled=false;Object.Destroy(c);}
    return t;
 }
 public static Transform Orb(Transform p,string color,float x,float y,float z,float size,bool glow=false)=>Part(p,color,x,y,z,size,size,size,false,PrimitiveType.Sphere,glow);
 public static Light Lamp(Transform p,string color,float x,float y,float z,float range,float power){
    var l=Group("Luz",p,x,y,z).gameObject.AddComponent<Light>();l.color=Tint(color);l.range=range;l.intensity=power;return l;
 }
}
}


