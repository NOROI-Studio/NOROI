using UnityEngine;
using static Noroi.Shapes;
namespace Noroi {
public class StageView {
 readonly Figure[] players=new Figure[4],foes=new Figure[3];
 readonly Aura[] aura=new Aura[4];
 readonly Transform[] signs=new Transform[3];
 readonly LineRenderer[] threads=new LineRenderer[3];
 readonly ParticleSystem[] spray=new ParticleSystem[3];
 Vector3 heading=Vector3.back, lastSpot;
 readonly float[] flash=new float[3],presence=new float[3];
 readonly Transform group=Group("Portadores");
 bool farewell;Widow widow;Pyre pyre;Crossing crossing;
 SkinnedMeshRenderer[] veil;
 bool occluded;
 public void ClearSight(Vector3 camera,Vector3 target,bool close){
    if(veil==null)return;
    var axis=target-camera;
    var centre=foes[0].root.position+Vector3.up*1.36f;
    float u=Vector3.Dot(centre-camera,axis)/Mathf.Max(.001f,axis.sqrMagnitude);
    float radius=occluded?.85f:.62f;
    bool hide=!close&&u>-.13f&&u<.88f&&(centre-camera-axis*u).sqrMagnitude<radius*radius;
    if(occluded==hide)return;
    occluded=hide;
    foreach(var part in veil)part.forceRenderingOff=hide;
 }
 public Transform CurseFace=>foes[0]?.head;
 public void Clear(){Object.Destroy(group.gameObject);}
 public void Draw(World w,Actor me,Vector3 visual){
    if(w.stage==Stage.Purificada&&w.timer>0)crossing??=new Crossing(group);
    crossing?.Draw(World.Finale-w.timer);
    pyre?.Show(w.Haunting?w.enemies[0]:null,w.Bound);
    for(int i=0;i<4;i++){
       var a=w.party[i];
       if(a==null){if(players[i]!=null){Object.Destroy(players[i].root.gameObject);players[i]=null;}continue;}
       if(players[i]==null){players[i]=new Figure(group,a.profile);aura[i]=new Aura(players[i],a.profile.role);}
       bool scene=(w.stage==Stage.Purificada && w.timer>0)||(me.ScareClose&&VisualQuality.Flashes);
       players[i].root.gameObject.SetActive(!scene);
       if(scene)continue;
       players[i].Pose(a,w,a==me?visual:new Vector3(a.x,a.y,a.z));aura[i].Draw(players[i],a,w);
    }
    for(int i=0;i<3;i++){
       bool hunt=(w.stage==Stage.Investigacao||w.Pursuit) && i==0 && w.enemies.Length>0;
       bool active=hunt || (w.stage==Stage.Confronto && i<w.enemies.Length && w.enemies[i].hp>0);
       bool goodbye=i==0 && w.stage==Stage.Purificada && w.timer>World.Finale-3.1f;
       bool sleep=i==0&&w.Bound;
       bool show=active||goodbye||sleep;
       if(w.stage==Stage.Purificada&&!goodbye)presence[i]=0;
       if(!show&&foes[i]==null)continue;
       if(foes[i]==null){
          foes[i]=new Figure(group,new Profile(),true,i>0);
          if(i==0){veil=foes[i].root.GetComponentsInChildren<SkinnedMeshRenderer>(true);widow=new Widow(foes[i]);pyre=new Pyre(group,foes[i].root);}
          signs[i]=Spirits.Orbit(group,1,"FF4433");
          threads[i]=Spirits.Line(group,Spirits.Fire("FF383D"),.018f,18);
          spray[i]=Spirits.Sparks(foes[i].root,Gold,.32f,0,.06f,3.6f,false);
       }
       var fig=foes[i];var t=fig.root;
       presence[i]=Mathf.MoveTowards(presence[i],show?1:0,Time.deltaTime*(w.stage==Stage.Purificada?.83f:2.6f));
       if(t.gameObject.activeSelf!=(presence[i]>0))t.gameObject.SetActive(presence[i]>0);
       bool telegraph=active&&(w.enemies[i].wind>0||w.enemies[i].fire>0);
       if(signs[i].gameObject.activeSelf!=telegraph)signs[i].gameObject.SetActive(telegraph);
       if(threads[i].enabled!=telegraph)threads[i].enabled=telegraph;
       if(presence[i]<=0){if(i==0)widow.HideSpell();continue;}
       t.localScale=Vector3.one*(i==0?1.39f:.98f);
       float wind=0,rage=0,hit=0;
       if(active){
          var e=w.enemies[i];t.position=new Vector3(e.x,.02f,e.z);wind=e.wind;hit=e.flash;
          rage=w.enemies[0].fury>0?1:0;
          if(hit>flash[i])spray[i].Emit(VisualQuality.Flashes?22:4);flash[i]=hit;
          if(e.wind>0||e.fire>0){
             var mark=signs[i];mark.position=new Vector3(e.tx,.16f,e.tz);mark.localScale=Vector3.one*e.radius;
             mark.Rotate(0,Time.deltaTime*120,0);var line=threads[i];
             for(int j=0;j<18;j++){
                float u=j/17f;
                line.SetPosition(j,Vector3.Lerp(t.position+Vector3.up*1.52f,mark.position,u)+Vector3.up*(Mathf.Sin(u*9+Time.time*15)*wind*.34f));
             }
          }
       }else if(sleep)t.position=new Vector3(w.enemies[0].x,.02f,w.enemies[0].z);
       else if(goodbye){
          t.position=new Vector3(0,.06f+.12f*Mathf.Max(0,4-w.timer),41);
          if(!farewell){farewell=true;spray[i].Emit(VisualQuality.Flashes?95:15);}
       }
       Actor victim=me;
       if(i==0)foreach(var player in w.party)if(player!=null && player.execution>0){victim=player;break;}
       var v=new Vector3(victim.x-t.position.x,0,victim.z-t.position.z);
       if(active&&i==0&&victim.execution<=0){
          var e=w.enemies[0];
          if(e.retreat>0||e.wind>0&&e.mode!=9&&e.mode!=2)v=new Vector3(e.tx-e.x,0,e.tz-e.z);
          else if(e.focus>=0&&w.party[e.focus]!=null)v=new Vector3(w.party[e.focus].x-e.x,0,w.party[e.focus].z-e.z);
       }
       if(goodbye||sleep)v=Vector3.forward;
       if(hunt){
          if(!w.alerted){
             Vector3 delta=t.position-lastSpot;
             if(delta.sqrMagnitude>.00001f && delta.sqrMagnitude<2)heading=delta.normalized;
             v=w.hunted>=0?new Vector3(Kurohana.X[w.hunted]-t.position.x,0,Kurohana.Z[w.hunted]-t.position.z):heading;
          }
          lastSpot=t.position;
       }
       if(v.sqrMagnitude>.001f)t.rotation=Quaternion.Slerp(t.rotation,Quaternion.LookRotation(v),victim.execution>0||goodbye?1:1-Mathf.Exp(-Time.deltaTime*14));
       fig.Haunt(wind,hit,sleep?Mathf.Clamp01(w.stage==Stage.Confronto?w.timer-5:w.timer/2):presence[i],rage,active?w.enemies[i].mode:0,active&&i==0&&victim.execution>0);
       if(i==0){
          fig.Dance(active?w.enemies[i]:null,sleep);
          widow.Draw(active?w.enemies[i]:null,goodbye,w.timer,signs[i],w.bursts);
          if(goodbye){fig.head.localRotation=Quaternion.Euler(3+12*Mathf.Sin(w.timer*.55f),0,0);t.localScale*=Mathf.Max(.001f,Mathf.SmoothStep(0,1,Mathf.Clamp01(w.timer-11.9f)));}
       }
    }
 }
}
}
