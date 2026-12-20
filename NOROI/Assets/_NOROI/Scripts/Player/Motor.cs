using UnityEngine;
namespace Noroi {
public sealed class Motor {
 readonly CharacterController[] bodies=new CharacterController[4];
 readonly Vector3[] momentum=new Vector3[4], dodge=new Vector3[4];
 Vector3 before;
 bool stepped;
 public Vector3 Sample(Actor a,float blend){
    var now=new Vector3(a.x,a.y,a.z);
    return stepped && (now-before).sqrMagnitude<1 ? Vector3.Lerp(before,now,blend) : now;
 }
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
      if(i==0){before=pos;stepped=true;}
      c.gameObject.SetActive(a.hp>0);
      if(a.hp<=0){a.ClearHex();a.impact=a.buffer=0;a.queued=0;a.death+=dt;a.moving=a.running=false;a.guard=a.swing=a.roll=a.heal=a.pulse=a.form=0;frames[i].Clear();continue;}
      if(w.stage==Stage.Purificada && w.timer>0){momentum[i]=Vector3.zero;frames[i].Clear();continue;}
      if((c.transform.position-pos).sqrMagnitude>.01f){c.enabled=false;c.transform.position=pos;c.enabled=true;}
      var f=frames[i];
      var dir=Quaternion.Euler(0,f.yaw,0)*Vector3.ClampMagnitude(new Vector3(f.x,0,f.z),1);
      bool intent=dir.sqrMagnitude>.01f;
      a.Face(f);
      if(a.roll<=0)dodge[i]=intent?dir:Quaternion.Euler(0,a.yaw,0)*Vector3.forward;
      float speed=f.block?2.4f:a.swing>0?(a.motion==4?2.45f:3.68f):f.slow?1.48f:a.running?6.65f:4.45f;
      if(a.slow>0)speed*=.46f;
      float acceleration=!intent?42:Vector3.Dot(momentum[i],dir)<0?58:34;
      momentum[i]=Vector3.MoveTowards(momentum[i],dir*speed,dt*acceleration);
      if(intent && a.motion==2 && a.swing>.24f && !f.block && a.roll<=0)
          momentum[i]+=Quaternion.Euler(0,a.yaw,0)*Vector3.forward*(dt*12);
      if(a.roll>0)momentum[i]=dodge[i]*(6+6*Mathf.Sin(Mathf.PI*a.roll/.34f));
      if(a.root>0||a.Helpless||(!intent && a.call>0))momentum[i]=Vector3.zero;
      a.velocity=c.isGrounded&&a.velocity<=0?-2:Mathf.Max(-22,a.velocity-22*dt);
      Vector3 push=new Vector3(a.forceX,0,a.forceZ);
      var contact=c.Move((momentum[i]+push+Vector3.up*a.velocity)*dt);
      if((contact&CollisionFlags.Above)!=0)a.velocity=0;
      float damping=a.air>0?Mathf.Exp(-1.68f*dt):0;
      a.forceX*=damping;a.forceZ*=damping;
      var end=c.transform.position;
      a.moving=(end.x-pos.x)*(end.x-pos.x)+(end.z-pos.z)*(end.z-pos.z)>.00001f;
      a.x=end.x;a.y=end.y;a.z=end.z;
      if(a.y< -4){a.x=0;a.y=1;a.z=0;a.velocity=0;}
      for(int k=0;k<2;k++)if((w.floors&(1<<k))==0 && Mathf.Abs(a.x-(k==0?-8:8))<1 && Mathf.Abs(a.z-(10+k*8))<1){
          w.floors|=1<<k;battle.Damage(a,12,false);a.nextCall=3;a.Say("A madeira cedeu. Ela ouviu.");
      }
      battle.Player(a,f,dt,intent && a.moving && a.air<=0);f.Clear();
    }
    battle.Enemies(dt);w.Resolve(dt);
    bool wipe=true;foreach(var a in w.party)if(a!=null && a.hp>0)wipe=false;
    if(wipe){
       foreach(var fallen in w.party)if(fallen!=null && fallen.death<3.15f)return;
       foreach(var a in w.party)if(a!=null){a.death=a.window=a.parry=0;a.chain=a.combo=0;a.hp=100;a.x=a.id;a.z=-2;a.y=1;a.nextCall=14;a.herbs=2;a.velocity=0;a.call=a.execution=a.root=a.guard=a.roll=a.swing=a.form=a.flash=a.cd=0;
          a.energy=100;a.power=60;a.taint=0;a.running=a.moving=false;
          momentum[a.id]=Vector3.zero;a.Say("Você caiu. Os fragmentos continuam com você.");}
       if(w.stage==Stage.Descanso && !w.Bound){w.enemies=new[]{new Spirit(0,World.CentreZ,w.Complete?220:110){wait=2}};w.alerted=true;}
       if(w.stage==Stage.Confronto||w.stage==Stage.Investigacao){w.shrines=0;w.enemies=new Spirit[0];w.trapped=0;w.hunted=-1;w.alerted=false;w.stage=Stage.Santuario;}
    }
 }
}
}

