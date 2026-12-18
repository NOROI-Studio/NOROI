using UnityEngine;
using static Noroi.Shapes;
namespace Noroi {
public class StageView {
 readonly Figure[] players=new Figure[4],foes=new Figure[3];
 readonly Aura[] aura=new Aura[4];
 readonly Transform[] signs=new Transform[3];
 readonly LineRenderer[] threads=new LineRenderer[3];
 readonly ParticleSystem[] spray=new ParticleSystem[3];
 readonly float[] flash=new float[3],presence=new float[3];
 readonly Transform group=Group("Portadores");
 bool farewell;
 public void Clear(){Object.Destroy(group.gameObject);}
 public void Draw(World w,Actor me){
    for(int i=0;i<4;i++){
       var a=w.party[i];
       if(a==null){if(players[i]!=null){Object.Destroy(players[i].root.gameObject);players[i]=null;}continue;}
       if(players[i]==null){players[i]=new Figure(group,a.profile);aura[i]=new Aura(players[i]);}
       players[i].Pose(a,w);aura[i].Draw(players[i],a,w);
    }
    for(int i=0;i<3;i++){
       bool hunt=w.stage==Stage.Investigacao && i==0 && (me.call>0||me.execution>0||me.nextCall<5) && (w.items&7)!=7;
       bool active=w.stage==Stage.Confronto && w.enemies[i].hp>0;
       bool goodbye=i==0 && w.stage==Stage.Purificada && w.timer>1;
       bool sleep=i==0 && (w.stage==Stage.Derrotada||w.stage==Stage.Descanso);
       bool show=active||hunt||goodbye||sleep;
       if(!show&&foes[i]==null)continue;
       if(foes[i]==null){
          foes[i]=new Figure(group,new Profile(),true,i>0);
          signs[i]=Spirits.Orbit(group,1,"FF4433");
          threads[i]=Spirits.Line(group,Spirits.Fire("FF383D"),.018f,18);
          spray[i]=Spirits.Sparks(foes[i].root,Gold,.32f,0,.06f,3.6f,false);
       }
       var fig=foes[i];var t=fig.root;
       presence[i]=Mathf.MoveTowards(presence[i],show?1:0,Time.deltaTime*(w.stage==Stage.Purificada?.83f:2.6f));
       t.gameObject.SetActive(presence[i]>0);signs[i].gameObject.SetActive(false);threads[i].enabled=false;
       if(presence[i]<=0)continue;
       t.localScale=Vector3.one*(i==0?1.39f:.98f);
       float wind=0,rage=0,hit=0;
       if(active){
          var e=w.enemies[i];t.position=new Vector3(e.x,.02f,e.z);wind=e.wind;hit=e.flash;
          rage=w.enemies[0].hp<w.enemies[0].max*.5f?1:0;
          if(hit>flash[i])spray[i].Emit(VisualQuality.Flashes?22:4);flash[i]=hit;
          if(e.wind>0){
             var mark=signs[i];mark.gameObject.SetActive(true);mark.position=new Vector3(e.tx,.16f,e.tz);mark.localScale=Vector3.one*e.radius;
             mark.Rotate(0,Time.deltaTime*120,0);var line=threads[i];line.enabled=true;
             for(int j=0;j<18;j++){
                float u=j/17f;
                line.SetPosition(j,Vector3.Lerp(t.position+Vector3.up*1.52f,mark.position,u)+Vector3.up*(Mathf.Sin(u*9+Time.time*15)*wind*.34f));
             }
          }
       }else if(sleep)t.position=new Vector3(0,-.46f,41);
       else if(hunt||goodbye){
          t.position=new Vector3(me.x,.03f,me.z)+Quaternion.Euler(0,me.yaw,0)*Vector3.forward*(goodbye?3:me.execution>0?1:5);
          if(goodbye&&!farewell){farewell=true;spray[i].Emit(VisualQuality.Flashes?95:15);}
       }
       var v=new Vector3(me.x-t.position.x,0,me.z-t.position.z);
       if(v.sqrMagnitude>.001f)t.rotation=Quaternion.LookRotation(v)*Quaternion.Euler(sleep?29:0,0,0);
       fig.Haunt(wind,hit,presence[i],rage);
    }
 }
}
}
