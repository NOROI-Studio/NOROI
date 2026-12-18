using UnityEngine;
using UnityEngine.InputSystem;
namespace Noroi {
public sealed partial class NoroiGame {
 float reach=4.05f,armLength=4.05f,lens=56,impulse,prevFlash;
 Quaternion look=Quaternion.identity;
 Vector3 follow;
 Light key;
 readonly World still=new World();
 readonly Actor visitor=new Actor{z=-2};
 bool locked;
 void MenuView(){
    village.Paint(still,visitor);
    bool dressing=page=="personagem";
    key.enabled=dressing;
    if(dressing&&preview!=null){
       preview.Idle();preview.root.rotation=Quaternion.Euler(0,165+previewAngle,0);
       eye.fieldOfView=43;
       eye.transform.position=new Vector3(-.78f/previewZoom,previewZoom>1?1.33f:.97f,-3-3.39f/previewZoom);
       eye.transform.rotation=Quaternion.identity;
    }else{
       eye.fieldOfView=53;
       float s=Mathf.Sin(Time.time*.131f);
       eye.transform.position=new Vector3(-2.8f+.48f*s,1.36f+.15f*s,-6.5f);
       eye.transform.LookAt(new Vector3(-1.8f,2.34f,2));
    }
 }
 void Target(Mouse m,Keyboard kb){
    if(m.middleButton.wasPressedThisFrame)locked=!locked;
    reach=Mathf.Clamp(reach-m.scroll.ReadValue().y*.002f,2.15f,5.2f);
    if(kb.leftBracketKey.wasPressedThisFrame)lens=Mathf.Max(43,lens-3);
    if(kb.rightBracketKey.wasPressedThisFrame)lens=Mathf.Min(78,lens+3);
    var a=session.Me;
    if(!locked||a==null)return;
    Spirit nearest=null;float d=28;
    foreach(var e in session.world.enemies){
       float r=Kurohana.Dist(a.x,a.z,e.x,e.z);
       if(e.hp>0&&r<d){nearest=e;d=r;}
    }
    if(nearest==null){locked=false;return;}
    yaw=Mathf.Atan2(nearest.x-a.x,nearest.z-a.z)*Mathf.Rad2Deg;
    pitch=9;
 }
 void Track(Actor a){
    key.enabled=false;
    float dt=Mathf.Min(Time.deltaTime,.1f),smooth=1-Mathf.Exp(-dt*18);
    float y=a.hp>0?1.35f:1;
    Vector3 target=new Vector3(a.x,a.y+y,a.z);
    if((target-follow).sqrMagnitude>4)follow=target;
    follow=Vector3.Lerp(follow,target,smooth);
    look=Quaternion.Slerp(look,Quaternion.Euler(pitch,yaw,0),smooth);
    Vector3 dir=look*new Vector3(.52f,0,-reach);
    float desired=dir.magnitude;
    if(Physics.SphereCast(follow,.19f,dir.normalized,out var hit,desired,Physics.DefaultRaycastLayers))desired=Mathf.Max(.16f,hit.distance-.055f);
    armLength=Mathf.Min(desired,Mathf.Lerp(armLength,desired,1-Mathf.Exp(-8*dt)));
    if(prevFlash<a.flash&&VisualQuality.Shake)impulse=.082f;
    prevFlash=a.flash;impulse=Mathf.MoveTowards(impulse,0,dt*.51f);
    eye.fieldOfView=Mathf.Lerp(eye.fieldOfView,lens+(a.running?6:0)+(a.swing>0?-1:0)+(a.call>0?-5:0),1-Mathf.Exp(-8*dt));
    eye.transform.SetPositionAndRotation(follow+dir.normalized*armLength+new Vector3(Mathf.Sin(74*Time.time),Mathf.Cos(93*Time.time),0)*impulse,look);
 }
}
}
