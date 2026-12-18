using UnityEngine;
namespace Noroi {
public sealed class Soundscape {
 readonly AudioSource music,fx,foot;
 readonly AudioClip calm,boss,step,hit,bell,cry;
 AudioSource wind,shrine;AudioClip planks,whisper,steel,breath;float gust,contact,form,bind;bool indoors;
 float stride;int count,items;bool called;
 public float volume=.5f,effects=.7f;
 public Soundscape(GameObject go){
    music=go.AddComponent<AudioSource>();music.loop=true;
    fx=go.AddComponent<AudioSource>();foot=Shapes.Group("Passos",go.transform).gameObject.AddComponent<AudioSource>();foot.spatialBlend=1;foot.minDistance=4;
    wind=go.AddComponent<AudioSource>();wind.loop=true;wind.clip=Make(33,12,.13f,true);wind.Play();
    shrine=Shapes.Group("Sinos antigos",go.transform).gameObject.AddComponent<AudioSource>();shrine.spatialBlend=1;shrine.minDistance=5;shrine.maxDistance=26;
    shrine.transform.position=new Vector3(-8,1,10);shrine.gameObject.AddComponent<AudioReverbFilter>().reverbPreset=AudioReverbPreset.Cave;
    planks=Make(99,.34f,.21f);whisper=Make(51,1.7f,.41f);steel=Make(1227,.52f,.025f);breath=Make(48,.81f,.2f);
    calm=Make(55,8,.02f,true);boss=Make(82,4,.08f,true);step=Make(65,.19f,.55f);hit=Make(130,.28f,.35f);bell=Make(660,1.2f,.01f);cry=Make(207,2.4f,.11f);
 }
 AudioClip Make(float hz,float length,float noise,bool loop=false){
    int n=(int)(22050*length);var samples=new float[n];float wind=0;
    for(int i=0;i<n;i++){
       float t=i/22050f,u=t/length;
       wind=.89f*wind+Random.Range(-1f,1f)*noise;
       float phase=6.283185f*t*hz;
       samples[i]=(.28f*Mathf.Sin(phase)+.16f*Mathf.Sin(phase*1.506f)+wind)*(loop?.4f+.3f*Mathf.Sin(t*6.283185f*(length==8?.25f:2)):Mathf.Exp(-4*u))*Mathf.Clamp01(Mathf.Min(t,length-t)*30);
    }
    var clip=AudioClip.Create("Síntese "+hz,n,1,22050,false);clip.SetData(samples,0);return clip;
 }
 public void Play(World w,Actor a){
    var track=w?.stage==Stage.Confronto?boss:calm;
    if(music.clip!=track){music.clip=track;music.Play();}
    music.volume=Mathf.Lerp(music.volume,called?.04f:volume,Time.deltaTime*4);fx.volume=foot.volume=shrine.volume=effects;
    wind.volume=effects*(indoors?.13f:.32f);
    if(a==null)return;
    foot.transform.position=new Vector3(a.x,a.y,a.z);
    indoors=Mathf.Abs(a.x)>7 && a.z>7 && a.z<29;
    if((gust-=Time.deltaTime)<0){gust=Random.Range(6,15);shrine.pitch=Random.Range(.52f,.91f);shrine.PlayOneShot(indoors?planks:bell);}
    if(a.flash>contact)fx.PlayOneShot(a.guard>0?steel:breath);
    if(a.form>form)fx.PlayOneShot(bell);
    if(a.root>bind)fx.PlayOneShot(whisper);
    form=a.form;contact=a.flash;bind=a.root;
    if(a.moving && (stride-=Time.deltaTime)<=0){stride=a.running?.29f:.45f;foot.pitch=Random.Range(.84f,1.12f);foot.PlayOneShot(indoors?planks:step);}
    if(a.call>0&&!called){fx.PlayOneShot(cry);fx.PlayOneShot(whisper);}
    if(called&&a.call<=0&&a.execution<=0)fx.PlayOneShot(bell,.48f);called=a.call>0;
    if(a.strikes!=count){count=a.strikes;fx.PlayOneShot(hit);}
    if(items!=w.items){items=w.items;fx.PlayOneShot(bell);}
 }
}
}

