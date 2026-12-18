using System;
using System.Net.Sockets;
using UnityEngine;
using UnityEngine.InputSystem;
namespace Noroi {
public sealed partial class NoroiGame : MonoBehaviour {
 public ChapterData chapter;
 Camera eye;Village village;Session session;Motor motor;StageView view;Soundscape audioBed;
 Profile profile;ISave save=new LocalSave();
 InputFrame input=new InputFrame();
 float yaw,pitch=13,sensitivity=.11f,netTime,clock;
 bool connecting,solo;
 string page="",address="127.0.0.1",error="";
 void Start(){
    Application.runInBackground=true;
    if(!chapter)chapter=ScriptableObject.CreateInstance<ChapterData>();
    System.Array.Copy(chapter.stories,Kurohana.Stories,System.Math.Min(chapter.stories.Length,Kurohana.Stories.Length));
    profile=save.Load();
    eye=Shapes.Group("Olhar").gameObject.AddComponent<Camera>();eye.tag="MainCamera";eye.gameObject.AddComponent<AudioListener>();
    eye.nearClipPlane=.05f;eye.farClipPlane=90;eye.clearFlags=CameraClearFlags.SolidColor;
    village=new Village();audioBed=new Soundscape(gameObject);
    InitUI();Show("menu");
 }
 async void Begin(int mode){
    if(connecting)return;
    connecting=true;error="";
    try{
       TcpClient client=null;
       if(mode==2){
          client=new TcpClient();
          var task=client.ConnectAsync(System.Net.IPAddress.Parse(address),27470);
          if(await System.Threading.Tasks.Task.WhenAny(task,System.Threading.Tasks.Task.Delay(6000))!=task){client.Dispose();throw new Exception("Tempo de conexão esgotado");}
          await task;if(!this){client.Dispose();return;}
       }
       solo=mode==0;
       session=new Session(profile,mode==1,client);view=new StageView();
       if(!session.remote)motor=new Motor(session.world);
       input=new InputFrame();yaw=0;clock=0;netTime=0;
       Show("jogo");
    }catch(Exception e){error=e.Message;Leave();}
    finally{connecting=false;}
 }
 void Leave(){
    session?.Dispose();session=null;motor?.Dispose();motor=null;view?.Clear();view=null;
    Show("menu");
 }
 void OnDestroy(){session?.Dispose();Cursor.lockState=CursorLockMode.None;}
 void Update(){
    if(session==null){
       eye.transform.position=page=="personagem"?new Vector3(0,1.28f,-6):new Vector3(-2,2,-7);
       eye.transform.LookAt(page=="personagem"?new Vector3(-.77f,1,-3):new Vector3(1,2,3));
       eye.backgroundColor=Shapes.Tint("394661");audioBed.Play(null,null);return;
    }
    var kb=Keyboard.current;var mouse=Mouse.current;
    if(kb!=null){
       if(kb.escapeKey.wasPressedThisFrame)Show(page=="jogo"?"pausa":"jogo");
       if(kb.tabKey.wasPressedThisFrame)Show(page=="bolsa"?"jogo":"bolsa");
    }
    if(page!="jogo" && solo)return;
    if(page=="jogo" && kb!=null && mouse!=null){
       var delta=mouse.delta.ReadValue();yaw=(yaw+delta.x*sensitivity)%360;pitch=Mathf.Clamp(pitch-delta.y*sensitivity,-25,65);
       input.x=(kb.dKey.isPressed?1:0)-(kb.aKey.isPressed?1:0);input.z=(kb.wKey.isPressed?1:0)-(kb.sKey.isPressed?1:0);
       input.yaw=yaw;input.sprint=kb.leftShiftKey.isPressed;input.block=mouse.rightButton.isPressed;
       input.attack|=mouse.leftButton.isPressed;input.heavy|=kb.fKey.wasPressedThisFrame;
       input.roll|=kb.spaceKey.wasPressedThisFrame;input.use|=kb.eKey.wasPressedThisFrame;
       input.skill|=kb.qKey.wasPressedThisFrame;input.shift|=kb.rKey.wasPressedThisFrame;input.potion|=kb.hKey.wasPressedThisFrame;
    }else input=new InputFrame{yaw=yaw};
    try{session.Receive();}catch(Exception ex){error=ex.Message;Leave();return;}
    float dt=Mathf.Min(Time.deltaTime,.1f);
    if(!session.remote){
       session.frames[0]=input;clock+=dt;
       while(clock>=.025f){motor.Step(session.frames,.025f);clock-=.025f;}
    }
    if((netTime-=dt)<=0){session.Broadcast(input);netTime=.05f;}
    var a=session.Me;if(a==null)return;
    var w=session.world;
    if((!session.remote && (profile.items!=w.items||profile.lamps!=w.lamps||profile.floors!=w.floors)) || (w.stage==Stage.Purificada && profile.cleared==0)){
       profile.Record(w);save.Write(profile);
    }
    village.Paint(w,a);view.Draw(w,a);audioBed.Play(w,a);
    eye.backgroundColor=RenderSettings.fogColor;
    var pivot=new Vector3(a.x,a.y+1.48f,a.z);
    var rot=Quaternion.Euler(pitch,yaw,0);var back=rot*Vector3.back;
    float dist=Physics.SphereCast(pivot,.18f,back,out var hit,4.4f,Physics.DefaultRaycastLayers)?Mathf.Max(.12f,hit.distance-.08f):4.4f;
    eye.transform.SetPositionAndRotation(pivot+back*dist,rot);
    if(page=="jogo")Hud(w,a);
 }
}
}

