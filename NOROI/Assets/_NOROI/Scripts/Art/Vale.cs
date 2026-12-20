using UnityEngine;
using static UnityEngine.Mathf;
using static Noroi.Shapes;
namespace Noroi {
static class Vale {
 public static void Rim(Transform parent){
    var rock=new FieldMesh();var pine=new FieldMesh();var wood=new FieldMesh();
    for(int side=0;side<4;side++){
       Vector3 At(float u,float offset,float y){
          float x=27.4f+offset,z=39.4f+offset;
          return new Vector3(side<2?(side==0?x:-x):x*u,y,30+(side>=2?(side==2?z:-z):z*u));
       }
       for(int k=0;k<=96;k++){
          float u=k/48f-1;
          float noise=PerlinNoise(side*17+u*8+50,.74f);
          for(int j=0;j<6;j++){
             float off=j switch{0=>-.37f,1=>.58f,2=>1.8f,3=>4,4=>10,_=>22};
             float h=j switch{0=>-.28f,1=>.19f,2=>.68f,3=>3,4=>6,_=>10};
             var p=At(u,off+(j>1?noise*1.6f:0),h*(.57f+noise*1.22f)+.19f*Sin(k*5+j));
             int n=rock.Add(p,k*.33f,j*.65f);
             if(k*j>0){if(side==0||side==3)rock.Quad(n-7,n-1,n,n-6);else rock.Quad(n-7,n-6,n,n-1);}
          }
          if(k%2==1){
             var foot=At(u,1.6f+noise*4,.02f);float h=5+noise*8;
             wood.Stem(foot,foot+Vector3.up*h,.21f,.055f);
             for(int j=0;j<4;j++){
                float y=h*(.21f+j*.17f);
                pine.Stem(foot+Vector3.up*y,foot+Vector3.up*(y+h*.39f),h*(.21f-j*.029f),.015f,9);
             }
          }
       }
    }
    rock.Bake(parent,"Encostas de basalto",Mat("474657",false,"stone"));
    pine.Bake(parent,"Cedros da serra",Mat("1F3939",false,"moss"));
    wood.Bake(parent,"Bosque antigo",Mat("3F3236",false,"wood"));
    var stones=new FieldMesh();
    foreach(int s in new[]{-1,1})for(int j=0;j<10;j++){
       float x=s*(j<7?24.7f:14.2f),z=j<7?1+7*j:50+7*(j-7);
       var p=new Vector3(x,-.1f,z);
       for(int l=0;l<3;l++){
          var a=p+new Vector3(s*l*.56f,0,Sin(l*3+j)*1.5f);
          float h=.53f+.41f*Cos(j+l)*Cos(j+l);
          stones.Stem(a,a+Vector3.up*h,.25f,.16f,8);
          stones.Stem(a+Vector3.up*h,a+Vector3.up*(h+.16f),.27f,.071f,8);
       }
       if(j%3==1)Architecture.Lantern(parent,x-s*.7f,0,z);
    }
    stones.Bake(parent,"Jardins de oferendas",Mat("687069",false,"stone"));
 }
 public static Transform Blood(Transform parent){
    var wet=new FieldMesh();
    for(int j=0;j<24;j++){
       float x=(j%2==0?-1:1)*(j<10?2.1f:j<18?19.7f:6.4f);
       float z=j<10?2+j*4:j<18?4+(j-10)*6:39+(j-18)*4;
       for(int k=0;k<17;k++){
          float r=k==0?.39f:.02f+.08f*Abs(Sin(k*17));
          float cx=x+.43f*Sin(k*14+j),cz=z+k*.095f;
          if(!Physics.Raycast(new Vector3(cx,2,cz),Vector3.down,out var hit,3)||hit.point.y>.4f)continue;
          var p=hit.point+Vector3.up*(.013f+.0004f*k);
          int center=wet.Add(p,0,0);
          for(int l=0;l<=16;l++){
             float a=PI*(l%16)/8;
             var v=new Vector3(Cos(a),0,Sin(a)*1.44f)*r*(.85f+.24f*Cos(a*7+j));
             int n=wet.Add(p+Quaternion.FromToRotation(Vector3.up,hit.normal)*v,v.x,v.z);
             if(l>0)wet.Tri(center,n,n-1);
          }
       }
    }
    return wet.Bake(parent,"Rastros de sangue",Mat("681019",false,"wet"),false);
 }
}
sealed class Widow {
 readonly Eruption eruption;bool roaring;
 readonly Transform halo,root;readonly Light maskLight;
 readonly LineRenderer[] crown=new LineRenderer[7];
 readonly LineRenderer[] tails=new LineRenderer[7];
 readonly Material frost=Spirits.Fire("53CDED");
 readonly Material scarlet=Spirits.Fire("FF344B"),amber=Spirits.Fire("FFCC76"),violet=Spirits.Fire("CB74FF");
 readonly ParticleSystem burst;
 float prev,duration,shock;int burstCount;readonly SpellBloom bloom;
 public Widow(Figure f){
    root=f.root;
    maskLight=Lamp(f.head,"FFAC87",-.18f,.19f,.397f,1.52f,.59f);maskLight.shadows=LightShadows.None;
    bloom=new SpellBloom(root.parent,true);eruption=new Eruption(root.parent);
    halo=Spirits.Orbit(root,.47f,"F3544E");
    halo.localPosition=new Vector3(0,1.65f,-.23f);
    burst=Spirits.Sparks(root,"FF6248",.39f,0,.1f,3.2f,false);
    for(int k=0;k<7;k++){
       float a=(k-3)*.43f;
       var hook=crown[k]=Spirits.Line(f.head,k%2==0?amber:scarlet,.016f,12);
       hook.widthCurve=AnimationCurve.Linear(0,1,1,.04f);
       for(int j=0;j<12;j++){
          float u=j/11f;
          hook.SetPosition(j,new Vector3(Sin(a)*(.105f+.17f*u),.12f+Cos(a)*(.105f+.18f*u),.02f-.13f*Sin(u*PI)));
       }
       tails[k]=Spirits.Line(root,scarlet,.018f,24);
       tails[k].widthCurve=AnimationCurve.Linear(0,1,1,.08f);
    }
 }
 public void HideSpell(){bloom.Hide();eruption.Clear();shock=prev=0;roaring=false;}
 public void Draw(Spirit e,bool peace,float timer,Transform mark,int bursts){
    float t=Time.time,wind=e?.wind??0;
    maskLight.enabled=!peace;
    maskLight.intensity=.215f+.034f*Sin(t*3)+wind*.09f;
    maskLight.color=e!=null&&e.fury>0?Tint("FF3823"):Tint("FFD2AB");
    var color=peace?amber:e?.mode switch{1 or 7 or 11=>violet,3 or 6 or 8=>amber,5=>frost,_=>scarlet};
    bool ornate=e==null||e.wind>0||e.fury>0;
    if(halo.gameObject.activeSelf!=ornate){
       halo.gameObject.SetActive(ornate);
       foreach(var wire in crown)wire.enabled=ornate;
    }
    halo.localRotation=Quaternion.Euler(90+5*Sin(t*2),0,t*(wind>0?96:17));
    halo.localScale=Vector3.one*(1+.24f*wind+.06f*Sin(3*t));
    if(e!=null && wind>0)mark.Rotate(0,Time.deltaTime*160*(1-wind),0);
    bool hit=bursts!=burstCount && e!=null && e.hp>0;
    bool cry=e!=null&&e.roar>0;
    eruption.Draw(e,hit,cry&&!roaring,1-wind/Max(.01f,duration));
    roaring=cry;
    if(hit){
       shock=.46f;
       burst.transform.position=new Vector3(e.tx,.32f,e.tz);
       burst.Emit(VisualQuality.Flashes?48:9);
    }
    burstCount=bursts;
    if(wind>prev)duration=wind;
    shock=Max(0,shock-Time.deltaTime);
    if(e!=null && (wind>0||shock>0)){
       bool puncture=shock>0&&e.mode==10;
       bloom.Draw(new Vector3(puncture?e.strikeX:e.tx,.12f,puncture?e.strikeZ:e.tz),e.mode,shock>0?1-shock/.46f:1-wind/Max(.01f,duration),e.radius,shock>0);
    }else bloom.Hide();
    if(wind>0 && prev<=0)foreach(var line in mark.GetComponentsInChildren<LineRenderer>())line.sharedMaterial=color;
    prev=wind;
    for(int k=0;k<7;k++){
       var l=tails[k];l.sharedMaterial=color;
       float a=k*PI*2/7+t*(peace?.22f:.54f);
       for(int j=0;j<24;j++){
          float u=j/23f;
          float radius=.16f+u*(.54f+.23f*Sin(a+t)+wind*.54f);
          var v=Grove.Rad(a+u*2)*radius+Vector3.up*(1.47f-u+u*.26f*Sin(7*u+a+t*3));
          if(peace){v+=Vector3.up*u*(1+Max(0,6-timer)*.48f);v.z=-Abs(v.z)-.16f;}
          else if(wind>0)v=Vector3.Lerp(v,root.InverseTransformPoint(mark.position)+Grove.Rad(a)*e.radius*.62f,u*u);
          l.SetPosition(j,v);
       }
    }
 }
}
}