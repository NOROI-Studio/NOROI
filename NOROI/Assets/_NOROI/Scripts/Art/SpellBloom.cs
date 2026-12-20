using UnityEngine;
using static UnityEngine.Mathf;
namespace Noroi {
// Each ribbon shares the same local origin, even when the caster jumps.
sealed class SpellBloom {
 readonly Transform anchor;
 readonly LineRenderer[] strokes=new LineRenderer[8];
 readonly Material[] ink;
 readonly ParticleSystem dust;
 readonly bool curse;bool bursting;
 readonly Transform glyph;
 readonly Material gold=Spirits.Fire("FFF2A3",0,.63f);
 public SpellBloom(Transform parent,bool curse){
    this.curse=curse;
    anchor=Shapes.Group(curse?"Bordado da viúva":"Selo das estações",parent);
    ink=curse?new[]{Spirits.Fire("FF4231"),Spirits.Fire("CD85FF"),Spirits.Fire("ED245D"),Spirits.Fire("FFBB56"),Spirits.Fire("E51236"),Spirits.Fire("5ED9FF"),Spirits.Fire("FCE7A0"),Spirits.Fire("BE73FF"),Spirits.Fire("FF7B24"),Spirits.Fire("FF4657"),Spirits.Fire("FC1949"),Spirits.Fire("BB93FF"),Spirits.Fire("D93042")}:
        new[]{Spirits.Fire("64FFD3"),Spirits.Fire("FF623D"),Spirits.Fire("AEAAFF")};
    for(int j=0;j<8;j++){
       var l=strokes[j]=Spirits.Line(anchor,ink[0],.052f,25);
       l.widthCurve=new AnimationCurve(new Keyframe(0,0),new Keyframe(.45f,1),new Keyframe(.85f,.42f),new Keyframe(1,0));
    }
    glyph=Spirits.Orbit(anchor,1,curse?"FF9D75":"FFEBAA");
    dust=Spirits.Sparks(anchor,curse?"FFAF68":"DEFFF8",.42f,0,.075f,3.8f,false);
    dust.transform.localPosition=Vector3.up*.65f;
    anchor.gameObject.SetActive(false);
 }
 public void Hide(){if(anchor.gameObject.activeSelf)anchor.gameObject.SetActive(false);}
 public void Draw(Vector3 origin,int mode,float u,float radius,bool detonate=false){
    bool start=!anchor.gameObject.activeSelf;
    anchor.position=origin;
    if(start)anchor.gameObject.SetActive(true);
    if((start&&!curse)||(detonate&&!bursting))dust.Emit(VisualQuality.Flashes?45:9);
    bursting=detonate;
    glyph.localPosition=Vector3.up*(.09f+.06f*Sin(PI*u));
    glyph.localRotation=Quaternion.Euler(0,(curse?-1:1)*u*128,0);
    glyph.localScale=Vector3.one*radius*(curse&&!detonate?Lerp(.95f,.08f,u):.5f*Sin(PI*u));
    float life=SmoothStep(0,1,Min(1,u*7))*Clamp01((1-u)*5);
    for(int k=0;k<8;k++){
       var l=strokes[k];l.sharedMaterial=k%4==0?gold:ink[mode];
       l.widthMultiplier=(VisualQuality.Flashes?(curse?.082f:.046f):.028f)*life;
       float a=k*PI*.25f;
       for(int j=0;j<=24;j++){
          float v=j/24f,p=Sin(PI*v);
          float angle=a,r,h;
          if(!curse){
             switch(mode){
               case 0: // Eight opening petals
                 angle+=u*1.5f+.38f*Sin(2*PI*v);
                 r=.23f+p*(.48f+u*radius*.58f);h=.14f+p*p*(1-u)*2.3f;break;
               case 1: // Crossed fire blades
                 angle+=u*4.2f+v*2.3f;r=.29f+radius*(.12f+.68f*u)*v;h=.16f+p*(k%2==0?1.31f:.41f)*(1-.61f*u)+.22f*Sin(v*6+k);break;
               default: // Twisted violet spires
                 angle+=v*2-u*4;r=.36f+u*radius*.43f+p*.57f;h=.1f+v*(1+2*u);break;
             }
          }else if(detonate){
             float split=.5f+.5f*Sin(k*37.64f+mode*13.7f);
             float edge=Sin(PI*v);
             r=radius*(.2f+.84f*v+.31f*u);
             angle+=v*(.22f+split*.64f)+u;
             h=.1f+edge*(1-u)*(.75f+split*1.64f);
             if(mode==10){
                r=radius*(.2f+.58f*split)*(1-.62f*v);angle+=.25f*v;
                h=.14f+v*(1-u)*(2.5f+split*1.74f);
             }else if(mode==11){
                r=radius*(.32f+.65f*v);angle+=v*2.6f+2*u;
                h=.18f+v*.96f+.34f*Sin(v*PI);
             }else if(mode==8||mode==7){
                r=radius*(.08f+(.38f+split*.92f)*v+.14f*u);
                h=.14f+v*(1-u)*(1.35f+split*3.7f);
                angle+=v*(mode==7?2.65f:.42f)+.07f*Sin(v*18+k);
             }else if(mode==5){
                float peak=Max(0,1-Abs(v-.68f)*3.15f);
                h=.08f+peak*(.8f+split*2.1f)*(1-u);
                angle+=.035f*Sin(v*41+k);
             }else if(mode==9||mode==2){
                r=radius*(.15f+.95f*(1-Pow(1-u,3)));
                h=.16f+edge*(.3f+split*.48f)*(1-u);
                angle+=v*.86f;
             }
          }else{
             switch(mode){
               case 0:angle+=u*.7f;r=radius*(1-v*.95f);h=.09f+p*.38f*(1-u);break;
               case 1:angle+=u*3+v*1.4f;r=radius*(1-.67f*u*v);h=.08f+v*1.93f;break;
               case 2:angle+=v*.79f-u;r=radius*(.4f+.6f*u);h=.09f+p*1.1f*u;break;
               case 4:angle+=u*4-v*2;r=radius*(1-v*.93f);h=.1f+v*u*1.75f;break;
               case 5:angle+=p*.28f;r=radius*v;h=.11f+.18f*p*Sin(u*13+v*9);break;
               case 6:angle+=u*2+v*.8f;r=radius*(1-u*.7f);h=.11f+p*(.24f+u);break;
               case 10:r=radius*v;angle+=.19f*Sin(v*PI);h=.11f+v*v*.61f*u;break;
               case 12:angle+=u*1.5f+v*.38f;r=radius*v;h=.11f+p*.2f;break;
               case 11:r=radius*(1-u*.55f);angle+=v*.78f+u*4;h=.12f+v*(1-u)*1.66f;break;
               case 8:angle+=u*4+v*1.6f;r=radius*(1-v*u);h=.12f+.3f*p;break;
               case 9:angle+=v*.79f-u*2;r=radius*(1-u*.85f);h=.1f+p*.55f;break;
               case 7:angle+=u*4+v*2;r=radius*(1-v*.42f);h=.09f+v*(.22f+u*u*2.65f);break;
               default:angle+=v*.65f;r=radius*(1-.84f*v);h=.08f+v*(3.8f-3.6f*u);break;
             }
          }
          l.SetPosition(j,Grove.Rad(angle)*r+Vector3.up*h);
       }
    }
 }
}
}