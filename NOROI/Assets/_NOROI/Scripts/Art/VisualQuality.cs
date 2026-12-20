using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
namespace Noroi {
public static class VisualQuality {
 public static int Level{get;private set;}
 public static bool Shake{get=>PlayerPrefs.GetInt("shake",1)!=0;set=>PlayerPrefs.SetInt("shake",value?1:0);}
 public static bool Flashes{get=>PlayerPrefs.GetInt("flashes",1)!=0;set{PlayerPrefs.SetInt("flashes",value?1:0);Apply(Level);}}
 static UniversalRenderPipelineAsset local;
 static UniversalAdditionalCameraData view;
 static ColorAdjustments grade;static Bloom bloom; static Vignette vignette;
 public static void Start(Camera eye){
    // Work on the live copy only, never alter the template quality assets in Play Mode.
    local=Object.Instantiate((UniversalRenderPipelineAsset)GraphicsSettings.currentRenderPipeline);
    QualitySettings.renderPipeline=local;
    eye.allowHDR=true;eye.clearFlags=CameraClearFlags.Skybox;
    view=eye.GetUniversalAdditionalCameraData();view.renderPostProcessing=true;
    var volume=Shapes.Group("Crepúsculo").gameObject.AddComponent<Volume>();volume.isGlobal=true;volume.priority=12;
    var profile=ScriptableObject.CreateInstance<VolumeProfile>();volume.sharedProfile=profile;
    bloom=profile.Add<Bloom>();bloom.threshold.Override(.84f);bloom.scatter.Override(.67f);
    vignette=profile.Add<Vignette>();vignette.smoothness.Override(.54f);vignette.intensity.Override(.235f);
    grade=profile.Add<ColorAdjustments>();grade.contrast.Override(9);grade.saturation.Override(-9);grade.postExposure.Override(.14f);
    profile.Add<Tonemapping>().mode.Override(TonemappingMode.Neutral);
    bool mobile=Application.isMobilePlatform;
    bool low=mobile?SystemInfo.systemMemorySize<5000:SystemInfo.graphicsDeviceName.Contains("HD Graphics")||SystemInfo.graphicsMemorySize<2000;
    int preset=low?0:mobile?(SystemInfo.systemMemorySize>=7500?2:1):SystemInfo.graphicsMemorySize>=6000?3:2;
    Apply(PlayerPrefs.GetInt(mobile?"heroQuality":"silkQuality",mobile?preset:3));
 }
 public static void Apply(int level){
    Level=Mathf.Clamp(level,0,3);PlayerPrefs.SetInt(Application.isMobilePlatform?"heroQuality":"silkQuality",Level);
    if(!local)return;
    RefreshResolution();
    local.shadowDistance=new[]{8,15,29,46}[Level];local.shadowCascadeCount=Level<2?1:Level;
    local.msaaSampleCount=1;
    view.renderPostProcessing=!Application.isMobilePlatform||Level>0;
    view.GetComponent<Camera>().allowHDR=Level>0;
    if(RenderSettings.sun)RenderSettings.sun.shadows=Level==0?LightShadows.None:Level==1?LightShadows.Hard:LightShadows.Soft;
    view.GetComponent<Camera>().farClipPlane=new[]{43f,56f,74f,95f}[Level];
    local.mainLightShadowmapResolution=Level==0?512:Level==1?1024:Level==2||Application.isMobilePlatform?2048:4096;
    view.antialiasing=Level>=2?AntialiasingMode.SubpixelMorphologicalAntiAliasing:AntialiasingMode.FastApproximateAntialiasing;
    view.antialiasingQuality=AntialiasingQuality.High;
    bloom.intensity.Override(!Flashes?.04f:Level==0?.1f:.33f);
    QualitySettings.lodBias=.75f+.37f*Level;
 }
 // Render detail is independent of window size. Ultra uses four samples per output pixel at 1080p.
 static int lastWidth,lastHeight;
 public static void RefreshResolution(){
    if(!local)return;
    int width=Mathf.Max(1,Screen.width),height=Mathf.Max(1,Screen.height);
    lastWidth=width;lastHeight=height;
    if(Application.isMobilePlatform){
       local.renderScale=Mathf.Min(new[]{.79f,.88f,1,1.12f}[Level],Mathf.Clamp(1440f/height,.65f,1.12f));
       return;
    }
    float limit=Mathf.Sqrt(3840f*2160f/width/height);
    local.renderScale=Mathf.Clamp(new[]{1f,1.12f,1.4f,2f}[Level],1,Mathf.Max(1,limit));
 }
 public static void Alarm(float call,float dawn){
    if(Screen.width!=lastWidth||Screen.height!=lastHeight)RefreshResolution();
    grade.postExposure.value=Mathf.Lerp(-.37f,.24f,dawn);vignette.intensity.value=Mathf.Lerp(.235f,.48f,Mathf.Clamp01(call*3));}
}
}

