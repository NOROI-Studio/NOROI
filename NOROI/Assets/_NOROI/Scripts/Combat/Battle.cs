using System;
using static Noroi.Kurohana;
namespace Noroi {
public class Battle {
 readonly World w;
 readonly Random rng=new Random();
 public Battle(World world){w=world;}
 static float Tick(float f,float dt)=>Math.Max(0,f-dt);
 public void Damage(Actor a,float hit,bool bind){
    if(a.roll>0||a.hp<=0)return;
    if(a.guard>0 && a.energy>=10){a.energy-=10;hit*=.22f;bind=false;}
    if(a.form>0 && a.profile.role==0)hit*=.6f;
    a.hp=Math.Max(0,a.hp-hit);a.flash=.25f;
    if(bind)a.root=(w.items&2)==0?1.4f:.45f;
 }
 public void Player(Actor a,InputFrame f,float dt,bool moved){
    a.read=Tick(a.read,dt);a.flash=Tick(a.flash,dt);
    if(a.hp<=0)return;
    if(a.execution>0){a.execution=Tick(a.execution,dt);if(a.execution==0)a.hp=0;return;}
    a.form=Tick(a.form,dt);a.root=Tick(a.root,dt);a.cd=Tick(a.cd,dt);a.swing=Tick(a.swing,dt);a.roll=Tick(a.roll,dt);
    int role=a.profile.role;
    if(w.stage==Stage.Investigacao && (w.items&7)!=7){
       if((a.nextCall-=dt)<=0){a.call=2.45f;a.nextCall=22+a.id*3;}
       a.Challenge(dt,moved);
       if(a.execution>0)return;
    }else a.call=0;
    if(f.use)Use(w,a);
    if(f.potion && a.herbs>0 && a.hp<100){a.herbs--;a.hp=Math.Min(100,a.hp+45);}
    if(f.shift && a.power>=50 && a.form==0){a.form=8;a.power-=50;}
    if(role!=0){
       a.taint=Math.Max(0,a.taint+dt*(a.form>0?14:-6));
       if(a.taint>=100){a.form=0;a.root=2;a.taint=0; a.Say(role==1?"Fúria incontrolável":"Colapso espiritual");}
    }
    a.guard=f.block && a.energy>0?1:0;
    a.running=f.sprint && moved && a.energy>1;
    a.energy=Math.Min(100,Math.Max(0,a.energy+dt*(a.running?-16:a.guard>0?2:18)));
    if(f.roll && a.energy>=20 && a.root==0 && a.roll==0){a.roll=.34f;a.energy-=20;}
    if(a.root>0||a.roll>0)return;
    bool skill=f.skill && a.cd<=0;
    float cost=f.heavy?23:9;
    if(!skill && (!(f.attack||f.heavy)||a.energy<cost||a.swing>0))return;
    if(skill){
       a.cd=7;
       if(role==0)foreach(var b in w.party)if(b!=null && b.hp>0 && Dist(a.x,a.z,b.x,b.z)<7)b.hp=Math.Min(100,b.hp+25);
    }else a.energy-=cost;
    a.combo=a.combo%3+1;a.strikes++;a.swing=skill||f.heavy?.65f:.35f;
    foreach(var e in w.enemies){
       float d=Dist(a.x,a.z,e.x,e.z);
       if(e.hp<=0||d>(skill?8:role==2?5:3.4))continue;
       double angle=a.yaw*Math.PI/180;
       if(!skill && d>.5 && ((e.x-a.x)*Math.Sin(angle)+(e.z-a.z)*Math.Cos(angle))<d*.2)continue;
       float hit=skill?(role==1?58:34):f.heavy?39:a.combo==3?28:17;
       if(rng.Next(10)==0)hit*=1.6f;
       e.hp=Math.Max(0,e.hp-hit*(a.form>0?1.6f:1));e.flash=.2f;
       if(skill && role==2){e.wind=0;e.wait=3;}
       a.power=Math.Min(100,a.power+8);
    }
 }
 public void Enemies(float dt){
    if(w.stage!=Stage.Confronto)return;
    for(int i=0;i<w.enemies.Length;i++){
      Spirit e=w.enemies[i];if(e.hp<=0)continue;
      e.flash=Tick(e.flash,dt);
      Actor target=null;float near=999;
      foreach(var b in w.party)if(b!=null && b.hp>0){
        float d=Dist(b.x,b.z,e.x,e.z);if(d<near){near=d;target=b;}
      }
      if(target==null)continue;
      bool rage=w.enemies[0].hp<w.enemies[0].max*.5f;
      if(e.wind>0){
        e.wind=Tick(e.wind,dt);
        if(e.wind==0){
          foreach(var b in w.party)if(b!=null && Dist(b.x,b.z,e.tx,e.tz)<e.radius)
             Damage(b,i==0?(rage?24:18):8,e.mode==1);
          e.wait=i==0?(rage?.65f:1.25f):2;
        }
        continue;
      }
      e.wait=Tick(e.wait,dt);
      int mode=i>0?1:e.cycle%3;
      if(mode==2 && (w.items&4)!=0)mode=0;
      if(near>1.6f){
        float step=dt*(i==0?2.5f:1.95f)/near;
        e.x+=(target.x-e.x)*step;e.z+=(target.z-e.z)*step;
      }
      if(e.wait>0)continue;
      if(i==0 && rage && near>6){e.x=target.x;e.z=target.z+1;e.wait=.5f;continue;}
      if(near>(i>0?2:mode==1?9:3))continue;
      e.mode=mode;e.cycle++;e.wind=i==0?.95f:.7f;
      e.tx=mode==2?e.x:target.x;e.tz=mode==2?e.z:target.z;
      e.radius=mode==2?4:i==0?1.85f:1.45f;
    }
 }
}
}
