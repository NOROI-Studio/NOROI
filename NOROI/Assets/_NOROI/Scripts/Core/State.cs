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
 public bool sprint,roll,block,attack,heavy,skill,shift,use,potion;
 public void Clear(){roll=attack=heavy=skill=shift=use=potion=false;}
}
[Serializable] public class Actor {
 public Profile profile=new Profile();
 public int id,combo,herbs=2, strikes;
 public float x,y,z,yaw,hp=100,energy=100,power=60,taint,form,cd,roll,guard,root,swing,call,execution,nextCall=14,heal,flash,velocity;
 public bool moving,running;
 public string note="";
 public float read;
 public void Say(string s){note=s;read=5;}
 public void Challenge(float dt,bool voluntaryMovement){
   if(call<=0)return;
   if(call<=1.8f && voluntaryMovement){ execution=1;call=0;return; }
   call=Math.Max(0,call-dt);
 }
}
[Serializable] public class Spirit {
 public float x,z,hp,max,wait,wind,tx,tz,radius,flash;
 public int mode,cycle;
 public Spirit(float x,float z,float health){this.x=x;this.z=z;hp=max=health;wait=1;}
}
[Serializable] public class World {
 public Actor[] party=new Actor[4];
 public Spirit[] enemies=new Spirit[0];
 public Stage stage;
 public int items,lamps,floors;
 public float timer;
 public void Restore(Profile p){
    items=p.items; lamps=p.lamps; floors=p.floors;
    stage=(p.cleared&1)!=0?Stage.Purificada:Stage.Santuario;
 }
 public void StartFight(){
    if(stage!=Stage.Investigacao)return;
    int n=0;foreach(var a in party)if(a!=null)n++;
    int life=((items&1)==0?370:260)*(n+1)/2;
    enemies=new[]{new Spirit(0,42,life),new Spirit(-4,39,60),new Spirit(4,39,60)};
    foreach(var a in party)if(a!=null){a.call=0;if(a.hp>0){a.x=a.id*1.5f-2;a.z=35;a.y=1;}}
    stage=Stage.Confronto;
 }
 public void Resolve(float dt){
    if(stage==Stage.Confronto && Array.TrueForAll(enemies,e=>e.hp<=0)){stage=Stage.Derrotada;timer=2;}
    if(stage==Stage.Derrotada && (timer-=dt)<=0)stage=Stage.Descanso;
    if(stage==Stage.Descanso && (items&56)==56){stage=Stage.Purificada;timer=8;}
    if(stage==Stage.Purificada)timer=Math.Max(0,timer-dt);
 }
}
}
