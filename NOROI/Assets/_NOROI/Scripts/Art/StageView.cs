using UnityEngine;
using static Noroi.Shapes;
namespace Noroi {
public class StageView {
 readonly Figure[] players=new Figure[4],foes=new Figure[3];
 readonly Transform[] signs=new Transform[3];
 readonly Transform group=Group("Portadores");
 public void Clear(){Object.Destroy(group.gameObject);}
 public void Draw(World w,Actor me){
    for(int i=0;i<4;i++){
       var a=w.party[i];
       if(a==null){if(players[i]!=null){Object.Destroy(players[i].root.gameObject);players[i]=null;}continue;}
       (players[i]??=new Figure(group,a.profile)).Pose(a,w);
    }
    for(int i=0;i<3;i++){
       Figure fig=foes[i]??=new Figure(group,new Profile(),true);
       var t=fig.root;
       bool hunt=w.stage==Stage.Investigacao && i==0 && (me.call>0||me.execution>0||me.nextCall<5);
       bool active=w.stage==Stage.Confronto && w.enemies[i].hp>0;
       bool goodbye=i==0 && w.stage==Stage.Purificada && w.timer>0;
       t.gameObject.SetActive(active||hunt||goodbye);
       var mark=signs[i]??=Part(group,Red,0,0,0,1,.01f,1,false,PrimitiveType.Cylinder,true);
       mark.gameObject.SetActive(false);
       if(!active&&!hunt&&!goodbye)continue;
       t.localScale=Vector3.one*(i==0?1.6f:.9f);
       if(active){
          var e=w.enemies[i];t.position=new Vector3(e.x,0,e.z);
          if(e.wind>0){
             mark.gameObject.SetActive(true);mark.position=new Vector3(e.tx,.13f,e.tz);mark.localScale=new Vector3(e.radius*2,.01f,e.radius*2);
          }
          fig.arm.localRotation=Quaternion.Euler(e.wind>0?-100:0,0,0);
          fig.head.GetComponent<Renderer>().sharedMaterial=Mat(e.flash>0?Red:Paper,e.flash>0);
       }else t.position=new Vector3(me.x,0,me.z)+Quaternion.Euler(0,me.yaw,0)*Vector3.forward*(goodbye?3:me.execution>0?1:5);
       var v=new Vector3(me.x-t.position.x,0,me.z-t.position.z);
       if(v.sqrMagnitude>.001f)t.rotation=Quaternion.LookRotation(v);
       t.position+=Vector3.up*(.09f+.09f*Mathf.Sin(Time.time*3+i));
    }
 }
}
}
