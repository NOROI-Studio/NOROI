using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
using static Noroi.Shapes;
namespace Noroi {
public sealed partial class Figure {
    public Transform root,arm,leg,other,skirt,ring,flame,head,bladeTip;
    public Light light;
    readonly Profile profile;
    readonly Portador hero;
    readonly bool ghost,echo,kin;
    readonly int role;
    readonly List<Transform> bones=new List<Transform>();
    readonly List<HumanBone> humanoid=new List<HumanBone>();
    Transform hip,spine,chest,neck,tail,cloak,formation;
    readonly Transform[] shoulders=new Transform[2],upper=new Transform[2],elbow=new Transform[2],hand=new Transform[2],
       thigh=new Transform[2],knee=new Transform[2],foot=new Transform[2],ribbon=new Transform[2];
    static Vector3 P(float x,float y,float z=0)=>new Vector3(x,y,z);
    static Quaternion R(float x,float y=0,float z=0)=>Quaternion.Euler(x,y,z);
    Transform Joint(Transform parent,string label,Vector3 point,bool human=true){
        Transform t=Group(label,parent);
        t.position=root.TransformPoint(point);bones.Add(t);
        if(human)humanoid.Add(new HumanBone{boneName=label,humanName=label,limit=new HumanLimit{useDefaultValues=true}});
        return t;
    }
    void Rig(){
        hip=Joint(root,"Hips",P(0,.938f));
        spine=Joint(hip,"Spine",P(0,1.061f));
        chest=Joint(spine,"Chest",P(0,1.26f));
        neck=Joint(chest,"Neck",P(0,1.492f));
        head=Joint(neck,"Head",P(0,1.572f,.012f));
        if(ghost&&!echo)NightmareRig();
        tail=Joint(head,"Trança",P(0,1.65f,-.107f),false);
        cloak=Joint(chest,"Manto",P(0,1.39f,-.148f),false);
        formation=Joint(head,"Consagração",P(0,1.725f,.056f),false);
        for(int i=0;i<2;i++){
            int s=2*i-1;string side=i==0?"Left":"Right";
            shoulders[i]=Joint(chest,side+"Shoulder",P(.077f*s,1.44f));
            upper[i]=Joint(shoulders[i],side+"UpperArm",P(.229f*s,1.425f));
            elbow[i]=Joint(upper[i],side+"LowerArm",P(.258f*s,1.122f,-.008f));
            hand[i]=Joint(elbow[i],side+"Hand",P(.27f*s,.873f,.014f));
            thigh[i]=Joint(hip,side+"UpperLeg",P(.099f*s,.916f));
            knee[i]=Joint(thigh[i],side+"LowerLeg",P(.103f*s,.495f,.018f));
            foot[i]=Joint(knee[i],side+"Foot",P(.111f*s,.104f,-.002f));
            Joint(foot[i],side+"Toes",P(.111f*s,.037f,.155f));
            ribbon[i]=Joint(hip,"Cordão"+side,P(.111f*s,.984f,-.16f),false);
        }
        bladeTip=Joint(hand[1],"Ponta",ghost?P(.28f,.735f,1.44f):P(.274f,.795f,1.013f),false);
        arm=upper[1];leg=thigh[0];other=thigh[1];skirt=hip;ring=formation;
    }
    Avatar AvatarForRig(){
        // The modelling pose has lowered arms. Supply the avatar solver with a separate T stance.
        for(int i=0;i<2;i++)upper[i].localRotation=R(0,0,(2*i-1)*85);
        var skeleton=new SkeletonBone[bones.Count+1];
        for(int i=0;i<skeleton.Length;i++){
            Transform t=i==0?root:bones[i-1];
            skeleton[i]=new SkeletonBone{name=t.name,position=t.localPosition,rotation=t.localRotation,scale=t.localScale};
        }
        var desc=new HumanDescription{human=humanoid.ToArray(),skeleton=skeleton,
            upperArmTwist=.5f,lowerArmTwist=.5f,upperLegTwist=.5f,lowerLegTwist=.5f,armStretch=.04f,legStretch=.04f};
        var avatar=AvatarBuilder.BuildHumanAvatar(root.gameObject,desc);
        for(int i=0;i<2;i++)upper[i].localRotation=Quaternion.identity;
        return avatar;
    }
    public Figure(Transform parent,Profile p,bool monster=false,bool echo=false,bool resident=false,bool family=false){
        kin=family;
        profile=p;ghost=monster;this.echo=echo;role=Clamp(profile.role,0,2);
        root=Group("Portador_Kagura");
        if(!ghost && !resident && !kin){
            root.SetParent(parent,false);root.name=p.name;
            hero=new Portador(this,p);return;
        }
        Rig();
        var owned=root.gameObject.AddComponent<FigureLifetime>();
        if(!ghost&&!kin){
            owned.avatar=AvatarForRig();
            if(owned.avatar && owned.avatar.isValid && owned.avatar.isHuman){
                var animator=root.gameObject.AddComponent<Animator>();
                animator.avatar=owned.avatar;animator.applyRootMotion=false;
            }
        }
        var near=Outfit(false);var far=Outfit(true);
        owned.closeMesh=near.sharedMesh;owned.farMesh=far.sharedMesh;
        var lod=root.gameObject.AddComponent<LODGroup>();
        lod.SetLODs(new[]{new LOD(ghost&&!echo||kin?.086f:.135f,new Renderer[]{near}),new LOD(.008f,new Renderer[]{far})});
        lod.localReferencePoint=Vector3.up;lod.size=2.12f;
        root.SetParent(parent,false);
        root.name=ghost?(echo?"Eco de Linha":"Fusuma"):profile.name;
        root.localScale=ghost?Vector3.one:P(.9f+p.body*.1f,.92f+p.height*.08f,.95f+p.body*.05f);
        if(!ghost){
            flame=Group("Chama",root,-.5f,1.2f,.1f);light=Lamp(root,Ice,-.42f,1.38f,0,4,1.7f);
        }
        formation.localScale=Vector3.one*.001f;
        Idle();
    }
    float tilt,phaseSpeed,walk,phase,run,guard,attackDuration,attackAge,dead,stun,enchant,ability,interact;
    int strikeCount;
    Vector3 previous,travel=Vector3.forward;
    float previousRead,lastForm,lastSkill;
    bool tracking;
    public void Idle(){
        if(hero!=null){hero.Idle();return;}
        float t=Time.time;
        spine.localRotation=R(-1.3f+Sin(t*2)*1.1f);
        chest.localRotation=R(0,-5+Sin(t)*1.5f);
        neck.localRotation=R(2,4,1);
        head.localRotation=R(Sin(t*2)*1.6f,Sin(t*.7f)*4);
        for(int i=0;i<2;i++){
            int s=i*2-1;
            upper[i].localRotation=R((i==1?14:5)+2*Sin(t+i),s*-5,s*(i==1?9:5));
            elbow[i].localRotation=R(i==1?-34:-18);
            hand[i].localRotation=R(i==1?31:0,i==1?25:0);
            thigh[i].localRotation=R(s*6-5,s*8,2*s);
            knee[i].localRotation=R(i==1?7:11);
            foot[i].localRotation=R(-s*5-4);
        }
        Flow(t,0);
    }
    void Flow(float t,float speed){
        tail.localRotation=R(3+10*speed+3*Sin(t*2),Sin(t*2.3f)*4,4*Sin(t*1.8f));
        cloak.localRotation=R(5+speed*19+3*Sin(t*2.6f)+speed*5*Sin(phase*2),4*Sin(t*1.8f),2*Sin(t*1.65f));
        for(int i=0;i<2;i++)ribbon[i].localRotation=R(8+speed*31+(6+8*speed)*Sin(t*4+i),0,(2*i-1)*9+Sin(t*3+i)*7);
    }
    float frameTime;
    float Damp(float x,float y,float k)=>Lerp(x,y,1-Exp(-frameTime*k));
    readonly float[] floorOffset=new float[2];

