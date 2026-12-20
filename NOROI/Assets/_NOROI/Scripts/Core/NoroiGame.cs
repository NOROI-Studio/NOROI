using System;

using UnityEngine;
using UnityEngine.InputSystem;
namespace Noroi {
public sealed partial class NoroiGame : MonoBehaviour {
 public ChapterData chapter;
 Camera eye;Village village;Session session;Motor motor;StageView view;Soundscape audioBed;
 Profile profile;ISave save=new LocalSave();
 InputFrame input=new InputFrame();
 float yaw,pitch=3,sensitivity=.11f,netTime,clock;

 string page="",error="";
 partial void SetupReview();
 partial void ApplyReview();
 void Start(){
    Application.runInBackground=true;
    if(Application.isMobilePlatform){
       Screen.orientation=ScreenOrientation.LandscapeLeft;
       Application.targetFrameRate=60;
    }
    if(!chapter)chapter=ScriptableObject.CreateInstance<ChapterData>();
    System.Array.Copy(chapter.stories,Kurohana.Stories,System.Math.Min(chapter.stories.Length,Kurohana.Stories.Length));
    SetupReview();
    profile=save.Load();
    eye=Shapes.Group("Olhar").gameObject.AddComponent<Camera>();eye.tag="MainCamera";eye.gameObject.AddComponent<AudioListener>();
    eye.nearClipPlane=.05f;eye.farClipPlane=90;eye.clearFlags=CameraClearFlags.SolidColor;
    VisualQuality.Start(eye);key=Shapes.Lamp(null,"FFE5C0",-1,2.32f,-4.48f,4,3.5f);key.enabled=false;
    village=new Village();audioBed=new Soundscape(gameObject);
    InitUI();Show("menu");
 }
 bool replay;
 void Begin(){
    replay=false;
    if(session!=null)return;
    error="";
    try{
       session=new Session(profile,false,null);view=new StageView();
       if(!session.remote)motor=new Motor(session.world);
       input=new InputFrame();yaw=0;pitch=3;locked=false;targetSlot=-1;armLength=reach;playFov=lens;impulse=0;look=Quaternion.identity;clock=0;netTime=0;
       Show("jogo");
    }catch(Exception e){error=e.Message;Leave();}
    
 }
 void Leave(){
    session?.Dispose();session=null;motor?.Dispose();motor=null;view?.Clear();view=null;
    Show("menu");
 }
 void OnDestroy(){session?.Dispose();Cursor.lockState=CursorLockMode.None;}
 int framesSeen;
 float sampleStart;
 string performance="";
 bool showPerformance;
 void OnGUI(){
    if(showPerformance)GUI.Box(new Rect(Screen.width-132,Screen.height-34,128,28),performance);
 }
 void Update(){
    if(Keyboard.current!=null && Keyboard.current.f3Key.wasPressedThisFrame)showPerformance=!showPerformance;
    framesSeen++;
    float seconds=Time.realtimeSinceStartup-sampleStart;
    if(seconds>=1.5f){
       performance=$"{framesSeen/seconds:F0} FPS    {1000*seconds/framesSeen:F1} ms";
       framesSeen=0;sampleStart=Time.realtimeSinceStartup;
    }
    if(session==null){
       MenuView();audioBed.Play(null,null);return;
        }
    var kb=Keyboard.current;var mouse=Mouse.current;
    if(kb!=null){
       if(kb.escapeKey.wasPressedThisFrame)Show(page=="jogo"?"pausa":"jogo");
       if(kb.tabKey.wasPressedThisFrame)Show(page=="bolsa"?"jogo":"bolsa");
    }
    if(page!="jogo"){audioBed.Pause();input.Clear();return;}
    if(touchMode && Touchscreen.current!=null){TouchInput();if(page!="jogo")return;}
    else if(page=="jogo" && kb!=null && mouse!=null){
       var delta=locked||Cinematic?Vector2.zero:mouse.delta.ReadValue();yaw=(yaw+delta.x*sensitivity)%360;pitch=Mathf.Clamp(pitch-delta.y*sensitivity,-25,65);
       input.x=(kb.dKey.isPressed?1:0)-(kb.aKey.isPressed?1:0);input.z=(kb.wKey.isPressed?1:0)-(kb.sKey.isPressed?1:0);
       Target(mouse,kb);
       input.slow=kb.leftCtrlKey.isPressed;input.locked=locked;input.yaw=yaw;input.sprint=kb.leftShiftKey.isPressed&&!input.slow;input.block=mouse.rightButton.isPressed;
       input.attack|=mouse.leftButton.isPressed;input.heavy|=kb.fKey.wasPressedThisFrame;
       input.roll|=kb.spaceKey.wasPressedThisFrame;input.use|=kb.eKey.wasPressedThisFrame;
       input.skill|=kb.qKey.wasPressedThisFrame;input.shift|=kb.rKey.wasPressedThisFrame;input.potion|=kb.hKey.wasPressedThisFrame;
    }else input=new InputFrame{yaw=yaw};
    ApplyReview();
    try{session.Receive();}catch(Exception ex){error=ex.Message;Leave();return;}
    float dt=Mathf.Min(Time.deltaTime,.1f);
    if(!session.remote){
       session.frames[0]=input;clock+=dt;
       const float step=1f/60;
       while(clock>=step){motor.Step(session.frames,step);clock-=step;}
    }
    if((netTime-=dt)<=0){session.Broadcast(input);netTime=.05f;}
    var a=session.Me;if(a==null)return;
    var w=session.world;
    if((!session.remote && (profile.items!=w.items||profile.lamps!=w.lamps||profile.floors!=w.floors)) || (w.stage==Stage.Purificada && profile.cleared==0)){
       if(!replay){profile.Record(w);save.Write(profile);}
    }
    var visual=motor==null?new Vector3(a.x,a.y,a.z):motor.Sample(a,clock*60);
    village.Paint(w,a);view.Draw(w,a,visual);audioBed.Play(w,a);
    Track(a,visual);
    if(page=="jogo")Hud(w,a);
 }
}
}




