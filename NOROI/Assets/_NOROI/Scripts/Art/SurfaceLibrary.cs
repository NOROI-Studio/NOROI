using UnityEngine;
namespace Noroi {
public static class SurfaceLibrary {
 public static void Apply(Material m,string family){
    m.SetFloat("_Smoothness",.23f);
    if(string.IsNullOrEmpty(family))return;
    string category=family switch{
       "leather" or "fabric"=>"cloth","tile"=>"roof","ceramic"=>"wet","bark"=>"wood",
       "bronze" or "iron"=>"metal",_=>family
    };
    var albedo=Resources.Load<Texture2D>("Surfaces/"+category);
    if(!albedo)return;
    albedo.filterMode=FilterMode.Trilinear;
    albedo.anisoLevel=8;
    m.SetTexture("_BaseMap",albedo);
    if(category=="Kiln"||category=="LinenFace")category="skin";
    if(category=="AshSilk"||category=="Plum"||category=="Reed")category="cloth";
    m.SetTexture("_BumpMap",Resources.Load<Texture2D>("Surfaces/"+category+"_n"));
    m.EnableKeyword("_NORMALMAP");
    m.EnableKeyword("_SMOOTHNESS_TEXTURE_ALBEDO_CHANNEL_A");m.SetFloat("_SmoothnessTextureChannel",1);
    m.SetFloat("_Smoothness",family=="leather"?.85f:1);
    m.SetFloat("_Metallic",category=="metal"?.65f:.015f);
    m.SetFloat("_BumpScale",category=="skin"?.27f:.85f);
 }
 public static Material Special(string name){
    var m=new Material(Resources.Load<Shader>(name));
    m.SetTexture("_NoiseTex",Resources.Load<Texture2D>("Surfaces/ether"));
    return m;
 }
}
}