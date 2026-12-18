using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
using static Noroi.Shapes;
namespace Noroi {
public sealed partial class Figure {
    public Transform root,arm,leg,other,skirt,ring,flame,head,bladeTip;
    public Light light;
    readonly Profile profile;
    readonly bool ghost,echo;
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
    public Figure(Transform parent,Profile p,bool monster=false,bool echo=false){
        profile=p;ghost=monster;this.echo=echo;role=Clamp(profile.role,0,2);
        root=Group("Portador_Kagura");Rig();
        var owned=root.gameObject.AddComponent<FigureLifetime>();
        if(!ghost){
            owned.avatar=AvatarForRig();
            if(owned.avatar && owned.avatar.isValid && owned.avatar.isHuman){
                var animator=root.gameObject.AddComponent<Animator>();
                animator.avatar=owned.avatar;animator.applyRootMotion=false;
            }
        }
        var near=Outfit(false);var far=Outfit(true);
        owned.closeMesh=near.sharedMesh;owned.farMesh=far.sharedMesh;
        var lod=root.gameObject.AddComponent<LODGroup>();
        lod.SetLODs(new[]{new LOD(.135f,new Renderer[]{near}),new LOD(.008f,new Renderer[]{far})});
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
    float walk,phase,run,guard,attackDuration,attackAge,dead,stun,enchant,ability,interact;
    int strikeCount;
    Vector3 previous,travel=Vector3.forward;
    float previousRead,lastForm,lastSkill;
    bool tracking;
    public void Idle(){
        float t=Time.time;
        spine.localRotation=R(-1.3f+Sin(t*2)*1.1f);
        chest.localRotation=R(0,-5+Sin(t)*1.5f);
        neck.localRotation=R(2,4,1);
        head.localRotation=R(Sin(t*2)*1.6f,Sin(t*.7f)*4);
        for(int i=0;i<2;i++){
            int s=i*2-1;
            upper[i].localRotation=R(7+3*Sin(t+i),s*-6,s*6);
            elbow[i].localRotation=R(-14);
            hand[i].localRotation=R(i==1?24:0,i==1?32:0);
            thigh[i].localRotation=R(s*3-3,s*8,3*s);
            knee[i].localRotation=R(6);
            foot[i].localRotation=R(-s*3-2);
        }
        Flow(t,0);
    }
    void Flow(float t,float speed){
        tail.localRotation=R(3+10*speed+3*Sin(t*2),Sin(t*2.3f)*4,4*Sin(t*1.8f));
        cloak.localRotation=R(4+speed*13+3*Sin(t*2.6f),4*Sin(t*1.8f),2*Sin(t*1.65f));
        for(int i=0;i<2;i++)ribbon[i].localRotation=R(8+speed*31+(6+8*speed)*Sin(t*4+i),0,(2*i-1)*9+Sin(t*3+i)*7);
    }
    static float Damp(float x,float y,float k)=>Lerp(x,y,1-Exp(-Time.deltaTime*k));
    public void Pose(Actor a,World w){
        float dt=Min(Time.deltaTime,.1f),t=Time.time;
        Vector3 dest=P(a.x,a.y,a.z);
        Vector3 delta=dest-previous;delta.y=0;
        root.position=dest;
        Quaternion facing=R(0,a.yaw);
        if(!tracking||delta.sqrMagnitude>1){root.rotation=facing;delta=Vector3.zero;tracking=true;}
        else root.rotation=Quaternion.Slerp(root.rotation,facing,1-Exp(-dt*18));
        previous=dest;
        if(delta.sqrMagnitude>.00001f)travel=Vector3.Lerp(travel,Quaternion.Inverse(facing)*delta.normalized,1-Exp(-dt*14));
        run=Damp(run,a.running?1:0,9);walk=Damp(walk,a.moving?1:0,12);
        phase+=delta.magnitude*2*PI/Lerp(2,2.75f,run);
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
        float step=Sin(phase)*walk,breath=Sin(t*2.15f);
        hip.localPosition=P(.018f*Cos(phase)*walk,.938f+.003f*breath-.039f*Abs(step)-.09f*dodge-.05f*pick-.80f*dead,.06f*dodge);
        hip.localRotation=R(84*dead,step*6,2.4f*step);
        spine.localRotation=R(1+breath*1.1f+walk*(6+6*run)+34*dodge+22*pick-13*recoil+12*stun,-sweep*33+step*3,-travel.x*walk*7+12*dodge);
        chest.localRotation=R(-2-power*cut*7,-step*7-sweep*23-guard*17,-8*stun);
        neck.localRotation=R(-walk*6,0,2*Sin(t));
        head.localRotation=R(2+stun*16+16*dead-14*recoil+Sin(t*2),-travel.x*walk*12+Sin(t*.69f)*3);
        for(int i=0;i<2;i++){
            int s=2*i-1;
            float stride=s*step, lift=Max(0,s*Cos(phase))*walk;
            float kneeBend=6+lift*(36+24*run)+dodge*(s>0?61:31);
            thigh[i].localRotation=R(-stride*travel.z*(32+11*run)-kneeBend*.48f-4*dodge+s*2,s*5,3*s+stride*travel.x*22);
            knee[i].localRotation=R(kneeBend);
            foot[i].localRotation=R(-kneeBend*.43f+lift*15,0,-3*s);
            float action=i==1?cut*(75+24*power):pick*45;
            float pitch=4+stride*(18+15*run)-action-guard*44-cast*66-stun*38+recoil*11;
            upper[i].localRotation=R(pitch,s*5-s*guard*23-(i==1?43*sweep:0),s*(7+13*stun+27*cast+9*dodge));
            elbow[i].localRotation=R(-15-run*34-guard*53+cut*7);
            hand[i].localRotation=i==1?R(28+run*18+cut*47+guard*35,37-guard*82-sweep*36,guard*56):R(-6);
        }
        formation.localScale=Vector3.one*Max(.001f,enchant);
        Flow(t,walk*.6f+run*.4f);
        flame.localPosition=P(-.56f+.06f*Sin(t*2.15f),1.28f+.06f*Sin(3*t)+.15f*cast,.15f);
        light.range=Kurohana.Flame(w,a);light.color=Tint(a.flash>0?Red:a.form>0?Gold:Ice);
        light.intensity=a.hp<=0?0:2.1f+.17f*Sin(t*8)+enchant*1.5f;
    }
    public void Haunt(float wind,float flash,float fade,float rage){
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
        Flow(t,prep*.55f);
    }
}
}
