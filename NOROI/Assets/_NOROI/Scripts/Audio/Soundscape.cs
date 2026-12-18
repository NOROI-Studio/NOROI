using UnityEngine;
namespace Noroi {
public sealed class Soundscape {
 readonly AudioSource music,fx,foot;
 readonly AudioClip calm,boss,step,hit,bell,cry;
 float stride;int count,items;bool called;
 public float volume=.5f,effects=.7f;
 public Soundscape(GameObject go){
    music=go.AddComponent<AudioSource>();music.loop=true;
    fx=go.AddComponent<AudioSource>();foot=Shapes.Group("Passos",go.transform).gameObject.AddComponent<AudioSource>();foot.spatialBlend=1;foot.minDistance=4;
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
    music.volume=volume;fx.volume=foot.volume=effects;
    if(a==null)return;
    foot.transform.position=new Vector3(a.x,a.y,a.z);
    if(a.moving && (stride-=Time.deltaTime)<=0){stride=a.running?.29f:.45f;foot.PlayOneShot(step);}
    if(a.call>0&&!called)fx.PlayOneShot(cry);called=a.call>0;
    if(a.strikes!=count){count=a.strikes;fx.PlayOneShot(hit);}
    if(items!=w.items){items=w.items;fx.PlayOneShot(bell);}
 }
}
}
