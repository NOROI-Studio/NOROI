using UnityEngine;
using static UnityEngine.Mathf;
using static Noroi.Shapes;
namespace Noroi {
public sealed partial class Figure {
    struct Dye {
        internal Material robe,pants,trim,thread,inner,shroud,sash,metal,hide,skin,hair,ink,mark,paper;
    }
    Dye Palette(){
        var d=new Dye();
        d.robe=Mat(ghost?(echo?"847365":"77142C"):role==0?"276971":role==1?"893C38":"5B4D81",false,"cloth");
        d.pants=Mat(ghost?"271622":"252633",false,"cloth");
        d.shroud=Mat(ghost?(echo?"A99B8B":"241322"):role==0?"14283C":role==1?"442430":"362841",false,"cloth");
        d.thread=Mat(ghost?"D32D35":"AB3833",false,"cloth");
        d.trim=Mat(ghost?"BD9764":"F1BF69",false,"cloth");
        d.sash=Mat(ghost?"5F171E":"AD2632",false,"cloth");
        d.inner=Mat(ghost?"BEAA8A":"E5D3AF",false,"cloth");
        d.skin=Mat(ghost?(echo?"A69686":"D7CDC1"):profile.skin==0?"E4AE8C":"A8694F",false,"skin");
        d.hair=Mat(ghost||profile.dye==0?"191723":"B8BFCD",false,"hair");
        d.hide=Mat("352225",false,"leather");
        d.metal=Mat("DAA360",false,"metal");
        d.ink=Mat("20151A",false,"hair");
        d.mark=Mat(ghost?"FD443E":role==0?"86E5F2":role==1?"FF825E":"CAA1FF",true);
        d.paper=Mat("EBD8B4",false,"paper");
        if(kin||ghost&&!echo){
           d.robe=Mat("FFFFFF",false,kin&&role==0?"Reed":"Plum");
           if(ghost)d.shroud=Mat("FFFFFF",false,"AshSilk");
        }
        return d;
    }
    SkinnedMeshRenderer Outfit(bool low){
        var m=new CostumeMesh(bones,low,!echo&&(ghost||kin));var d=Palette();
        if(ghost&&!echo){ShroudQueen(m,d);return m.Apply(root,hip);}
        if(echo)Puppet(m,d);
        else{
            Bodice(m,d);
            Mantle(m,d);
            Face(m,d);
            if(ghost)Haori(m,d);
        }
        for(int i=0;i<2;i++){
            Leg(m,d,i);
            Sleeve(m,d,i);
            Wrist(m,d,i);
            if(!echo)Sash(m,d,i);
        }
        if(!echo&&!kin)Weapon(m,d);
        if(!ghost&&!kin)Traveler(m,d);
        if(kin||ghost&&!echo)Embroider(m,d);
        return m.Apply(root,hip);
    }
    // Shape the haori to the chest and anchor the lower panels at the obi.
    void Embroider(CostumeMesh m,Dye d){
        // Twin plum blossoms, preserved through the transformation.
        for(int n=0;n<2;n++){
           var basePoint=P(.099f+.036f*n,1.756f-.039f*n,.09f-.018f*n);
           float size=n==0?.048f:.031f;
           for(int k=0;k<10;k++){
              float angle=k*PI*.4f+n*.57f+(k>=5?.64f:0);
              m.Use(k>=5?d.thread:ghost?d.shroud:d.inner);
              m.Panel(head,head,5,6,(u,v)=>{
                 float b=(u-.5f)*1.19f;
                 float r=v*size*(k>=5?.69f:1)*(1-b*b*.86f-.16f*Exp(-b*b*65));
                 return basePoint+P(r*Cos(angle+b),r*Sin(angle+b),.012f*Sin(v*PI)+b*b*.026f+(k>=5?.009f:0));
              });
           }
           m.Use(d.metal);
           for(int k=0;k<7;k++)m.Jewel(head,basePoint+P(.009f*Sin(k*PI*2/7),.009f*Cos(k*PI*2/7),.018f),.003f,.004f,.004f);
        }
        if(kin){
           m.Use(d.robe);
           m.Loft(hip,Vector3.zero,new[]{(.11f,.328f,.254f,0f),(.33f,.298f,.221f,0f),(.72f,.217f,.174f,0f),(.98f,.186f,.15f,0f)},40,11,.032f);
           m.Use(d.trim);
           m.Loft(hip,Vector3.zero,new[]{(.123f,.336f,.265f,0f),(.15f,.331f,.262f,0f)},36,11,.024f);
        }
        // Lacquer comb, gold hairpins and cascading wisteria.
        for(int s=-1;s<=1;s+=2){
           m.Use(d.trim);
           for(int k=0;k<3;k++){
              float y=1.741f+k*.027f,x=.156f+.018f*k;
              m.Tube(head,.0038f,P(s*.071f,1.725f,.006f),P(s*x,y+.036f,.008f));
              m.Jewel(head,P(s*x,y+.036f,.008f),.008f,.008f,.008f);
           }
           if(!m.low)for(int k=0;k<3;k++){
              float x=s*(.113f+k*.014f);
              m.Use(d.trim);m.Tube(head,.0015f,P(x,1.74f,.048f),P(x,1.536f+.037f*k,.041f));
              for(int j=0;j<6-k;j++){
                 m.Use(j%3==0?d.trim:d.thread);
                 m.Jewel(head,P(x,1.69f-.029f*j,.045f),.005f,.011f,.005f,6);
              }
           }
           if(ghost){
              m.Use(d.trim);
              for(int k=0;k<3;k++){
                 var pts=new Vector3[15];
                 for(int j=0;j<15;j++){
                    float u=j/14f;
                    pts[j]=P(s*u*.204f,1.309f+.031f*k+.115f*u*u,.175f-.093f*u*u);
                 }
                 m.Tube(chest,.0028f,pts);
              }
           }
        }
        if(ghost){
           for(int j=0;j<9;j++){
              float a=j*PI*2/9;
              m.Use(j%2==0?d.trim:d.thread);
              m.Jewel(chest,P(.029f*Sin(a),1.325f+.03f*Cos(a),.182f),.011f,.014f,.01f);
           }
           m.Use(d.mark);m.Jewel(chest,P(0,1.325f,.187f),.013f,.014f,.008f);
        }
    }
    void Bodice(CostumeMesh m,Dye d){
        BoneWeight Body(float y)=>y<1.13f?m.Pin(hip,spine,InverseLerp(.987f,1.13f,y)):m.Pin(spine,chest,InverseLerp(1.13f,1.28f,y));
        m.Use(d.robe);
        m.Loft(chest,Vector3.zero,new[]{
            (.879f,.168f,.121f,0f),(.91f,.173f,.127f,0f),(.938f,.18f,.131f,0f),
            (1.003f,.169f,.12f,0f),(1.064f,.158f,.115f,0f),(1.118f,.154f,.113f,0f),
            (1.137f,.169f,.134f,0f),(1.154f,.16f,.123f,0f),(1.179f,.167f,.134f,0f),
            (1.26f,.185f,.138f,.002f),(1.325f,.206f,.145f,.004f),
            (1.392f,.225f,.137f,.002f),(1.437f,.229f,.119f,0f),
            (1.479f,.15f,.095f,.003f),(1.50f,.077f,.076f,.004f)
        },40,9,.039f,Body);
        m.Use(d.skin);
        m.Loft(neck,Vector3.zero,new[]{(1.442f,.091f,.069f,0f),(1.52f,.063f,.059f,.004f),(1.625f,.063f,.062f,.018f)},16,0,0,y=>m.Pin(chest,head,InverseLerp(1.47f,1.615f,y)));
        // Offset lapels. The embroidered edges run continuously down the chest.
        for(int s=-1;s<=1;s+=2){
            Vector3[] lapel={P(.078f*s,1.517f,.012f),P(.092f*s,1.486f,.082f),P(.073f*s,1.422f,.14f),
                            P(.034f*s,1.366f,.161f),P(-.007f*s,1.308f,.16f-.008f*s),P(-.093f*s,1.21f,.121f),P(-.135f*s,1.13f,.082f)};
            m.Use(d.inner);m.Tape(chest,lapel,.037f,.011f,.77f,8,t=>Body(1.51f-.39f*t));
            m.Use(d.shroud);
            for(int j=0;j<lapel.Length;j++)lapel[j]+=P(.025f*s,0,.007f);
            m.Tape(chest,lapel,.031f,.014f,.8f,8,t=>Body(1.51f-.39f*t));
            if(m.low)continue;
            m.Use(d.trim);
            for(int j=0;j<lapel.Length;j++)lapel[j]+=P(.014f*s,0,.015f);
            m.Tape(chest,lapel,.003f,.003f,.8f,5,t=>Body(1.51f-.39f*t));
        }
        m.Use(d.hide);
        m.Loft(hip,Vector3.zero,new[]{(.971f,.174f,.14f,0f),(.98f,.188f,.143f,0f),(1.08f,.181f,.14f,0f),(1.098f,.184f,.14f,0f)},30,5,.017f);
        m.Use(d.sash);
        m.Loft(hip,Vector3.zero,new[]{(1.006f,.192f,.148f,0f),(1.02f,.194f,.152f,0f),(1.068f,.185f,.149f,0f)},32,7,.01f,null,
            (a,t,y)=>P(0,.01f*Sin(2*a+t),0));
        for(int k=0;k<(m.low?1:3);k++){
            m.Use(k==1?d.robe:d.trim);
            var arc=new Vector3[33];
            for(int j=0;j<arc.Length;j++){
                float u=j*(2*PI/32);arc[j]=P(.196f*Sin(u),1.02f+.012f*k+.009f*Sin(3*u)+.004f*Sin(15*u+k*PI),.159f*Cos(u));
            }
            m.Tube(hip,.006f,arc);
        }
        m.Use(d.metal);
        m.Jewel(hip,P(0,1.026f,.156f),.033f,.036f,.018f);
        m.Use(d.mark);m.Jewel(hip,P(0,1.026f,.172f),.009f,.009f,.008f);
        m.Use(d.sash);m.Jewel(hip,P(0,1.029f,-.166f),.065f,.056f,.043f);
    }
    void Traveler(CostumeMesh m,Dye d){
        // Lacquered shoulder plates, cords, folded scarf and asymmetric folds.
        for(int s=-1;s<=1;s+=2){
            for(int k=0;k<2;k++){
                Vector3 Scale(float u,float v){
                    float a=(u-.5f)*2.45f;
                    return P(s*(.222f+(.094f+.013f*v)*Cos(a)),1.448f-.043f*k-.053f*v-.035f*Abs(a),.114f*Sin(a));
                }
                var bone=upper[(s+1)/2];
                m.Use(k==1?d.robe:d.shroud);m.Panel(bone,bone,14,3,Scale);
                m.Use(d.trim);m.Panel(bone,bone,14,1,(u,v)=>Scale(u,.84f+.16f*v)+P(s*.002f,0));
                for(int j=-1;j<=1;j+=2)m.Jewel(bone,Scale(.5f+j*.26f,.46f)+P(.004f*s,0),.007f,.008f,.007f);
            }
        }
        m.Use(d.sash);
        m.Loft(neck,Vector3.zero,new[]{(1.454f,.143f,.145f,0f),(1.479f,.156f,.153f,0f),(1.497f,.136f,.139f,0f),(1.513f,.109f,.102f,0f),(1.522f,.077f,.08f,0f)},36,6,.025f,null,(a,t,y)=>P(0,.014f*Sin(2*a+4*t)));
    }
    void Mantle(CostumeMesh m,Dye d){
        // A split shoulder cape cut short at the front, with two collars and a woven family crest.
        Vector3 Fold(float angle,float t,float y){
            float back=(1-Cos(angle))*.5f;
            return P(0,-.18f*back*(1-t)+.018f*Sin(5*angle)*(1-t),-.04f*back*(1-t));
        }
        if(ghost){
        m.Use(ghost?d.robe:d.shroud);
        m.Loft(chest,Vector3.zero,new[]{
            (1.36f,.308f,.182f,0f),(1.393f,.304f,.164f,0f),(1.445f,.277f,.146f,0f),
            (1.477f,.242f,.138f,0f),(1.505f,.175f,.125f,0f),(1.527f,.115f,.09f,0f)
        },48,11,.041f,null,Fold);
        for(int i=0;i<2;i++){
            m.Use(i==0?d.trim:d.robe);
            float off=.021f*i;
            var line=new Vector3[49];
            for(int j=0;j<line.Length;j++){
                float u=2*PI*j/48;
                float f=1.019f+.041f*(Sin(u*11)+.42f*Sin(3*u));
                line[j]=P(Sin(u)*.308f*f,1.36f+off,Cos(u)*.182f*f)+Fold(u,0,0);
            }
            m.Tube(chest,i==0?.007f:.004f,line);
        }
        m.Use(d.robe);
        m.Loft(chest,Vector3.zero,new[]{
            (1.432f,.194f,.139f,0f),(1.452f,.181f,.155f,0f),(1.479f,.173f,.144f,-.011f),
            (1.486f,.179f,.15f,-.015f),(1.535f,.144f,.125f,-.014f),(1.545f,.122f,.104f,-.015f),
            (1.549f,.076f,.071f,0f)},36,7,.035f,null,(a,t,y)=>P(0,.016f*Sin(a+t*3),0));
        return;
        }
        // Drape lies clear of waist accessories. The gold-thread border follows the same parametric hem.
        Vector3 Cape(float u,float v){
            float x=u*2-1;
            return P(x*(.196f+.035f*v)+.024f*Sin(v*7)*v,
                1.443f-v*(.415f-.138f*Abs(x)+.022f*Sin(x*10)), 
                -.131f-.14f*v+.037f*x*x+.011f*Sin(16*x-v*3)+.005f*Sin(33*x));
        }
        m.Use(d.shroud);m.Panel(chest,cloak,32,12,Cape);
        m.Use(d.robe);m.Panel(chest,cloak,32,3,(x,t)=>Cape(x,.73f+t*.17f)+P(0,0,-.002f),.73f,.90f);
        m.Use(d.trim);
        for(int i=0;i<2;i++){
            float edge=.92f+i*.045f;
            m.Panel(chest,cloak,32,1,(x,t)=>Cape(x,edge+t*.018f)+P(0,0,-.004f),edge,edge+.018f);
        }
        // Personal seal: concentric circles and a three-petal bellflower.
        Vector3 Seal(float x,float y)=>P(x,1.278f+y,-.218f+y*.34f);
        for(int l=0;l<(m.low?1:2);l++){
            var loop=new Vector3[33];
            for(int j=0;j<33;j++){
                float a=2*PI*j/32, r=.061f+.01f*l;loop[j]=Seal(r*Sin(a),r*Cos(a));
            }
            m.Tube(chest,.003f,loop);
        }
        for(int j=0;j<5;j++){
            float a=j*PI*2/5;
            m.Tape(chest,new[]{Seal(0,0),Seal(.028f*Sin(a),.028f*Cos(a)),Seal(.054f*Sin(a),.054f*Cos(a))},.014f,.004f,.04f,6,null,P(Cos(a),-Sin(a),0));
        }
        m.Use(d.mark);m.Jewel(chest,Seal(0,0),.008f,.008f,.006f);
    }
    void Sash(CostumeMesh m,Dye d,int i){
        int s=i*2-1;var end=ribbon[i];
        Vector3 Panel(float u,float t){
            float x=(u-.5f);float length=ghost?.79f:(i==0?.56f:.44f);
            return P(s*(.033f+.148f*t+.023f*Sin(5*t))+x*(.053f+.017f*t),
                     1.047f-t*(length+.069f*x*s+.025f*Sin(7*u)),
                     -.204f-.086f*t+.018f*Sin(t*8+u*3));
        }
        m.Use(ghost?d.thread:d.sash);m.Panel(hip,end,8,12,Panel);
        m.Use(d.trim);
        m.Panel(hip,end,8,2,(u,t)=>Panel(u,.86f+.029f*t)+P(0,0,-.002f),.86f,.889f);
        if(!m.low){
            m.Panel(hip,end,8,2,(u,t)=>Panel(u,.795f+.011f*t)+P(0,0,-.002f),.795f,.806f);
            m.Use(d.thread);
            m.Tape(hip,new[]{P(.013f*s,1.03f,-.174f),P(.102f*s,1.089f,-.199f),P(.134f*s,1.029f,-.204f),P(.047f*s,1.02f,-.185f)},.024f,.012f);
        }
        if(ghost)return;
        if((role==0&&s<0)||role==2){
            for(int k=0;k<(role==2?2:3);k++){
                Vector3 Tag(float u,float t)=>P((.137f+k*.026f+t*(.045f-.049f*k)+(u-.5f)*.049f)*s,
                    1.043f-t*(.197f+.037f*k),-.136f-.064f*t+.015f*k);
                m.Use(d.paper);m.Panel(hip,end,2,5,Tag);
                if(m.low)continue;
                m.Use(d.thread);
                m.Panel(hip,end,2,2,(x,t)=>Tag(.2f+x*.6f,.08f+t*.14f)+P(0,0,-.003f));
                m.Use(d.ink);
                m.Panel(hip,end,1,4,(x,t)=>Tag(.42f+x*.11f,.31f+t*.46f)+P(0,0,-.003f));
                for(int j=0;j<3;j++)m.Panel(hip,end,1,1,(x,t)=>Tag(.25f+x*.5f,.38f+.117f*j+t*.025f)+P(0,0,-.003f));
            }
        }else{
            m.Use(d.hide);
            m.Loft(hip,P(s*.19f,.93f,-.045f),new[]{(-.079f,.031f,.043f,0f),(-.062f,.051f,.07f,0f),(.038f,.056f,.076f,0f),(.062f,.036f,.065f,0f),(.075f,.011f,.031f,0f)},14,6,.055f);
            m.Use(d.metal);m.Jewel(hip,P(s*.2f,.929f,-.12f),.011f,.011f,.007f);
        }
    }
}
}
