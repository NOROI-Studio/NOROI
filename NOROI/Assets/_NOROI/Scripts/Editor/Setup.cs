using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Build.Reporting;
using System.IO;
using System.Linq;
namespace Noroi {
public static class Setup {
 const string Scene="Assets/_NOROI/Scenes/Bootstrap.unity";
 [MenuItem("NOROI/Setup Project")]
 public static void Prepare(){
    EditorSettings.serializationMode=SerializationMode.ForceText;
    PlayerSettings.productName="NOROI - O Vale das Lembranças";
    PlayerSettings.companyName="João e Diego";
    PlayerSettings.runInBackground=true;
    if(!AssetDatabase.IsValidFolder("Assets/_NOROI/Scenes"))AssetDatabase.CreateFolder("Assets/_NOROI","Scenes");
    if(!AssetDatabase.IsValidFolder("Assets/_NOROI/Resources"))AssetDatabase.CreateFolder("Assets/_NOROI","Resources");
    foreach(string key in new[]{"Lit","Spirit"}){
       string file="Assets/_NOROI/Resources/"+key+".mat";
       if(!File.Exists(file)){
          var m=new Material(Shader.Find("Universal Render Pipeline/Lit")){enableInstancing=true};
          if(key=="Spirit"){m.EnableKeyword("_EMISSION");m.SetColor("_EmissionColor",Color.white);m.globalIlluminationFlags=MaterialGlobalIlluminationFlags.RealtimeEmissive;}
          AssetDatabase.CreateAsset(m,file);
       }
    }
    if(!File.Exists(Scene)){
       var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,Application.isBatchMode?NewSceneMode.Single:NewSceneMode.Additive);
       var go=new GameObject("NOROI",typeof(NoroiGame));
       const string dataPath="Assets/_NOROI/Kurohana.asset";
       var chapter=AssetDatabase.LoadAssetAtPath<ChapterData>(dataPath);
       if(!chapter){chapter=ScriptableObject.CreateInstance<ChapterData>();AssetDatabase.CreateAsset(chapter,dataPath);}
       go.GetComponent<NoroiGame>().chapter=chapter;
       UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(go,scene);
       if(!EditorSceneManager.SaveScene(scene,Scene))throw new IOException(Scene);
       if(!Application.isBatchMode)EditorSceneManager.CloseScene(scene,true);
    }
    EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(Scene,true)}.Concat(EditorBuildSettings.scenes.Where(s=>s.path!=Scene)).ToArray();
    AssetDatabase.SaveAssets();
 }
 public static void VerifyAndBuild(){
    Prepare();
    NetworkChecks.Run();
    Windows();
 }
 [MenuItem("NOROI/Build Windows")]
 public static void Windows(){
    Prepare();
    var result=BuildPipeline.BuildPlayer(new[]{Scene},"Builds/Windows/NOROI.exe",BuildTarget.StandaloneWindows64,BuildOptions.None);
    if(result.summary.result!=BuildResult.Succeeded)throw new System.Exception("Build falhou");
 }
}
}




