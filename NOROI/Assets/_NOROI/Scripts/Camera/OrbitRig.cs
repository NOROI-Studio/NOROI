using UnityEngine;
using UnityEngine.InputSystem;
namespace Noroi {
public sealed partial class NoroiGame {
 int hitCount;float reach=3.55f,armLength=3.55f,lens=54,impulse,prevFlash;
 Quaternion look=Quaternion.identity;
 Vector3 follow;
 Light key;
 readonly World still=new World();
 readonly Actor visitor=new Actor{z=-2};
 bool locked;
 void MenuView(){
    village.Paint(still,visitor);
    bool dressing=page=="personagem";
    key.transform.position=new Vector3(-1,2.32f,-4.48f);key.enabled=dressing;
    if(dressing&&preview!=null){
       preview.Idle();preview.root.rotation=Quaternion.Euler(0,165+previewAngle,0);
       eye.fieldOfView=previewZoom>1?22:40;
       eye.transform.position=new Vector3(previewZoom>1?-.23f:-.78f/previewZoom,previewZoom>1?1.53f:.95f,-3-3.39f/previewZoom);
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
    FollowTarget();
 }
 int targetSlot=-1;
 bool Cinematic=>session?.Me!=null&&(session.Me.execution>0||session.world.stage==Stage.Purificada&&session.world.timer>0);
 void FollowTarget(){
    var a=session.Me;
    if(!locked||a==null){targetSlot=-1;return;}
    if(Cinematic)return;
    var actors=session.world.enemies;
    float best=28;
    int chosen=-1;
    for(int i=0;i<actors.Length;i++){
       var e=actors[i];
       if(e.hp<=0)continue;
       float r=Kurohana.Dist(a.x,a.z,e.x,e.z);
       if(i==targetSlot&&r<28){chosen=i;break;}
       if(r<best){chosen=i;best=r;}
    }
    targetSlot=chosen;
    if(chosen<0){locked=false;return;}
    var foe=actors[chosen];
    float dx=foe.x-a.x,dz=foe.z-a.z;
    if(dx*dx+dz*dz<.81f)return;
    float step=Mathf.Min(Time.deltaTime,.05f);
    yaw=Mathf.MoveTowardsAngle(yaw,Mathf.Atan2(dx,dz)*Mathf.Rad2Deg,step*235);
    pitch=Mathf.MoveTowards(pitch,9,step*65);
 }
 float playFov=54;
 void Track(Actor a,Vector3 visual){
    key.enabled=false;
    var w=session.world;
    key.transform.position=new Vector3(-1,2.32f,-4.48f);
    if(w.stage==Stage.Purificada && w.timer>0){
       view.ClearSight(Vector3.zero,Vector3.zero,true);
       float age=World.Finale-w.timer;
       float rise=Mathf.SmoothStep(0,1,Mathf.InverseLerp(10,14.8f,age));
       var focus=new Vector3(.16f*Mathf.InverseLerp(3,7,age),Mathf.Lerp(1.82f,1.02f,age/4)+2.35f*rise,41-3.6f*rise);
       float portrait=Mathf.SmoothStep(0,1,Mathf.InverseLerp(2.35f,3.38f,age))*(1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(4.62f,6.64f,age)));
       focus=Vector3.Lerp(focus,new Vector3(0,1.594f,41),portrait);
       eye.fieldOfView=37;
       eye.transform.position=focus+Quaternion.Euler(0,Mathf.Lerp(-15,12,age/World.Finale),0)*new Vector3(0,.24f-.21f*portrait,4.24f+1.4f*rise-3.19f*portrait);
       eye.transform.LookAt(focus);return;
    }
    float dt=Mathf.Min(Time.deltaTime,.1f),smooth=1-Mathf.Exp(-dt*18);
    float y=a.hp>0?1.13f:.68f;
    Vector3 target=visual+Vector3.up*y;
    if((target-follow).sqrMagnitude>4)follow=target;
    follow=Vector3.Lerp(follow,target,smooth);follow.x=target.x;follow.z=target.z;
    look=Quaternion.Euler(Mathf.LerpAngle(look.eulerAngles.x,a.hp>0?pitch:24,smooth),yaw,0);
    // Keep all collision and recoil adjustments on the optical axis. A lateral
    // camera offset here moves the hero off center even with target lock disabled.
    Vector3 dir=look*Vector3.back*reach;
    float desired=dir.magnitude;
    if(Physics.SphereCast(follow,.19f,dir.normalized,out var hit,desired,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore))desired=Mathf.Max(.16f,hit.distance-.055f);
    armLength=Mathf.Min(desired,Mathf.Lerp(armLength,desired,1-Mathf.Exp(-8*dt)));
    if(prevFlash<a.flash&&VisualQuality.Shake)impulse=.082f;
    if(a.hits!=hitCount&&VisualQuality.Shake)impulse=Mathf.Max(impulse,a.motion>=3?.047f:.021f);
    hitCount=a.hits;
    prevFlash=a.flash;impulse=Mathf.MoveTowards(impulse,0,dt*.51f);
    playFov=Mathf.Lerp(playFov,lens+(a.running?6:0)+(a.swing>0?-1:0)+(a.call>0?-5:0),1-Mathf.Exp(-8*dt));
    if(a.ScareClose && view.CurseFace && VisualQuality.Flashes){
       view.ClearSight(Vector3.zero,Vector3.zero,true);
       var head=view.CurseFace;
       float fright=1-a.execution/.325f;
       Vector3 mask=head.TransformPoint(new Vector3(0,.076f,.108f));
       eye.fieldOfView=Mathf.Lerp(58,49,fright);
       eye.transform.position=mask+head.forward*Mathf.Lerp(.47f,.295f,Mathf.SmoothStep(0,1,fright*1.28f));
       eye.transform.LookAt(mask,head.up);
       eye.transform.Rotate(0,0,-8+fright*13);
       return;
    }
    eye.fieldOfView=playFov;
    float recoil=impulse*Mathf.Sin(74*Time.time);
    eye.transform.SetPositionAndRotation(follow+dir.normalized*Mathf.Max(.14f,armLength-Mathf.Abs(recoil)),look);
    view.ClearSight(eye.transform.position,follow,false);
 }
}
}
