using System;
using static Noroi.Kurohana;
namespace Noroi {
public class Battle {
 readonly World w;
 readonly Random rng=new Random();
 public Battle(World world){w=world;}
 static float Tick(float f,float dt)=>Math.Max(0,f-dt);
 public void Damage(Actor a,float hit,bool bind){
    if(a.roll>0||a.hp<=0||a.call>0||a.execution>0||a.mercy>0)return;
    if(a.guard>0 && a.parry>0 && a.energy>=5){
       a.energy-=5;a.parry=0;a.power=Math.Min(100,a.power+15);a.pulse=.6f;
       foreach(var e in w.enemies)if(Dist(a.x,a.z,e.x,e.z)<4)e.wait=Math.Max(e.wait,1.9f);
       a.Say("Defesa perfeita  •  +15 poder");return;
    }
    if(a.guard>0 && a.energy>=10){a.energy-=10;hit*=.22f;bind=false;}
    if(a.form>0 && a.profile.role==0)hit*=.6f;
    if(hit>0)a.wounds++;a.hp=Math.Max(0,a.hp-hit);a.flash=.25f;
    if(bind)a.root=(w.items&2)==0?1.4f:.45f;
 }
 public void Player(Actor a,InputFrame f,float dt,bool moved){
    a.heal=Tick(a.heal,dt);a.pulse=Tick(a.pulse,dt);a.window=Tick(a.window,dt);a.parry=Tick(a.parry,dt);
    if(a.window<=0)a.combo=a.chain=0;
    a.read=Tick(a.read,dt);a.flash=Tick(a.flash,dt);
    if(a.hp<=0)return;
    a.slow=Tick(a.slow,dt);a.stun=Tick(a.stun,dt);a.air=Tick(a.air,dt);a.drain=Tick(a.drain,dt);a.mercy=Tick(a.mercy,dt);
    if(!w.Haunting)a.call=a.execution=0;
    if(a.execution>0)return;
    a.form=Tick(a.form,dt);a.root=Tick(a.root,dt);a.cd=Tick(a.cd,dt);a.swing=Tick(a.swing,dt);a.roll=Tick(a.roll,dt);
    a.buffer=Tick(a.buffer,dt);if(a.buffer<=0)a.queued=0;
    if(a.Helpless||a.root>0||f.roll&&a.energy>=20&&a.roll==0){if(a.motion==5&&a.impact>0)a.cd=0;a.swing=a.impact=a.buffer=0;a.queued=0;}
    if(a.impact>0){
       a.impact=Tick(a.impact,dt);
       if(a.impact==0)ResolveStrike(a);
    }
    int role=a.profile.role;
    if(w.Haunting && a.root<=0 && !a.Helpless && a.mercy<=0){
       if(a.call<=0 && (a.nextCall-=dt)<=0 && a.roll<=0 && w.enemies[0].wind<=0 && w.enemies[0].fire<=0 && w.enemies[0].roar<=0 && w.enemies[0].retreat<=0 && w.enemies[0].regenerating<=0){
          a.call=2.45f;a.nextCall=(w.stage==Stage.Confronto?16:21)+a.id*3;
       }
       a.Challenge(dt,moved||f.roll);
       if(a.execution>0||a.call>0)return;
    }else a.call=0;
    if(a.Helpless){a.guard=0;a.running=false;return;}
    if(f.use)Use(w,a);
    if(f.potion && a.herbs>0 && a.hp<100){a.herbs--;a.heal=1.15f;a.hp=Math.Min(100,a.hp+45);}
    if(f.shift && a.power>=50 && a.form==0){a.form=8;a.power-=50;}
    if(role!=0){
       a.taint=Math.Max(0,a.taint+dt*(a.form>0?14:-6));
       if(a.taint>=100){a.form=0;a.root=2;a.taint=0; a.Say(role==1?"Fúria incontrolável":"Colapso espiritual");}
    }
    if(f.block && a.swing<=0 && a.guard==0 && a.energy>=5)a.parry=.16f;
    a.guard=f.block && a.energy>0 && a.swing<=0?1:0;
    a.running=f.sprint && moved && !f.block && a.swing<=0 && a.energy>(a.running?1:12);
    a.energy=Math.Min(100,Math.Max(0,a.energy+dt*(a.running?-16:a.guard>0?2:18)));
    if(f.roll && a.energy>=20 && a.root==0 && a.roll==0){a.roll=.34f;a.energy-=20;}
    if(a.root>0||a.roll>0)return;
    if(f.skill && a.cd<=0 || f.heavy || f.attack && a.queued==0){
       a.queued=f.skill && a.cd<=0?5:f.heavy?4:1;
       a.buffer=.16f;
       a.queuedYaw=f.yaw;
    }
    if(a.queued==0 || a.impact>0 || a.swing>(a.queued==5?.22f:0))return;
    bool skill=a.queued==5,heavy=a.queued==4;
    float cost=heavy?23:9;
    if(!skill && a.energy<cost)return;
    if(skill)a.cd=7;else a.energy-=cost;
    a.combo=skill||heavy?0:a.combo%3+1;
    a.guard=a.parry=0;
    a.motion=skill?5:heavy?4:a.combo;a.strikes++;
    a.yaw=a.attackYaw=f.yaw;
    a.queued=0;a.buffer=0;a.swing=a.Duration;a.impact=a.Windup;
    a.window=skill||heavy?0:1.14f;
 }
 void ResolveStrike(Actor a){
    int role=a.profile.role;
    bool skill=a.motion==5,heavy=a.motion==4,basic=!skill&&!heavy;
    if(skill){a.invocations++;a.castMask=0;a.castX=a.x;a.castZ=a.z;}
    if(skill && role==0)foreach(var b in w.party)if(b!=null && b.hp>0 && Dist(a.x,a.z,b.x,b.z)<7){b.hp=Math.Min(100,b.hp+25);b.heal=1;}
    bool contact=false;
    bool proc=basic && a.chain==2;
    foreach(var e in w.enemies){
       float d=Dist(a.x,a.z,e.x,e.z);
       if(e.hp<=0||d>(skill?8:role==2?5:3.4))continue;
       double angle=a.attackYaw*Math.PI/180;
       if(!skill && d>.5 && ((e.x-a.x)*Math.Sin(angle)+(e.z-a.z)*Math.Cos(angle))<d*.2)continue;
       contact=true;
       float hit=skill?(role==1?58:34):heavy?39:proc?28:17;
       if(proc && role==1)hit+=16;
       if(proc && role==2){e.wind=0;e.wait=2;}
       e.critical=rng.Next(10)==0;
       if(e.critical)hit*=1.6f;
       if(e==w.enemies[0])w.wounds++;
       if(skill){
          int slot=Array.IndexOf(w.enemies,e);
          if(slot<3){a.castMask|=1<<slot;a.castTargets[slot*2]=e.x;a.castTargets[slot*2+1]=e.z;}
       }
       e.amount=Math.Min(e.hp,hit*(a.form>0?1.6f:1));e.hitId++;
       e.hp=Math.Max(0,e.hp-hit*(a.form>0?1.6f:1));e.flash=.2f;
       if(skill && role==2){e.wind=0;e.wait=3;}
       a.power=Math.Min(100,a.power+8);
       if(w.stage==Stage.Investigacao||w.Pursuit)w.alerted=true;
    }
    if(contact && !skill)a.hits++;
    a.chain=basic&&contact?(a.chain+1)%3:0;
    if(proc&&contact){
       a.pulse=.72f;
       if(role==0){a.hp=Math.Min(100,a.hp+12);a.heal=1;}
       a.Say(role==0?"Flor de jade  •  +12 PV":role==1?"Corte carmesim  •  +16 dano":"Nó da lua  •  interrupção");
       a.read=1.2f;
    }
 }
 // Fusuma is incorporeal. Walls do not stop her, but her strike stays where it was telegraphed.
 static readonly float[] patrolX={-4,-21,-22,-3,3,21,22,0};
 static readonly float[] patrolZ={30,39,8,4,7,15,40,64};
 static readonly int[] homes={12,-1,-1,10,11,-1,-1,-1};
 void Hunt(float dt){
    Spirit e=w.enemies[0];
    if(e.hp<=0){w.BreakSeal();return;}
    e.running=false;e.flash=Tick(e.flash,dt);
    e.wait=Tick(e.wait,dt);
    Actor prey=null;float nearest=float.MaxValue;
    foreach(var a in w.party){
       if(a==null || a.hp<=0 || a.execution>0)continue;
       float d=Dist(a.x,a.z,e.x,e.z);
       float range=w.alerted?24:a.running?22:a.moving?14:9;
       if(d<nearest && d<range){nearest=d;prey=a;}
    }
    w.alerted=prey!=null;
    e.fireCooldown=Tick(e.fireCooldown,dt);
    if(e.fire>0){
       e.fire=Tick(e.fire,dt);
       if(e.fire<=0)Finish(e,18);
       return;
    }
    if(e.wind>0){
       e.wind=Tick(e.wind,dt);
       if(e.wind==0){
          if(e.mode==8||e.mode==12){Launch(e);return;}
          w.bursts++;
          foreach(var a in w.party)if(a!=null && a.call<=0 && Dist(a.x,a.z,e.tx,e.tz)<e.radius)
             Curse(e,a,16);
          e.wait=Math.Max(e.wait,1.55f);
       }
       return;
    }
    float x=patrolX[w.route],z=patrolZ[w.route],speed=3.25f;
    w.hunted=-1;
    if(prey!=null){
       w.channel=0;
       if(prey.call>0)return;
       if(e.wait<=0&&e.cycle>0&&nearest>7&&nearest<16&&e.fireCooldown<=0){
          Cast(e,prey,e.cycle%2==1?12:8);return;
       }
       if(e.wait<=0 && nearest<3.1f){
          e.tx=prey.x;e.tz=prey.z;e.radius=2.1f;e.wind=1.05f;
          e.mode=++e.cycle%3==0?1:0;
          if(w.Pursuit||e.cycle>1){
             e.mode=sequence[(e.cycle-1)%sequence.Length];Configure(e);
          }
          w.spell=e.mode;w.casts++;
          return;
       }
       if(nearest<1.65f)return;
       x=prey.x;z=prey.z;speed=nearest>6?7.15f:3.65f;
    }else if(Dist(x,z,e.x,e.z)<1.2f){
       int id=homes[w.route];
       if(id>=0 && (w.trapped&(1<<id))==0){
          w.hunted=id;
          w.channel+=dt;
          if(w.channel<9)return;
          w.trapped|=1<<id;
          foreach(var a in w.party)a?.Say(Names[id]+" caiu nos fios. Aproxime-se e use E para libertar.");
       }
       w.channel=0;w.hunted=-1;w.route=(w.route+1)%homes.Length;return;
    }
    e.running=speed>5;
    float step=Math.Min(1,speed*dt/Math.Max(.01f,Dist(e.x,e.z,x,z)));
    e.x+=(x-e.x)*step;e.z+=(z-e.z)*step;
 }
 static readonly int[] sequence={0,5,1,4,3,6,2,7};
 static void Configure(Spirit e){
    if(e.mode==4){e.wind=1.13f;e.radius=2.35f;}
    if(e.mode==5){e.wind=.93f;e.radius=2.7f;}
    if(e.mode==6){e.wind=1.19f;e.radius=2.15f;}
    if(e.mode==7){e.wind=1.28f;e.radius=2.5f;}
 }
 static void Throw(Actor a,Spirit e,float strength,float up){
    float r=Math.Max(.001f,Dist(e.x,e.z,a.x,a.z));
    a.forceX=(a.x-e.x)/r*strength;
    a.forceZ=r<=.001f?-strength:(a.z-e.z)/r*strength;
    a.velocity=up;a.air=up/11;a.guard=a.parry=a.roll=a.swing=a.impact=0;
    a.running=false;
 }
 void Curse(Spirit e,Actor a,float hit){
    bool guarded=a.guard>0&&a.energy>=10;
    float hp=a.hp;
    Damage(a,e.mode>=4?hit*.74f:hit,e.mode==1);
    if(a.hp>=hp||a.hp<=0)return;
    if(guarded){if(e.mode==9)Throw(a,e,6,3.5f);return;}
    switch(e.mode){
      case 4:a.drain=.86f;e.hp=Math.Min(e.max,e.hp+(hp-a.hp)*.8f);break;
      case 5:a.slow=3.25f;break;
      case 6:a.stun=1.15f;a.guard=a.swing=a.impact=0;break;
      case 12:Throw(a,e,11.5f,4.7f);a.slow=1.4f;break;
      case 9:Throw(a,e,15.8f,6.4f);break;
      case 7:Throw(a,e,7.6f,8.7f);break;
    }
 }
 // Suspend normal casts while the command or its nonlethal rush is active.
 bool Nightmare(float dt){
    if(!w.Haunting)return false;
    Spirit e=w.enemies[0];
    bool calling=false;
    foreach(var a in w.party){
       if(a==null||a.hp<=0)continue;
       if(a.call>0)calling=true;
       if(a.execution<=0)continue;
       w.alerted=true;e.wind=0;w.hunted=-1;w.channel=0;
       float rad=a.yaw*(float)Math.PI/180;
       float x=a.x+1.18f*(float)Math.Sin(rad),z=a.z+1.18f*(float)Math.Cos(rad);
       float step=Math.Min(1,dt/Math.Max(.001f,a.execution-.25f));
       e.x+=(x-e.x)*step;e.z+=(z-e.z)*step;
       a.execution=Tick(a.execution,dt);
       if(a.execution<=0){
          if(a.hp>1)a.wounds++;
          a.hp=Math.Max(Math.Min(1,a.hp),a.hp-29);
          a.flash=.32f;a.scares++;a.root=2.32f;a.mercy=2.78f;a.nextCall=20;
          Throw(a,e,17,7.3f);e.wait=2.85f;
       }
       return true;
    }
    return calling;
 }
 // The projectile travels to a fixed point. The target may dodge after launch.
 void Launch(Spirit e){
    e.ox=e.x;e.oz=e.z;
    e.fire=e.flight=e.mode==12?Math.Clamp(Dist(e.x,e.z,e.tx,e.tz)/11,.62f,1.62f):Math.Clamp(Dist(e.x,e.z,e.tx,e.tz)/14,.34f,1.28f);
 }
 void Finish(Spirit e,float damage){
    e.strikeX=e.tx;e.strikeZ=e.tz;
    w.bursts++;e.blast=.45f;
    foreach(var a in w.party)if(a!=null&&a.hp>0&&Dist(a.x,a.z,e.tx,e.tz)<e.radius)
       Curse(e,a,damage);
    if(e.mode==3){e.x=e.tx;e.z=e.tz;}
    e.wait=Math.Max(e.wait,e.fury>0?.48f:1.04f);
 }
 void Cast(Spirit e,Actor prey,int mode){
    e.mode=w.spell=mode;w.casts++;e.cycle++;
    e.tx=prey.x;e.tz=prey.z;e.radius=1.9f;e.wind=.96f;
    if(mode==2||mode==9){e.tx=e.x;e.tz=e.z;e.radius=mode==9?5.4f:4;}
    if(mode==3)e.radius=2.65f;
    if(mode==10){e.needles=3;e.radius=1.64f;e.wind=1.12f;}
    if(mode==11){
       // Land to one side of the locked target. The slash never follows a dodge.
       e.ox=e.x;e.oz=e.z;e.wind=1.6f;e.radius=2.5f;
    }
    if(mode==12){e.radius=2.75f;e.wind=1.32f;e.fireCooldown=4.25f;}
    if(mode==8){e.radius=2.28f;e.wind=.67f;e.fireCooldown=3.4f;}
    if(mode==9){e.wind=1.08f;e.packCooldown=5.8f;}
    Configure(e);
    if(e.fury>0&&mode<10)e.wind*=.8f;
 }
 static void RunTo(Spirit e,float x,float z,float speed,float dt){
    float step=Math.Min(1,speed*dt/Math.Max(.01f,Dist(e.x,e.z,x,z)));
    e.running=speed>5;
    e.x=Math.Clamp(e.x+(x-e.x)*step,-26.8f,26.8f);
    e.z=Math.Clamp(e.z+(z-e.z)*step,-8.8f,68.8f);
 }
 void Boss(Spirit e,float dt){
    e.running=false;e.flash=Tick(e.flash,dt);e.blast=Tick(e.blast,dt);
    e.wait=Tick(e.wait,dt);e.packCooldown=Tick(e.packCooldown,dt);
    e.fireCooldown=Tick(e.fireCooldown,dt);e.fury=Tick(e.fury,dt);
    float damage=(w.Pursuit?16:18)*(e.fury>0?1.42f:1);
    if(e.fire>0){
       e.fire=Tick(e.fire,dt);
       if(e.fire<=0)Finish(e,damage*1.35f);
       return;
    }
    if(e.wind>0){
       e.wind=Tick(e.wind,dt);
       if(e.mode==11){
          float u=Math.Clamp((1.35f-e.wind)/.49f,0,1);u=u*u*(3-2*u);
          float dx=e.tx-e.ox,dz=e.tz-e.oz,r=Math.Max(.1f,Dist(e.ox,e.oz,e.tx,e.tz));
          e.x=Math.Clamp(e.ox+u*(dx+1.45f*dz/r),-26.8f,26.8f);
          e.z=Math.Clamp(e.oz+u*(dz-1.45f*dx/r),-8.8f,68.8f);
       }
       if(e.wind<=0){
          if(e.mode==8||e.mode==12)Launch(e);
          else if(e.mode==10){
             Finish(e,damage*.58f);
             Actor target=e.focus>=0?w.party[e.focus]:null;
             if(--e.needles>0&&target!=null&&target.hp>0){
                e.tx=target.x;e.tz=target.z;e.wind=.86f;w.casts++;
             }
          }else Finish(e,e.mode==11?damage*1.28f:damage);
       }
       return;
    }
    if(e.roar>0){e.roar=Tick(e.roar,dt);return;}
    Actor prey=null;float best=999;int crowd=0;
    foreach(var a in w.party)if(a!=null&&a.hp>0){
       float d=Dist(a.x,a.z,e.x,e.z);if(d<5.4f)crowd++;
       float score=d+(a.mercy>0?18:0)-(a.id==e.focus?1.8f:0)-(a.hp<35?1.6f:0);
       if(score<best){prey=a;best=score;}
    }
    if(prey==null)return;
    e.focus=prey.id;w.alerted=true;
    float near=Dist(e.x,e.z,prey.x,prey.z);
    if(!e.rallied&&e.hp<=e.max*.55f){
       e.rallied=true;e.roar=.98f;e.fury=10;e.wait=1.12f;return;
    }
    if(e.hp<e.max*.26f&&!e.fled && e.wait<=0){
       e.fled=true;e.retreat=1.33f;
       float dx=(e.x-prey.x)/Math.Max(.1f,near),dz=(e.z-prey.z)/Math.Max(.1f,near);
       if(near<.2f)dz=1;
       e.tx=e.x+dx*9;e.tz=e.z+dz*9;
       if(Math.Abs(e.tx)>26||e.tz< -8||e.tz>68){e.tx=e.x-dz*8;e.tz=e.z+dx*8;}
    }
    if(e.retreat>0){
       e.retreat=Tick(e.retreat,dt);RunTo(e,e.tx,e.tz,7.45f,dt);
       if(e.retreat==0)e.regenerating=2.4f;
       return;
    }
    if(e.regenerating>0){
       if(e.flash>0||near<2.4f){e.regenerating=0;e.wait=.32f;return;}
       e.hp=Math.Min(e.max,e.hp+e.max*.085f*Math.Min(dt,e.regenerating));
       e.regenerating=Tick(e.regenerating,dt);return;
    }
    bool rage=e.fury>0;
    if(e.wait<=0 && prey.mercy<=0){
       int mode=sequence[e.cycle%sequence.Length];
       if(mode==2&&(w.items&4)!=0)mode=3;
       if((crowd>=2||near<3&&e.cycle%5==3)&&e.packCooldown<=0)mode=9;
       else if(e.cycle%5==1&&near<=17)mode=12;
       else if(e.cycle%7==2&&near<=10)mode=10;
       else if(e.cycle%7==4&&near<=10)mode=11;
       else if((near>6||e.cycle%6==1)&&near<=17&&e.fireCooldown<=0)mode=8;
       if(near<=(mode==8||mode==12?17:mode==9?5.4f:mode==0||mode==2?3.1f:10)){
          Cast(e,prey,mode);return;
       }
    }
    if(near>1.72f)RunTo(e,prey.x,prey.z,near>5?(rage?8.5f:7.15f):rage?5.2f:3.64f,dt);
    else if(e.wait>.25f){
       float side=e.cycle%2==0?1:-1;
       RunTo(e,e.x+(prey.z-e.z)*side,e.z-(prey.x-e.x)*side,1.7f,dt);
    }
 }
 public void Enemies(float dt){
    if(Nightmare(dt))return;
    if(w.Pursuit){Boss(w.enemies[0],dt);return;}
    if(w.stage==Stage.Investigacao && w.enemies.Length==1){Hunt(dt);return;}
    if(w.stage!=Stage.Confronto)return;
    if(w.Haunting)Boss(w.enemies[0],dt);
    for(int i=1;i<w.enemies.Length;i++){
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
          if(i==0)w.bursts++;
          foreach(var b in w.party)if(b!=null && Dist(b.x,b.z,e.tx,e.tz)<e.radius)
             if(i==0)Curse(e,b,rage?24:18);else Damage(b,8,true);
          if(e.mode==3){e.x=e.tx;e.z=e.tz;}
          e.wait=Math.Max(e.wait,i==0?(rage?.65f:1.25f):2);
        }
        continue;
      }
      e.wait=Tick(e.wait,dt);
      int mode=i>0?1:sequence[e.cycle%sequence.Length];
      if(mode==2 && (w.items&4)!=0)mode=0;
      if(near>1.6f){
        float step=dt*(i==0?(near>8?5.5f:rage?4.25f:3.1f):near>10?4.5f:2.45f)/near;
        e.x+=(target.x-e.x)*step;e.z+=(target.z-e.z)*step;
      }
      if(e.wait>0)continue;
      
      if(near>(i>0?2:mode==1||mode>=4?9:mode==3?11:3))continue;
      if(i==0){w.spell=mode;w.casts++;}
      e.mode=mode;e.cycle++;e.wind=i==0?(rage?.72f:.95f):.85f;
      e.tx=mode==2?e.x:target.x;e.tz=mode==2?e.z:target.z;
      e.radius=mode==3?2.65f:mode==2?4:i==0?1.85f:1.45f;
      if(i==0)Configure(e);
    }
 }
}
}
