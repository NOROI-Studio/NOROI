#if NOROI_REVIEW
using System.Collections;
using System.IO;
using Unity.Profiling;
using UnityEngine;
namespace Noroi {
public sealed partial class NoroiGame {
 InputFrame pilot=new InputFrame();
 string destination;
 partial void SetupReview(){
    string[] args=System.Environment.GetCommandLineArgs();int i=System.Array.IndexOf(args,"-album");
    if(i<0)return;
    destination=args[i+1];Directory.CreateDirectory(destination);
    save=new LocalSave("review-"+System.Guid.NewGuid().ToString()+".json");
    StartCoroutine(RunTour());
 }
 partial void ApplyReview(){if(destination!=null){input=new InputFrame{x=pilot.x,z=pilot.z,yaw=yaw,use=pilot.use||input.use,attack=pilot.attack,shift=pilot.shift||input.shift,potion=pilot.potion,skill=pilot.skill||input.skill};pilot.Clear();}}
 IEnumerator Photo(string name,float duration=.5f){
    yield return new WaitForSecondsRealtime(duration);
    yield return new WaitForEndOfFrame();
    Debug.Log("CAPTURE "+name);
    ScreenCapture.CaptureScreenshot(Path.Combine(destination,name+".png"));
    yield return null;
 }
 IEnumerator RunTour(){
    yield return null;
    int original=VisualQuality.Level;
    VisualQuality.Apply(1);
    yield return Photo("01_Menu");
    Show("personagem");previewAngle=7;yield return Photo("02_Portador");
    Show("menu");Begin();
    yield return Photo("03_Entrada",1.2f);
    var a=session.Me;var w=session.world;
    var draw=ProfilerRecorder.StartNew(ProfilerCategory.Render,"Draw Calls Count");
    var mem=ProfilerRecorder.StartNew(ProfilerCategory.Memory,"Total Used Memory");
    double start=Time.realtimeSinceStartupAsDouble;int frames=0;
    while(Time.realtimeSinceStartupAsDouble-start<3){frames++;yield return null;}
    double ms=1000*(Time.realtimeSinceStartupAsDouble-start)/frames;
    Debug.Log($"PERF {Screen.width}x{Screen.height} {SystemInfo.graphicsDeviceName} CPU {SystemInfo.processorType} Medium {1000/ms:F1} FPS {ms:F2}ms {draw.LastValue} draws {mem.LastValue/1048576}MB managed {System.GC.GetTotalMemory(false)/1048576}MB");
    draw.Dispose();mem.Dispose();
    void Place(float x,float z,float y=0,float angle=0){
       a.x=x;a.z=z;a.y=y;a.velocity=0;yaw=angle;look=Quaternion.Euler(pitch,yaw,0);armLength=reach;
    }
    pilot.z=1;
    for(int k=0;k<120&&a.z<1.5f;k++)yield return null;
    Debug.Log("WALK "+a.z);
    pilot.use=true;yield return null;yield return Photo("04_Rua",.85f);
    pilot.z=0;yield return null;Debug.Log("GATE "+w.stage);
    a.nextCall=.3f;yield return Photo("05_Nome",1);
    for(int i=0;i<180&&a.call>0;i++)yield return null;
    Place(-10,10,.3f,-90);reach=2.6f;pitch=10;
    yield return Photo("06_Costura",.75f);
    pilot.use=true;yield return null;yield return null;
    for(int i=1;i<=2;i++){Place(Kurohana.X[i],Kurohana.Z[i],.35f);pilot.use=true;yield return null;yield return null;}
    Place(0,32);reach=3.85f;pitch=6;
    pilot.use=true;yield return null;
    yield return Photo("07_Fusuma",.86f);
    pilot.shift=true;yield return null;
    yield return Photo("08_Despertar",.56f);
    pilot.attack=true;pilot.skill=true;yield return Photo("09_Combate",.45f);
    for(int i=0;i<850&&w.stage==Stage.Confronto;i++){
       Spirit nearest=null;float d=100;
       foreach(var e in w.enemies){float r=Kurohana.Dist(a.x,a.z,e.x,e.z);if(e.hp>0&&r<d){d=r;nearest=e;}}
       if(nearest!=null)yaw=Mathf.Atan2(nearest.x-a.x,nearest.z-a.z)*Mathf.Rad2Deg;
       pilot.z=d>1.85f?1:0;pilot.attack=true;pilot.potion=a.hp<54;pilot.skill=a.cd==0;
       yield return null;
    }
    pilot=new InputFrame();yield return new WaitForSeconds(2.5f);
    Debug.Log("FIGHT "+w.stage+" health "+a.hp+" bits "+w.items);
    if(w.stage==Stage.Descanso){
       for(int j=3;j<9;j++){int i=Kurohana.Relic(j);Place(Kurohana.X[i],Kurohana.Z[i],.3f);pilot.use=true;yield return null;yield return null;}
       yield return Photo("10_Despedida",3.5f);
       Place(0,4);yield return Photo("11_Purificada",7.1f);
       Show("bolsa");yield return Photo("12_Inventario");
       Debug.Log("SAVE "+save.Load().xp+" XP "+save.Load().items+" bits");
    }
    VisualQuality.Apply(original);
    yield return new WaitForSecondsRealtime(1);Application.Quit();
 }
}
}
#endif

