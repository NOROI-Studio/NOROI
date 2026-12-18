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
 static Bloom bloom; static Vignette vignette;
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
    var grade=profile.Add<ColorAdjustments>();grade.contrast.Override(9);grade.saturation.Override(-9);grade.postExposure.Override(.34f);
    profile.Add<Tonemapping>().mode.Override(TonemappingMode.Neutral);
    Apply(PlayerPrefs.GetInt("render",1));
 }
 public static void Apply(int level){
    Level=Mathf.Clamp(level,0,3);PlayerPrefs.SetInt("render",Level);
    if(!local)return;
    local.renderScale=new[]{.67f,.84f,1,1.1f}[Level];
    local.shadowDistance=new[]{11,20,36,54}[Level];local.shadowCascadeCount=Level+1;
    local.mainLightShadowmapResolution=Level==0?512:Level==1?1024:Level==2?2048:4096;
    view.antialiasing=Level>=2?AntialiasingMode.SubpixelMorphologicalAntiAliasing:AntialiasingMode.FastApproximateAntialiasing;
    view.antialiasingQuality=AntialiasingQuality.High;
    bloom.intensity.Override(!Flashes?.04f:Level==0?.1f:.33f);
    QualitySettings.lodBias=.75f+.37f*Level;
 }
 public static void Alarm(float call){vignette.intensity.value=Mathf.Lerp(.235f,.48f,Mathf.Clamp01(call*3));}
}
}

