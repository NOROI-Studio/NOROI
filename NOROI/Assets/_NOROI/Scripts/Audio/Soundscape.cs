using UnityEngine;
using static UnityEngine.Mathf;
using System.Collections.Generic;
namespace Noroi {
public sealed class Soundscape {
 readonly Dictionary<string,AudioClip> bank=new();
 readonly AudioSource score, drums, speech;
 readonly AudioSource[] fx=new AudioSource[12];
 int next,spoken,scares;float rush;bool enraged;
 readonly System.Random rng=new System.Random(731);
 Actor actor;
 int heroWounds,bossWounds,heroSample,bossSample;
 bool captive,mending;
 float breathDelay=2,stillness;
 readonly AudioSource throat;
 void Creature(string id,float gain,float pitch=1,float pan=0){
    if(!bank.TryGetValue(id,out var clip))return;
    throat.Stop();throat.clip=clip;throat.pitch=pitch;throat.panStereo=pan;
    throat.volume=effects*gain;throat.Play();
 }
 void Presence(World w,Actor a){
    float dt=Time.deltaTime;
    stillness=MoveTowards(stillness,(a.call>0||a.execution>0)?1:0,dt*3);
    if(!w.Haunting||a.hp<=0||a.call>0||a.execution>0)return;
    var e=w.enemies[0];float dx=e.x-a.x,dz=e.z-a.z;
    float dist=Sqrt(dx*dx+dz*dz),angle=a.yaw*Deg2Rad;
    float side=(dx*Cos(angle)-dz*Sin(angle))/Max(.1f,dist);
    bool behind=dx*Sin(angle)+dz*Cos(angle)<0;
    if(dist>20){breathDelay=Min(breathDelay,1.1f);return;}
    breathDelay-=dt;
    if(breathDelay>0||throat.isPlaying||e.wind>0||e.fire>0||e.roar>0||speech.isPlaying)return;
    float near=1-Clamp01(dist/20);
    Creature("rasp"+rng.Next(3),(.16f+.36f*near)*(behind?1:.74f),.85f+.22f*(float)rng.NextDouble(),side*.83f);
    breathDelay=4.7f+5*(float)rng.NextDouble()-near*1.9f;
 }
 int strikes,items,shrines,hits,dialogue,cast,burst,finalLine,lastFoot=-1;
 float lastHit,form,heal,pulse,death,voiceWait;
 bool called,paused,chasing;
 Stage stage;
 public float volume=.5f,effects=.7f,voices=.86f;
 public Soundscape(GameObject go){
    foreach(var clip in Resources.LoadAll<AudioClip>("AudioVale"))bank[clip.name]=clip;
    AudioSource Source(string label){
       var src=Shapes.Group(label,go.transform).gameObject.AddComponent<AudioSource>();
       src.playOnAwake=false;src.dopplerLevel=0;src.spatialBlend=0;return src;
    }
    score=Source("Mortalha");drums=Source("Pulso");speech=Source("Diálogo");
    speech.priority=16;throat=Source("Garganta");throat.priority=12;
    for(int i=0;i<fx.Length;i++)fx[i]=Source("Efeito "+i);
    double start=AudioSettings.dspTime+.28;
    void Music(AudioSource src,string id){
       src.volume=0;src.priority=24;src.loop=true;
       if(bank.TryGetValue(id,out var clip)){src.clip=clip;src.PlayScheduled(start);}
    }
    Music(score,"mortalha");Music(drums,"pulso");
 }
 void Sound(string id,float gain,float pitch=1,float delay=0,float pan=0){
    if(effects<=0||!bank.TryGetValue(id,out var clip))return;
    var src=fx[next++%fx.Length];src.Stop();src.clip=clip;
    src.volume=gain*effects;src.pitch=pitch;src.panStereo=pan;src.PlayDelayed(delay);
 }
 void Say(string id,bool priority=false){
    if(voices<=0||(!priority && (speech.isPlaying||voiceWait>0))||!bank.TryGetValue(id,out var clip))return;
    speech.Stop();speech.clip=clip;speech.volume=voices;speech.Play();voiceWait=clip.length+.45f;
 }
 void Mix(bool combat,bool quiet){
    float fade=1-Exp(-2.3f*Time.unscaledDeltaTime);
    float v=Lerp(1,.12f,stillness)*Clamp01(volume)*(quiet?.34f:speech.isPlaying?.42f:1);
    score.volume=Lerp(score.volume,v*(combat?.59f:.79f),fade);
    drums.volume=Lerp(drums.volume,combat?v*.69f:0,fade);
    speech.volume=voices;
 }
 void StopEffects(){throat.Stop();foreach(var src in fx)src.Stop();}
 public void Pause(){
    if(!paused){speech.Pause();StopEffects();paused=true;}
    Mix(false,true);
 }
 public void Play(World w,Actor a){
    if(paused){speech.UnPause();paused=false;}
    voiceWait=Max(0,voiceWait-Time.deltaTime);
    if(a==null){
       if(actor!=null){stillness=0;actor=null;speech.Stop();StopEffects();voiceWait=0;}
       Mix(false,false);return;
    }
    if(actor==null||actor.id!=a.id){
       called=chasing=enraged=captive=mending=false;stillness=0;breathDelay=2;lastHit=form=heal=pulse=death=0;finalLine=0;
       heroWounds=a.wounds;bossWounds=w.wounds;
       items=w.items;shrines=w.shrines;strikes=a.strikes;hits=a.hits;
       scares=a.scares;rush=0;dialogue=a.dialogue;cast=w.casts;burst=w.bursts;stage=w.stage;
    }
    actor=a;Presence(w,a);
    bool scream=w.Haunting&&w.enemies[0].roar>0;
    bool healNow=w.Haunting&&w.enemies[0].regenerating>0;
    if(scream&&!enraged){Creature("snarl",.76f);}
    if(healNow&&!mending)Sound("mend",.58f);
    if(w.Bound&&!captive)Creature("husk",.64f);
    if(!w.Bound&&captive&&w.Haunting)Sound("unbind",.56f);
    enraged=scream;captive=w.Bound;mending=healNow;
    bool end=w.stage==Stage.Purificada && w.timer>0;
    Mix(w.stage==Stage.Confronto||w.alerted,a.call>0||a.hp<=0||w.stage==Stage.Purificada);
    if(end){
       int line=w.timer>11.8f?1:w.timer>8.6f?2:w.timer>5.8f?3:w.timer>2?4:5;
       if(line!=finalLine){if(line==1){speech.Stop();Creature("husk",.38f,.84f);}else if(line==3)Say("little",true);else if(line==5)Sound("unbind",.4f);finalLine=line;}
    }else finalLine=0;
    if(w.stage!=stage){
       if(w.stage==Stage.Investigacao)Say("start",true);
       if(w.stage==Stage.Confronto)Creature("rattle",.71f);
       if(w.stage==Stage.Derrotada)Say("heroend",true);
       stage=w.stage;
    }
    if(w.Pursuit&&!chasing)Creature("rattle",.6f,.8f);
    chasing=w.Pursuit;
    if(a.dialogue!=dialogue){Say(a.speaker==-1?"rescue2":a.speaker==0?"rescue":"npc"+a.speaker,true);dialogue=a.dialogue;}
    if(a.footContact!=0&&!end){
       bool inside=Abs(a.x)>7&&Abs(a.x)<14&&a.z>6&&a.z<30;
       string floor=inside?"wood":Abs(a.x)<1.65f||Abs(Abs(a.x)-21)<1?"concrete":"grass";
       lastFoot=(lastFoot+1+rng.Next(3))%4;
       Sound(floor+lastFoot,a.running?.32f:.22f,.93f+.11f*(float)rng.NextDouble(),0,a.footContact==1?.09f:-.09f);
    }
    if(a.wounds!=heroWounds){
       heroSample=(heroSample+1+rng.Next(2))%3;
       Sound("wound"+heroSample,.78f,.94f+.12f*(float)rng.NextDouble());heroWounds=a.wounds;
    }
    if(w.wounds!=bossWounds){
       bossSample=(bossSample+1+rng.Next(2))%3;
       Sound("shatter"+bossSample,.69f,.9f+.15f*(float)rng.NextDouble());bossWounds=w.wounds;
    }
    if(a.death>0 && death==0)Say("death",true);
    if(a.strikes!=strikes){
       if(a.motion==5){Sound("cast"+a.profile.role,.72f);Say((spoken++%2==0?"hero":"b")+a.profile.role);}
       else Sound("swing"+Clamp(a.motion,1,4),.61f,.94f+.1f*(float)rng.NextDouble());
    }
    if(hits!=a.hits)Sound("hit",.33f,a.motion==4?.78f:1,0);
    if(a.pulse>pulse)Sound(a.pulse>.6f?"seal":"parry",.51f);
    if(a.heal>heal){Sound("cure",.47f);if(a.heal>1)Say("heal");}
    if(a.form>form){Sound("form",.68f);Say(spoken++%2==0?"heroform":"formb");}
    if(items!=w.items||shrines!=w.shrines)Sound("ring",.36f);
    if(a.execution>0 && rush<=0){Sound("rush",.69f);Creature("pounce",.8f);}
    if(a.scares!=scares){Sound("castaway",.7f);scares=a.scares;}
    rush=a.execution;
    if(a.call>0&&!called){speech.Stop();voiceWait=2.45f;Creature("edict",.95f);breathDelay=3;}

    if(w.casts!=cast){
       Sound("curse"+w.spell,.62f);
       if(w.spell==6)Creature("snarl",.55f,1.21f);
    }
    if(w.bursts!=burst){
       bool heavy=w.spell==12||w.spell==8||w.spell==9||w.spell==7||w.spell==2;
       Sound(w.spell>=4?"break"+w.spell:"boom",heavy?.43f:.58f,w.spell>=4?1:.73f+w.spell*.09f);
       if(heavy)Sound("fracture",.52f,w.spell==9?.8f:w.spell==8?1:1.23f);
    }
    cast=w.casts;burst=w.bursts;called=a.call>0;lastHit=a.flash;strikes=a.strikes;
    hits=a.hits;form=a.form;items=w.items;shrines=w.shrines;heal=a.heal;pulse=a.pulse;death=a.death;
 }
}
}