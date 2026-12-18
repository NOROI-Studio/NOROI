using UnityEngine;
namespace Noroi {
public sealed class Motor {
 readonly CharacterController[] bodies=new CharacterController[4];
 readonly World w;
 readonly Battle battle;
 public Motor(World world){w=world;battle=new Battle(w);}
 public void Dispose(){foreach(var b in bodies)if(b)Object.Destroy(b.gameObject);}
 public void Step(InputFrame[] frames,float dt){
    for(int i=0;i<4;i++){
      var a=w.party[i];var c=bodies[i];
      if(a==null){if(c)c.gameObject.SetActive(false);continue;}
      if(!c){
        var go=new GameObject("Colisão "+i);go.layer=2;
        c=bodies[i]=go.AddComponent<CharacterController>();c.height=1.8f;c.radius=.32f;c.center=Vector3.up*.91f;c.stepOffset=.35f;
      }
      var pos=new Vector3(a.x,a.y,a.z);
      c.gameObject.SetActive(a.hp>0);
      if(a.hp<=0)continue;
      if((c.transform.position-pos).sqrMagnitude>.01f){c.enabled=false;c.transform.position=pos;c.enabled=true;}
      var f=frames[i];a.yaw=f.yaw;
      var dir=Quaternion.Euler(0,a.yaw,0)*Vector3.ClampMagnitude(new Vector3(f.x,0,f.z),1);
      if(a.roll>0 && dir.sqrMagnitude<.01f)dir=Quaternion.Euler(0,a.yaw,0)*Vector3.forward;
      if(a.root>0||a.execution>0)dir=Vector3.zero;
      float speed=a.roll>0?10:a.guard>0?2:a.running?6:3.8f;
      a.velocity=c.isGrounded?-2:a.velocity-22*dt;
      c.Move((dir*speed+Vector3.up*a.velocity)*dt);
      var end=c.transform.position;
      a.moving=Vector3.Dot(end-pos,dir)>.001f;
      if(w.stage==Stage.Confronto && (end.z<33 || Mathf.Abs(end.x)>9)){
         end.z=Mathf.Max(33,end.z);end.x=Mathf.Clamp(end.x,-9,9);
         c.enabled=false;c.transform.position=end;c.enabled=true;
      }
      a.x=end.x;a.y=end.y;a.z=end.z;
      if(a.y< -4){a.x=0;a.y=1;a.z=0;a.velocity=0;}
      for(int k=0;k<2;k++)if((w.floors&(1<<k))==0 && Mathf.Abs(a.x-(k==0?-8:8))<1 && Mathf.Abs(a.z-(10+k*8))<1){
          w.floors|=1<<k;battle.Damage(a,12,false);a.nextCall=3;a.Say("A madeira cedeu. Ela ouviu.");
      }
      battle.Player(a,f,dt,a.moving);f.Clear();
    }
    battle.Enemies(dt);w.Resolve(dt);
    bool wipe=true;foreach(var a in w.party)if(a!=null && a.hp>0)wipe=false;
    if(wipe){
       foreach(var a in w.party)if(a!=null){a.hp=100;a.x=a.id;a.z=0;a.y=1;a.nextCall=14;a.herbs=2;a.velocity=0;a.call=0;}
       if(w.stage==Stage.Confronto){w.enemies=new Spirit[0];w.stage=Stage.Investigacao;}
    }
 }
}
}

