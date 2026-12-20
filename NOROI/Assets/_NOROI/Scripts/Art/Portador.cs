using System;
using System.IO;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
using static Noroi.Shapes;

namespace Noroi {
// The hero has his own skeleton. Model and motion data are baked by Tools/Hero/model.py.
internal sealed class Portador {
    const int Count=66;
    sealed class Clip {
        internal Vector3[] centre;
        internal Quaternion[,] q;
    }
    static Clip[] clips;
    static readonly string[] names=new string[Count];
    static readonly int[] parent=new int[Count];
    static readonly Vector3[] rest=new Vector3[Count];
    static readonly Dictionary<string,Mesh> cache=new();
    static readonly Dictionary<string,string[]> surfaces=new();
    static readonly Dictionary<string,Material> materials=new();
    static BinaryReader Data(string file)=>new BinaryReader(new MemoryStream(Resources.Load<TextAsset>("Portador/"+file).bytes));
    static string Word(BinaryReader r)=>new string(r.ReadChars(r.ReadInt32()));
    static Vector3 Vec(BinaryReader r)=>new Vector3(r.ReadSingle(),r.ReadSingle(),r.ReadSingle());
    internal static Quaternion Gait(int bone,float phase){
        Load();var clip=clips[2];
        float f=Repeat(phase,1)*(clip.centre.Length-1);
        int i=(int)f;
        return Quaternion.Slerp(clip.q[i,bone],clip.q[i+1,bone],f-i);
    }
    static void Load(){
        if(clips!=null)return;
        using var r=Data("Movement");
        if(r.ReadInt32()!=Count)throw new InvalidDataException("Esqueleto incompatível");
        for(int i=0;i<Count;i++){names[i]=Word(r);parent[i]=r.ReadInt32();rest[i]=Vec(r);}
        var all=new Clip[r.ReadInt32()];
        for(int k=0;k<all.Length;k++){
            int n=r.ReadInt32();
            var c=all[k]=new Clip{centre=new Vector3[n],q=new Quaternion[n,Count]};
            for(int j=0;j<n;j++)c.centre[j]=Vec(r);
            for(int j=0;j<n;j++)for(int i=0;i<Count;i++){
                var v=Vec(r);c.q[j,i]=new Quaternion(v.x,v.y,v.z,r.ReadSingle());
            }
        }
        clips=all;
    }
    readonly Transform[] rig=new Transform[Count+2];
    readonly Profile profile;
    readonly Figure owner;
    readonly Transform blade;
    readonly Quaternion[] pose=new Quaternion[Count];
    Vector3 pelvis,previous;
    float travelAngle,cycle,moving,pace,fast,combat,guard,lean,side,roll,rollAge,attackPeriod=.5f,hitAge=5,hit,swirl;
    int strikes;
    bool tracking;
    Transform Joint(int i){
        if(rig[i])return rig[i];
        var p=parent[i]<0?owner.root:Joint(parent[i]);
        var b=rig[i]=Group(names[i],p);
        b.localPosition=rest[i]-(parent[i]<0?Vector3.zero:rest[parent[i]]);
        return b;
    }
    Material Fabric(string key){
        string tone=key switch{
            "skin"=>profile.skin==0?"FFECE1":"C49577",
            "Short" or "Loose" or "Tied" or "brow"=>profile.dye==0?"3D343F":"F2EFF2",
            "eyes"=>"FFF0E2","hairInk"=>profile.dye==0?"191620":"9F9AA5","hairSheen"=>profile.dye==0?"2A232D":"D4D1DE","ink"=>"18212F","silk"=>"B53B24","pants"=>"252936",
            "leather"=>"39262A","gold"=>"DBA45B","jade"=>"50BFD1","linen"=>"E4D4A9",
            "lacquer"=>"192636",_=>profile.role==0?"116361":profile.role==1?"732A31":"4F3967"
        };
        string id=key+tone;
        if(materials.TryGetValue(id,out var mat)&&mat)return mat;
        Texture2D tex=Resources.Load<Texture2D>("Portador/"+key);
        if(key.StartsWith("hair"))tex=Texture2D.whiteTexture;
        if(tex){
            mat=new Material(Resources.Load<Shader>("Portador/Portrait"));
            if(tex!=Texture2D.whiteTexture){tex.filterMode=FilterMode.Trilinear;tex.anisoLevel=8;}
            mat.mainTexture=tex;mat.color=Tint(tone);
            mat.SetFloat("_Cut",key=="brow"?.26f:key=="eyes"||key=="skin"?0:.3f);
            mat.SetFloat("_Hair",key=="Short"||key=="Tied"||key=="Loose"||key.StartsWith("hair")?1:0);
        }else{
            string kind=key=="leather"?"leather":key=="gold"||key=="lacquer"?"metal":"cloth";
            mat=new Material(Mat(tone,key=="jade",kind));
            mat.SetFloat("_Cull",0);
            if(key.StartsWith("hair")){mat.SetTexture("_BumpMap",null);mat.DisableKeyword("_NORMALMAP");}
            mat.SetFloat("_Smoothness",kind=="metal"?.5f:.24f);
        }
        mat.name=key;return materials[id]=mat;
    }
    void Wear(string file){
        var smr=Group(file,owner.root).gameObject.AddComponent<SkinnedMeshRenderer>();
        if(!Application.isMobilePlatform||VisualQuality.Level>=2)file+="HD";
        if(!cache.TryGetValue(file,out var mesh)||!mesh){
            using var r=Data(file);
            int n=r.ReadInt32();var v=new Vector3[n];var uv=new Vector2[n];var bw=new BoneWeight[n];
            for(int i=0;i<n;i++){
                v[i]=Vec(r);uv[i]=new Vector2(r.ReadSingle(),r.ReadSingle());
                bw[i]=new BoneWeight{boneIndex0=(int)r.ReadSingle(),boneIndex1=(int)r.ReadSingle(),
                    boneIndex2=(int)r.ReadSingle(),boneIndex3=(int)r.ReadSingle(),weight0=r.ReadSingle(),
                    weight1=r.ReadSingle(),weight2=r.ReadSingle(),weight3=r.ReadSingle()};
            }
            mesh=new Mesh{name=file};
            if(n>65534)mesh.indexFormat=UnityEngine.Rendering.IndexFormat.UInt32;
            mesh.vertices=v;mesh.uv=uv;mesh.boneWeights=bw;
            var bind=new Matrix4x4[rig.Length];
            for(int i=0;i<rig.Length;i++)bind[i]=rig[i].worldToLocalMatrix*owner.root.localToWorldMatrix;
            mesh.bindposes=bind;
            var slots=surfaces[file]=new string[r.ReadInt32()];mesh.subMeshCount=slots.Length;
            for(int i=0;i<slots.Length;i++){
                slots[i]=Word(r);var idx=new int[r.ReadInt32()];
                for(int j=0;j<idx.Length;j++)idx[j]=r.ReadInt32();
                mesh.SetTriangles(idx,i,false);
            }
            mesh.RecalculateBounds();mesh.RecalculateNormals();mesh.RecalculateTangents();
            cache[file]=mesh;
        }
        smr.bones=rig;smr.rootBone=rig[64];smr.sharedMesh=mesh;
        smr.sharedMaterials=Array.ConvertAll(surfaces[file],Fabric);
        smr.quality=SkinQuality.Bone4;smr.localBounds=new Bounds(Vector3.zero,new Vector3(3,3,3));
    }
    public Portador(Figure figure,Profile p){
        owner=figure;profile=p;Load();
        for(int i=0;i<Count;i++)Joint(i);
        for(int i=66;i<68;i++)rig[i]=Group("Faixa",rig[51],.09f,.179f,-.135f);
        Wear("Anatomy");Wear("Raiment");Wear("Visage");if(p.hair!=2)Wear("Fringe");Wear(p.hair==0?"Short":p.hair==1?"Tied":"Loose");
        rig[1].localScale=p.face==0?Vector3.one:new Vector3(1.08f,.977f,1.025f);
        figure.head=rig[1];figure.arm=rig[49];figure.leg=rig[58];figure.other=rig[63];figure.skirt=rig[64];
        figure.ring=Group("Selo",rig[1]);figure.ring.localScale=Vector3.one*.001f;
        for(int j=0;j<5;j++){float u=j*PI/4;Orb(figure.ring,p.role==1?Red:Gold,.17f*Cos(u),.12f+.12f*Sin(u),-.155f,.027f,true);}figure.flame=Group("Chama",figure.root,-.58f,1.32f,.15f);
        figure.light=Lamp(figure.root,Ice,-.76f,1.5f,.16f,4,.58f);
        blade=Group("Katana",rig[47],.084f,-.031f,.005f);
        var grip=Part(blade,"231F27",0,0,-.018f,.033f,.135f,.033f,false,PrimitiveType.Cylinder,false,"leather");
        grip.localRotation=Quaternion.Euler(90,0,0);
        for(int i=0;i<6;i++)Part(blade,"AE773D",0,0,-.135f+i*.042f,.037f,.003f,.037f,false,PrimitiveType.Cylinder,false,"metal").localRotation=Quaternion.Euler(90,0,0);
        Part(blade,"C69552",0,0,.122f,.109f,.009f,.109f,false,PrimitiveType.Cylinder,false,"metal").localRotation=Quaternion.Euler(90,0,0);
        var path=new Vector3[13];
        var steel=Spirits.Line(blade,Spirits.Fire("CFDAEA",0,.89f),.03f,13);
        for(int i=0;i<13;i++){float u=i/12f;path[i]=new Vector3(0,.063f*u*u,.124f+.868f*u);}
        steel.SetPositions(path);steel.widthCurve=new AnimationCurve(new Keyframe(0,1),new Keyframe(.87f,.77f),new Keyframe(1,.02f));
        figure.bladeTip=Group("Ponta",blade,0,.063f,.992f);
        figure.root.localScale=new Vector3(.93f+p.body*.07f,.94f+p.height*.06f,.95f+p.body*.05f);
        Idle();
    }
    void Blend(int id,float time,float weight,bool upper=false){
        if(weight<=.0001f)return;
        var clip=clips[id];float pos=Clamp01(time)*(clip.centre.Length-1);
        int j=Min((int)pos,clip.centre.Length-2);float f=pos-j;
        if(!upper)pelvis=Vector3.Lerp(pelvis,Vector3.Lerp(clip.centre[j],clip.centre[j+1],f),weight);
        for(int i=0;i<(upper?54:Count);i++){
            var target=Quaternion.Slerp(clip.q[j,i],clip.q[j+1,i],f);
            pose[i]=weight>=1?target:Quaternion.Slerp(pose[i],target,weight);
        }
    }
    void Apply(float t,float armed){
        for(int i=0;i<Count;i++)rig[i].localRotation=pose[i];
        rig[64].localPosition=pelvis;
        float turn=travelAngle*moving*(1-.25f*armed);
        rig[64].localRotation=Quaternion.Euler(0,turn,0)*rig[64].localRotation;
        rig[53].localRotation*=Quaternion.Euler(0,-turn*.35f,0);
        rig[51].localRotation*=Quaternion.Euler(0,lean*.36f-turn*.5f,-lean-side*3);
        rig[1].localRotation*=Quaternion.Euler(0,lean*.55f-turn*.15f,lean*.42f);
        for(int j=0;j<2;j++)rig[66+j].localRotation=Quaternion.Euler(7+moving*(9+10*pace)+6*fast+Sin(t*5+j)*5,0,-lean*2+7*Sin(t*3+j));
        // The sword follows the knuckles in combat. Resting grip keeps the point clear of the feet.
        Quaternion restGrip=Quaternion.LookRotation(owner.root.TransformDirection(new Vector3(.43f,-.34f,.9f)),owner.root.up);
        Quaternion strikeGrip=Quaternion.LookRotation(rig[47].forward,-rig[47].right);
        blade.rotation=Quaternion.Slerp(restGrip,strikeGrip,armed);
    }
    public void Idle(){
        float t=Time.time;Blend(0,Repeat(t/2.5f,1),1);Apply(t,0);
    }
    public void Pose(Actor a,World w,Vector3 dest,float dt,float t){
        dt=Clamp(dt,.0001f,.1f);var root=owner.root;
        var offset=dest-previous;offset.y=0;
        if(!tracking||offset.sqrMagnitude>1.5f){
            root.rotation=Quaternion.Euler(0,a.yaw,0);tracking=true;offset=Vector3.zero;
            moving=pace=fast=lean=0;
        }
        previous=root.position=dest;
        float D(float start,float end,float response)=>Lerp(start,end,1-Exp(-dt*response));
        bool danger=w.stage==Stage.Confronto||w.alerted;
        float turn=DeltaAngle(root.eulerAngles.y,a.yaw);
        lean=D(lean,Clamp(turn*.16f,-13,13)*moving,9);
        root.rotation=Quaternion.Slerp(root.rotation,Quaternion.Euler(0,a.yaw,0),1-Exp(-dt*(a.swing>0?39:20)));
        float speed=offset.magnitude/dt/root.localScale.y;
        var dir=Quaternion.Inverse(root.rotation)*offset.normalized;
        side=D(side,dir.x,12);
        float direction=Atan2(dir.x,dir.z)*Rad2Deg;
        if(direction>110)direction-=180;
        if(direction< -110)direction+=180;
        travelAngle=D(travelAngle,Clamp(direction,-72,72),14);
        moving=D(moving,InverseLerp(.08f,1.05f,speed),speed>.1f?15:19);
        pace=D(pace,InverseLerp(2.05f,4.35f,speed),9);
        fast=D(fast,InverseLerp(4.65f,6.6f,speed),9);
        // Calibrated ankle contact near phase 0 and 0.5 for all three clips.
        float stride=Lerp(1.36f,Lerp(3.32f,4.04f,fast),pace);
        float oldCycle=cycle;
        if(a.roll<=0 && a.hp>0)cycle=Repeat(cycle+(dir.z<-.48f?-1:1)*dt*speed/stride,1);
        a.footContact=0;
        if(speed>.35f && !a.Helpless && a.roll<=0 && a.hp>0 && moving>.25f && (cycle<.5f)!=(oldCycle<.5f))
           a.footContact=cycle<.5f?1:2;
        combat=D(combat,danger||a.swing>0||a.guard>0?1:0,6);
        guard=D(guard,a.guard,19);
        Blend(0,Repeat(t/2.5f,1),1);
        Blend(4,Repeat(t/1.667f,1),combat);
        Blend(1,cycle,moving);Blend(2,Repeat(cycle+.965f,1),pace*moving);Blend(3,Repeat(cycle+.979f,1),fast*moving);
        // Shorten the exaggerated forward reach at normal game speeds.
        for(int leg=58;leg<=63;leg+=5){
           float lift=DeltaAngle(0,pose[leg].eulerAngles.x);
           pose[leg]=Quaternion.Euler(-lift*pace*moving*.22f,0,0)*pose[leg];
        }
        Blend(4,Repeat(t/1.667f,1),combat*moving*.63f,true);
        Blend(6,.32f+.07f*Sin(t*3),guard*(1-moving));Blend(6,.32f+.07f*Sin(t*3),guard,true);
        if(a.strikes!=strikes){strikes=a.strikes;attackPeriod=a.Duration;}
        float cut=a.swing>0?Clamp01(1-a.swing/attackPeriod):1;
        float power=SmoothStep(0,1,Min(cut*6,(1-cut)*4));
        int clip=a.motion switch{2=>11,3=>12,5=>13,_=>5};
        float phase=a.motion==4?SmoothStep(0,1,cut)*.88f:cut*(clip==5?.81f:1);
        Blend(clip,phase,power*(1-moving*.79f));Blend(clip,phase,power,true);
        if(a.motion==4)pose[51]*=Quaternion.Euler(power*Lerp(-28,26,cut),0,18*power);
        if(a.motion==5)pose[25]*=Quaternion.Euler(-57*power,0,0);
        if(a.heal>0 && a.swing<=0)Blend(9,.32f+.35f*(1-Clamp01(a.heal)),Sin(PI*Clamp01(a.heal))*.83f,true);
        if(a.flash>hit)hitAge=0;
        hit=a.flash;hitAge+=dt;float recoil=Clamp01(hitAge/.34f);
        Blend(8,recoil,.53f*Sin(recoil*PI),true);
        if(a.roll>roll){rollAge=0;swirl=1;}
        roll=a.roll;rollAge+=dt;
        float evade=Clamp01(rollAge/.38f);
        float rollWeight=tracking&&swirl>0?SmoothStep(0,1,Min(evade*9,(1-evade)*6)):0;
        if(roll>0)swirl=1;
        if(evade>=1)swirl=0;
        Blend(7,evade*.83f,rollWeight);
        if(a.air>0){
           float lift=Clamp01(a.air*7);
           Blend(8,.36f,lift);
           pose[64]*=Quaternion.Euler(-36*lift,0,12*lift);
           pose[58]*=Quaternion.Euler(-43*lift,0,0);pose[63]*=Quaternion.Euler(-22*lift,0,0);
           pose[57]*=Quaternion.Euler(57*lift,0,0);pose[62]*=Quaternion.Euler(38*lift,0,0);
        }else if(a.stun>0||a.root>0||a.execution>0){
           Blend(8,.37f+.065f*Sin(t*8),.8f,true);
           pose[51]*=Quaternion.Euler(23,0,6*Sin(t*7));pose[1]*=Quaternion.Euler(19,0,0);
        }
        float fall=Clamp01(a.death/1.85f);
        if(a.hp<=0)Blend(10,fall,SmoothStep(0,1,Clamp01(fall*6)));
        Apply(t,Max(power,guard,combat*(1-moving*.6f)));
        if(power>0 && a.motion>=2){
           Vector3 aim=a.motion switch{
              2=>new Vector3(.12f,.04f,1),
              3=>new Vector3(Lerp(1,-1,cut),Lerp(-.55f,.72f,cut),.62f),
              4=>Quaternion.Euler(Lerp(-96,48,cut),-12,0)*Vector3.forward,
              _=>new Vector3(.15f,1,.25f)};
           blade.rotation=Quaternion.Slerp(blade.rotation,Quaternion.LookRotation(root.TransformDirection(aim),root.up),power);
        }
        if(a.hp<=0){owner.light.intensity=0;owner.ring.localScale=Vector3.one*.001f;return;}
        owner.ring.localScale=Vector3.one*(a.form>0?1:.001f);
        owner.light.range=Kurohana.Flame(w,a);owner.light.intensity=a.form>0?1.6f:.73f;
        owner.light.color=Tint(a.flash>0?Red:a.form>0?Gold:Ice);
        owner.flame.localPosition=new Vector3(-.64f,1.33f+.05f*Sin(2*t),.13f);
    }
}
}


// Keep scarf joint indices 66 and 67 in sync with the garment exporter.