    // Solve a triangle in world space. The pole is just outside the knee to prevent inward flips.
    void Plant(int i,Vector3 to,float toe,float dt){
        var u=thigh[i];var k=knee[i];var f=foot[i];int side=2*i-1;
        var anchor=root.TransformPoint(new Vector3(to.x,0,to.z));
        float floor=0;
        if(Physics.Raycast(anchor+Vector3.up*.32f,Vector3.down,out var hit,.64f,
                           Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore) && hit.normal.y>.65f)
            floor=Clamp(hit.point.y-anchor.y,-.14f,.19f);
        floorOffset[i]=Lerp(floorOffset[i],floor,1-Exp(-dt*24));
        Vector3 target=root.TransformPoint(to)+Vector3.up*floorOffset[i];
        var ray=target-u.position;
        float upperLen=Vector3.Distance(u.position,k.position),lowerLen=Vector3.Distance(k.position,f.position);
        float d=Clamp(ray.magnitude,Abs(upperLen-lowerLen)+.001f,upperLen+lowerLen-.0001f);
        float along=(upperLen*upperLen+d*d-lowerLen*lowerLen)/(2*d);
        Vector3 pole=Vector3.ProjectOnPlane(root.forward+root.right*(side*.14f),ray).normalized;
        var mid=ray.normalized*along+pole*Sqrt(Max(0,upperLen*upperLen-along*along));
        // Reset twists before solving, so turning for long periods never winds up the leg.
        u.localRotation=k.localRotation=Quaternion.identity;
        u.rotation=Quaternion.FromToRotation(k.position-u.position,mid)*u.rotation;
        k.rotation=Quaternion.FromToRotation(f.position-k.position,target-k.position)*k.rotation;
        f.rotation=root.rotation*R(toe,side*6,0);
    }
    // The planted foot travels back by the exact distance covered by the hips.
    // A Hermite swing preserves velocity at toe-off and heel strike.
    float Stride(int i,float cycle,float length,float stance,float amount,float crouch,float dodge){
        int side=i*2-1;
        float u=Repeat(cycle+i*.5f,1);
        float half=length*stance*.5f;
        float swing=Clamp01((u-stance)/(1-stance));
        float arc=Sin(PI*swing);
        float z=u<stance ? half-length*u :
            -half+length*(swing*swing*(3-2*swing)-(1-stance)*swing);
        float lift=arc*arc*(.135f+.18f*run)*(1.32f-.72f*swing);
        float toe=arc*(29+23*run)*Sin(PI*(swing+.21f));
        float lateral=travel.x*z*amount;
        var dest=P(side*(.128f-.039f*amount+.045f*crouch)+lateral,
                   .105f+lift*amount+.085f*dodge*(i==1?1:0),
                   travel.z*z*amount-side*(.062f*(1-amount)+.105f*crouch+.155f*dodge));
        Plant(i,dest,toe*amount,frameTime);
        return z/Max(.1f,half)*amount;
    }
    public void Pose(Actor a,World w,Vector3 dest)=>Pose(a,w,dest,Time.deltaTime,Time.time);
    public void Pose(Actor a,World w,Vector3 dest,float elapsed,float t){
        if(hero!=null){hero.Pose(a,w,dest,elapsed,t);return;}
        float dt=frameTime=Clamp(elapsed,.0001f,.1f);
        Vector3 delta=dest-previous;delta.y=0;
        bool snap=!tracking||delta.sqrMagnitude>1;
        Quaternion facing=R(0,a.yaw);
        if(snap){
            root.rotation=facing;delta=Vector3.zero;tracking=true;
            phaseSpeed=walk=run=tilt=phase=0;travel=Vector3.forward;
            floorOffset[0]=floorOffset[1]=0;
        }else{
            float response=a.swing>0?23:12;
            root.rotation=Quaternion.Slerp(root.rotation,facing,1-Exp(-dt*response));
        }
        root.position=previous=dest;
        if(delta.sqrMagnitude>.000001f)
            travel=Vector3.Lerp(travel,Quaternion.Inverse(root.rotation)*delta.normalized,1-Exp(-dt*20));
        float meters=a.roll>0?0:delta.magnitude;
        phaseSpeed=Damp(phaseSpeed,meters/dt,18);
        run=Damp(run,InverseLerp(4,6.25f,phaseSpeed),10);
        walk=Damp(walk,InverseLerp(.03f,1.7f,phaseSpeed),18);
        float length=Lerp(Lerp(1.35f,2.15f,InverseLerp(1.7f,3.85f,phaseSpeed)),3.36f,run)*root.localScale.y;
        // Limit reach so heel strike stays inside the leg's working arc.
        float stance=Min(.49f,.692f*root.localScale.y/length);
        phase=Repeat(phase+meters*2*PI/length,2*PI);
        tilt=Damp(tilt,Clamp(Mathf.DeltaAngle(root.eulerAngles.y,a.yaw)*.14f,-10,10)*walk,11);
        guard=Damp(guard,a.guard>0?1:0,17);
        dead=Damp(dead,a.hp<=0?1:0,5);
        stun=Damp(stun,a.execution>0||a.root>0?1:0,12);
        enchant=Damp(enchant,a.form>0?1:0,8);
        if(a.read>previousRead+.1f)interact=.54f;
        previousRead=a.read;
        if(a.form>lastForm+.1f||a.cd>lastSkill+.1f)ability=.72f;
        lastForm=a.form;lastSkill=a.cd;
        if(a.strikes!=strikeCount){strikeCount=a.strikes;attackDuration=a.swing>.36f?.65f:.35f;attackAge=0;}
        attackAge+=dt;
        float u=attackDuration>0?Clamp01(attackAge/attackDuration):1;
        float cut=Sin(PI*u),power=attackDuration>.36f?1:0,sweep=Sin(2*PI*u)*(a.combo%2==0?1:-1);
        float recoil=Clamp01(a.flash*5),dodge=a.roll>0?Sin(PI*Clamp01(a.roll/.34f)):0;
        float pick=Sin(PI*interact/.54f),cast=Sin(PI*ability/.72f);
        interact=Max(0,interact-dt);ability=Max(0,ability-dt);
        float gait=walk*(1-dodge)*(1-dead);
        float step=Cos(phase)*gait,breath=Sin(t*2.15f);
        float idle=(1-gait)*(1-guard);
        float weight=Cos(phase-PI*stance)*gait;
        float sink=(.5f+.5f*Cos(2*phase-PI*stance*2))*gait;
        float crouch=guard*.58f+cut*.36f;
        hip.localPosition=P(-.026f*weight+.017f*idle*Sin(t*.92f),
            .921f+.004f*breath-.056f*gait-.042f*sink-.063f*crouch-.112f*dodge-.05f*pick-.74f*dead,
            .024f*gait+.065f*dodge+.038f*cut);
        hip.localRotation=R(2+3*run+76*dead,step*7+idle*9-14*sweep,3*weight-tilt*.25f);
        spine.localRotation=R(1+breath*1.1f+gait*(4+5*run)+31*dodge+18*pick-13*recoil+12*stun,
            -sweep*22-step*6,-travel.x*gait*6-tilt*.65f+10*dodge);
        chest.localRotation=R(-3-power*cut*7,-step*10-sweep*21-guard*17-17*idle,-8*stun-tilt*.28f);
        neck.localRotation=R(-gait*6-3*run,step*5+idle*4,Sin(t));
        head.localRotation=R(1+stun*16+16*dead-14*recoil+Sin(t*2),tilt*.6f+step*3+Sin(t*.69f)*3,tilt*.5f);
        for(int i=0;i<2;i++){
            int s=2*i-1;
            float stride=Stride(i,phase/(2*PI),length/root.localScale.y,stance,gait,crouch,dodge);
            float swingArm=Clamp(stride,-1,1)*(22+15*run)*travel.z;
            float action=i==1?cut*(83+20*power):pick*45-cut*17;
            shoulders[i].localRotation=R(-1.8f*breath,-s*stride*6,s*(1.4f*breath+3*cut));
            float pitch=(i==1?14:6)+swingArm*(i==1?.62f:1)-action-guard*44-cast*66-stun*38+recoil*11;
            upper[i].localRotation=R(pitch,s*6-s*guard*23-(i==1?47*sweep:0),s*((i==1?9:5)+13*stun+27*cast+9*dodge+4*run));
            elbow[i].localRotation=R((i==1?-34:-18)-run*(i==1?33:49)-guard*43+cut*8+stride*5+idle*2*breath);
            hand[i].localRotation=i==1?R(31+run*11+cut*37+guard*35,25-guard*75-sweep*36,guard*56):R(-6+stride*5);
            if(i==1){
                // Keep the blade clear of the ground through the backswing.
                float carry=(1-cut)*(1-guard)*(1-cast)*(1-stun)*(1-dodge);
                Vector3 blade=root.TransformDirection(P(.48f+.08f*run,-.24f-.09f*stride,.88f).normalized);
                Quaternion aim=Quaternion.FromToRotation(hand[i].forward,blade);
                hand[i].rotation=Quaternion.Slerp(Quaternion.identity,aim,carry)*hand[i].rotation;
            }
        }
        formation.localScale=Vector3.one*Max(.001f,enchant);
        Flow(t,walk*.6f+run*.4f);
        flame.localPosition=P(-.56f+.06f*Sin(t*2.15f),1.28f+.06f*Sin(3*t)+.15f*cast,.15f);
        light.range=Kurohana.Flame(w,a);light.color=Tint(a.flash>0?Red:a.form>0?Gold:Ice);
        light.intensity=a.hp<=0?0:2.1f+.17f*Sin(t*8)+enchant*1.5f;
    }
    float gliding,release,oldWind,runningBlend;
    public void Reunion(float age,bool daughter,float embrace){
        Idle();
        float turn=SmoothStep(0,1,embrace);
        float glance=daughter?0:SmoothStep(0,1,InverseLerp(3.4f,5,age))*(1-turn);
          head.localRotation=R((daughter?-21:24)*turn+glance*8,5*Sin(age)+glance*19,glance*-5);
        spine.localRotation=R(daughter?-4:turn*17);
        for(int j=0;j<2;j++){
           int s=2*j-1;
           upper[j].localRotation=R(Lerp(6,daughter?-107:-54,turn),s*8,s*9);
           elbow[j].localRotation=R(-15-turn*19);
        }
    }
    float ghostStride;
    public void Dance(Spirit e,bool bound){
        float dt=Time.deltaTime;
        float distance=travelDistance;
        bool running=e!=null&&e.running&&!bound&&e.wind<=0&&e.roar<=0;
        runningBlend=Lerp(runningBlend,running?1:0,1-Exp(-dt*13));
        if(distance<1.5f)ghostStride=Repeat(ghostStride+distance/4.4f,1);
        float beat=Sin(ghostStride*2*PI);
        if(runningBlend>.01f){
           for(int i=0;i<2;i++){
              int b=58+5*i;float s=2*i-1;
              thigh[i].localRotation=Quaternion.Slerp(thigh[i].localRotation,Portador.Gait(b,ghostStride),runningBlend);
              knee[i].localRotation=Quaternion.Slerp(knee[i].localRotation,Portador.Gait(b-1,ghostStride),runningBlend);
              foot[i].localRotation=Quaternion.Slerp(foot[i].localRotation,Portador.Gait(b-2,ghostStride),runningBlend);
              upper[i].localRotation=Quaternion.Slerp(upper[i].localRotation,R(s*beat*49-21,0,s*16),runningBlend);
              elbow[i].localRotation=Quaternion.Slerp(elbow[i].localRotation,R(-62+beat*s*21),runningBlend);
           }
           hip.localPosition+=Vector3.up*runningBlend*(.074f*Abs(beat)-.055f);
           chest.localRotation*=R(0,beat*14*runningBlend);
        }
        if(bound){
           hip.localPosition=P(0,.49f,0);spine.localRotation=R(23);head.localRotation=R(37+Sin(Time.time)*6);
           for(int i=0;i<2;i++){upper[i].localRotation=R(-12,0,4*(2*i-1));elbow[i].localRotation=R(-76,0,0);thigh[i].localRotation=R(-64);knee[i].localRotation=R(132);}
        }else if(e!=null){
           float t=Time.time;
           float stalkMotion=(1-runningBlend)*Clamp01(1-e.wind*3)*Clamp01(1-release*4);
           if(e.roar<=0&&e.regenerating<=0){
              float arch=Pow(Max(0,Sin(t*1.7f)),5)*stalkMotion;
              hip.localRotation=R(4*Sin(t*2),-9*Sin(t*2.33f),5*Sin(t*1.17f));
              hip.localPosition+=P(0,-.13f*arch,0);
              spine.localRotation*=R(31*arch,13*Sin(t*2.33f),9*Sin(t*1.6f)*stalkMotion);
              neck.localRotation=R(-23*arch,3*Sin(5*t),-6*Sin(t*1.6f));
              for(int j=0;j<2;j++){
                 float q=Sin(t*2.72f+PI*j),s=j*2-1;
                 elbow[j].localRotation*=R(-stalkMotion*(26+22*q),0,14*s*q);
                 hand[j].localRotation*=R(stalkMotion*(39+31*q),28*q,s*18);
              }
           }
           if(e.mode==12&&(e.wind>0||e.fire>0)){
              float lift=SmoothStep(0,1,1-e.wind/1.32f);
              float toss=e.fire>0?SmoothStep(0,1,(e.flight-e.fire)*4.5f):0;
              hip.localPosition+=P(0,-.24f*(1-lift)-.11f*toss,0);
              spine.localRotation=R(46-67*lift+56*toss,-21+39*toss,0);
              chest.localRotation=R(-12*lift+34*toss,12,0);
              head.localRotation=R(-16+9*lift-12*toss,0,-9);
              for(int j=0;j<2;j++){
                 float s=j*2-1;
                 upper[j].localRotation=R(-29-136*lift+96*toss,0,s*(23+25*toss));
                 elbow[j].localRotation=R(-33+28*lift-12*toss);
                 hand[j].localRotation=R(-24+54*toss,0,s*21);
                 knee[j].localRotation=R(39*(1-lift)+23*toss);
              }
           }
           if(e.roar>0){
              float rise=Sin(e.roar*PI);
              head.localRotation=R(-36*rise,0,3*Sin(Time.time*27));
              spine.localRotation=R(-20*rise);
              for(int i=0;i<2;i++)upper[i].localRotation=R(-25,0,(2*i-1)*(30+63*rise));
           }
           if(e.regenerating>0){head.localRotation=R(32);for(int i=0;i<2;i++)elbow[i].localRotation=R(-102,0,(2*i-1)*26);}
           if(e.mode==8&&e.wind>0)upper[1].localRotation=R(-132+e.wind*60,12,19);
           if(e.mode==9&&e.wind>0)for(int i=0;i<2;i++)upper[i].localRotation=R(-83*e.wind,0,(2*i-1)*96*(1-Clamp01(e.wind)));
        }
    }
    float travelDistance;

