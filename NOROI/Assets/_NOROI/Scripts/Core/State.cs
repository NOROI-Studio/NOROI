using System;
namespace Noroi {
public enum Stage { Santuario, Investigacao, Confronto, Derrotada, Descanso, Purificada }
[Serializable] public class Profile {
 public string name="Akira";
 public int role, face, hair, dye, skin, height=1, body=1;
 public int xp, cleared, spent, items, lamps, floors;
 public int[] choices=new int[7];
 public int Path(int chapter,int affinity) {
    int[] score=new int[3];
    for(int i=0;i<chapter;i++) if(choices[i]>0) score[choices[i]-1]++;
    int best=Math.Max(score[0],Math.Max(score[1],score[2]));
    for(int i=chapter-1;i>=0;i--) if(choices[i]>0 && score[choices[i]-1]==best) return choices[i]-1;
    return affinity;
 }
 public void Record(World w) {
    items=w.items; lamps=w.lamps; floors=w.floors;
    if(w.stage==Stage.Purificada && (cleared&1)==0){ cleared|=1; xp+=300; }
 }
 public void Spend(int option) {
    if((cleared&1)==1 && spent==0 && option>=0 && option<3){choices[0]=option+1;spent=1;}
 }
}
[Serializable] public class InputFrame {
 public float x,z,yaw;
 public bool slow,locked,sprint,roll,block,attack,heavy,skill,shift,use,potion;
 public void Clear(){roll=attack=heavy=skill=shift=use=potion=false;}
}
[Serializable] public class Actor {
 public Profile profile=new Profile();
 public int wounds,invocations;
 public float castX,castZ;public int castMask;public float[] castTargets=new float[6];
 public int motion,chain,hits,dialogue,speaker;
 [NonSerialized] public int footContact;
 public float impact,attackYaw,buffer,queuedYaw;
 public int queued;
 public float Duration=>motion switch{1=>.34f,2=>.36f,3=>.48f,4=>.61f,_=>.68f};
 public float Windup=>motion switch{1=>.12f,2=>.105f,3=>.18f,4=>.27f,_=>.2f};
 public void Face(InputFrame f){
    if(roll>0||Helpless||execution>0||hp<=0)return;
    yaw=f.yaw;
 }
  public float death,window,pulse,parry;
 public float slow,stun,air,forceX,forceZ,mercy,drain;
 public int scares;
 public void ClearHex(){
    call=execution=root=slow=stun=air=forceX=forceZ=mercy=drain=0;
 }
 public bool ScareClose=>execution>0&&execution<.325f;
 public bool Helpless=>stun>0||air>0||execution>0;
 public int id,combo,herbs=2, strikes;
 public float x,y,z,yaw,hp=100,energy=100,power=60,taint,form,cd,roll,guard,root,swing,call,execution,nextCall=14,heal,flash,velocity;
 public bool moving,running;
 public string note="";
 public float read;
 public void Say(string s){note=s;read=5;}
 public void Challenge(float dt,bool voluntaryMovement){
   if(call<=0)return;
   if(call<=1.8f && voluntaryMovement){ execution=.72f;call=roll=guard=swing=impact=buffer=0;queued=0;return; }
   call=Math.Max(0,call-dt);
 }
}
[Serializable] public class Spirit {
 public float x,z,hp,max,wait,wind,tx,tz,radius,flash;
 public int needles; public float strikeX,strikeZ;
 public float fury,roar,retreat,regenerating,fire,blast,ox,oz,flight,packCooldown,fireCooldown;
 public bool rallied,fled,running;
 public int focus=-1;
 public int mode,cycle,hitId; public float amount;public bool critical;
 public Spirit(float x,float z,float health){this.x=x;this.z=z;hp=max=health;wait=1;}
}
[Serializable] public class World {
 public Actor[] party=new Actor[4];
 public Spirit[] enemies=new Spirit[0];
 public Stage stage;
 public int wounds;
 public int items,lamps,floors;
 public float timer;
 public const float CentreZ=30;
 public const float Finale=15;
 public bool Complete=>(items&504)==504;
 public bool Bound=>timer>0&&(stage==Stage.Descanso||stage==Stage.Confronto)&&enemies.Length>0&&enemies[0].hp<=0;
 public bool Haunting=>(stage==Stage.Investigacao||stage==Stage.Confronto||stage==Stage.Descanso)&&enemies.Length>0&&enemies[0].hp>0;
 public bool Pursuit=>stage==Stage.Descanso && enemies.Length==1 && enemies[0].hp>0;
 public int shrines,casts,bursts,spell;
 public int hunted=-1, route, trapped;
 public float channel;
 public bool alerted;
 public void Wake(){
    stage=Stage.Investigacao;
    enemies=new[]{new Spirit(0,31,96)};
    route=0;hunted=-1;channel=0;alerted=false;trapped=0;
 }
 public void BreakSeal(){
    var spirit=enemies[0];
    StartFight(true);
    enemies[0].x=spirit.x; enemies[0].z=spirit.z;
    enemies[0].wait=2;
    for(int i=1;i<3;i++){
       enemies[i].x=Math.Clamp(spirit.x+(i==1?-5:5),-26,26);
       enemies[i].z=Math.Min(69,spirit.z+4); enemies[i].wait=2+i;
    }
 }
 public void Restore(Profile p){
    items=p.items; lamps=p.lamps; floors=p.floors;
    stage=(p.cleared&1)!=0?Stage.Purificada:Stage.Santuario;
    if(stage==Stage.Santuario&&(items&504)!=0){
       stage=Stage.Descanso;
       enemies=new[]{new Spirit(0,CentreZ,Complete?220:110){wait=1.25f}};
    }
 }
 public void StartFight(bool here=false){
    if(stage!=Stage.Investigacao)return;
    int n=0;foreach(var a in party)if(a!=null)n++;
    int life=((items&1)==0?370:260)*(n+1)/2;
    enemies=new[]{new Spirit(0,42,life),new Spirit(-4,39,60),new Spirit(4,39,60)};
    foreach(var a in party)if(a!=null){a.call=0;if(!here && a.hp>0){a.x=a.id*1.5f-2;a.z=35;a.y=1;}}
    timer=0;trapped=0;hunted=-1;channel=0;stage=Stage.Confronto;
 }
 void Bind(){
    timer=20;
    enemies[0]=new Spirit(0,CentreZ,enemies[0].max){hp=0};
    alerted=false;hunted=-1;channel=0;route=0;
    foreach(var a in party)if(a!=null){a.call=a.execution=a.drain=0;}
 }
 void Release(){
    timer=0;
    float health=stage==Stage.Confronto?enemies[0].max:Complete?220:110;
    enemies[0]=new Spirit(0,CentreZ,health){wait=1.25f};
    alerted=true;
 }
 public void Resolve(float dt){
    if(stage==Stage.Purificada){timer=Math.Max(0,timer-dt);return;}
    if(stage!=Stage.Confronto&&stage!=Stage.Descanso)return;
    if(enemies.Length==0){enemies=new[]{new Spirit(0,CentreZ,110){hp=0}};if(timer<=0)Bind();}
    var boss=enemies[0];
    bool bound=Bound;
    if(stage==Stage.Confronto && Array.TrueForAll(enemies,e=>e.hp<=0)){
       stage=Stage.Descanso;enemies=new[]{boss};trapped=0;
    }
    if(bound){
       timer-=dt;
       if(timer<=0)Release();
       return;
    }
    if(boss.hp>0)return;
    if(stage!=Stage.Descanso||!Complete){Bind();return;}
    stage=Stage.Purificada;timer=Finale;enemies=Array.Empty<Spirit>();
    alerted=false;trapped=0;hunted=-1;channel=0;
    foreach(var a in party)if(a!=null){
       a.ClearHex();a.swing=a.impact=a.buffer=0;a.queued=0;a.moving=a.running=false;
    }
 }
}
}