    Vector3 hauntingSpot;
    public void Haunt(float wind,float flash,float fade,float rage,int mode=0,bool rush=false){
        float dt=Time.deltaTime;
        hip.localRotation=neck.localRotation=Quaternion.identity;
        var delta=root.position-hauntingSpot;travelDistance=delta.magnitude;hauntingSpot=root.position;
        gliding=Lerp(gliding,delta.sqrMagnitude>.00001f?1:0,1-Exp(-dt*11));
        if(oldWind>0&&wind<=0)release=.38f;oldWind=wind;
        release=Max(0,release-dt);
        float snap=Sin(release/.38f*PI);
        float glide=gliding*(1-wind*.5f);
        float sign=mode%2==0?1:-1;
        float t=Time.time;
        float twitch=echo?Sign(Sin(t*5))*6:0;
        float prep=wind>0?Clamp01((1.1f-wind)*1.4f):0,fall=1-Clamp01(fade);
        hip.localPosition=P(.035f*Sin(t*2),.94f+.032f*Sin(t*2.7f)-fall*.62f);
        spine.localRotation=R((echo?21:5)+fall*44-flash*70+rage*4,7*Sin(t),5*Sin(t*2)+twitch);
        chest.localRotation=R(-8+prep*14,prep*-31);
        head.localRotation=R(9+14*fall+6*Sin(t*1.8f),7*Sin(t*.9f),-11+5*Sin(t*2)-twitch);
        for(int i=0;i<2;i++){
            int s=2*i-1;
            upper[i].localRotation=R(-16+Sin(t+i)*8-prep*(i==1?100:53),i==1?18:-15,s*(17+prep*26+rage*14)+twitch);
            elbow[i].localRotation=R(-10-prep*24+Sin(t*3+i)*10);
            hand[i].localRotation=R(i==1?25+prep*54:0,i==1?32-prep*36:0);
            thigh[i].localRotation=R(6+s*5-fall*68,0,s*4);
            knee[i].localRotation=R(fall*120+14);
        }
        if(!echo){
           float lift=mode==7?.49f:mode==6?.25f:.09f;
           hip.localPosition+=P(.08f*Sin(t*4)*glide,.075f*Sin(t*3)+lift*prep+(rush?.18f:0),snap*.26f);
           spine.localRotation*=R((rush?31:glide*17)+snap*29,-sign*prep*18,glide*7*Sin(t*4));
           chest.localRotation*=R(-prep*21,sign*snap*52,sign*prep*14);
           float jerk=Pow(Max(0,Sin(t*2.36f)),16);
           head.localRotation*=R(-glide*15-prep*20,jerk*23,jerk*32+prep*sign*18);
           for(int j=0;j<2;j++){
              int s=j*2-1;
              upper[j].localRotation*=R(glide*29-snap*48-prep*(mode==7?47:10),s*prep*20,s*(prep*(mode==5?59:24)+glide*18));
              elbow[j].localRotation*=R(-glide*11+snap*35,0,s*prep*24);
              hand[j].localRotation*=R(Sin(9*t+j)*14,0,s*prep*51);
              thigh[j].localRotation*=R(glide*(21+s*9*Sin(4*t)),0,0);
              if(rush){upper[j].localRotation=R(-128,s*8,s*19);elbow[j].localRotation=R(-23);}
           }
        }
        Flow(t,prep*.55f+glide*.66f+snap);
        if(!echo)Unravel(wind,rage,rush,mode);
    }
}
}
