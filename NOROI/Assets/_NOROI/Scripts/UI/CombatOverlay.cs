using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using G=Noroi.InkMark.Glyph;
namespace Noroi {
public sealed partial class NoroiGame {
 bool touchMode=Application.isMobilePlatform;
 RectTransform stick;
 readonly Vector2 origin=new(165,548);
 // Coordinates match the 1280 x 720 HUD. Keep the center clear for camera drags.
 readonly Vector2[] taps={new(1145,514),new(997,515),new(1144,382),new(1015,395),new(885,523),new(895,395),new(90,245),new(185,245),new(1068,632),new(1144,632),new(1220,632)};
 readonly string[] captions={"Atacar","Esquiva","Forte","Defesa","Usar","Mira","Pausa","Bolsa"};
 readonly int[] assignments=new int[16];
 readonly Text[] damage=new Text[3];
 readonly int[] hitSerial=new int[3];
 readonly float[] hitTime=new float[3];
 readonly Vector3[] hitPoint=new Vector3[3];
 void Extras(){
    for(int i=0;i<3;i++){
       damage[i]=Label(ordinary,"",0,0,146,58,30,Ivory,Center,true);
       hitTime[i]=-3;hitSerial[i]=0;
    }
    if(!touchMode)return;
    System.Array.Fill(assignments,-1);
    Mark(ordinary,G.Dot,origin.x-92,origin.y-92,184,184,Dark,.53f);
    Mark(ordinary,G.Enso,origin.x-94,origin.y-94,188,188,Amber,.6f);
    stick=Mark(ordinary,G.Seal,origin.x-36,origin.y-36,72,72,SpiritBlue).rectTransform;
    for(int i=0;i<captions.Length;i++){
       var p=taps[i];float r=i==0?65:43;
       Mark(ordinary,G.Dot,p.x-r,p.y-r,r*2,r*2,Dark,.84f);
       Mark(ordinary,G.Enso,p.x-r,p.y-r,r*2,r*2,i==0?Vermilion:Amber);
       Label(ordinary,captions[i],p.x-r,p.y-18,2*r,36,i==0?24:17,Ivory,Center);
    }
 }
 void Feedback(World w){
    for(int i=0;i<3;i++){
       var label=damage[i];
       var enemy=i<w.enemies.Length?w.enemies[i]:null;
       if(enemy==null){hitSerial[i]=0;hitTime[i]=-3;}
       else if(enemy.hitId!=hitSerial[i]){
          hitSerial[i]=enemy.hitId;
          if(enemy.flash>0){
             hitTime[i]=Time.time;
             hitPoint[i]=new Vector3(enemy.x,2.1f,enemy.z);
             label.text=(enemy.critical?"! ":"")+Mathf.CeilToInt(enemy.amount);
             label.color=Shapes.Tint(enemy.critical?"FFD267":Ivory);
          }
       }
       float u=(Time.time-hitTime[i])/.65f;
       if(u>=1){if(label.enabled)label.enabled=false;continue;}
       Vector3 p=eye.WorldToScreenPoint(hitPoint[i]+Vector3.up*u*.88f);
       label.enabled=p.z>0;
       RectTransformUtility.ScreenPointToLocalPointInRectangle(panel,p,null,out var local);
       label.rectTransform.anchoredPosition=local+new Vector2(567,-331);
       label.rectTransform.localScale=Vector3.one*(1+.42f*Mathf.Exp(-u*10));
       label.canvasRenderer.SetAlpha(Mathf.Clamp01((1-u)*3));
    }
 }
 void TouchInput(){
    var screen=Touchscreen.current;
    input.x=input.z=0;input.block=input.slow=input.sprint=false;
    Vector2 pad=Vector2.zero;
    if(screen!=null)for(int i=0;i<screen.touches.Count&&i<assignments.Length;i++){
       var f=screen.touches[i];bool down=f.press.wasPressedThisFrame;
       if(!down&&!f.press.isPressed){assignments[i]=-1;continue;}
       RectTransformUtility.ScreenPointToLocalPointInRectangle(panel,f.position.ReadValue(),null,out var pos);
       pos=new Vector2(pos.x+640,360-pos.y);
       if(down){
          assignments[i]=pos.x<335&&pos.y>330?12:11;
          for(int j=0;j<taps.Length;j++)if((taps[j]-pos).magnitude<(j==0?70:j>=8?39:47)){assignments[i]=j;break;}
       }
       switch(assignments[i]){
       case 0:input.attack=true;break;
       case 1:input.roll|=down;break;
       case 2:input.heavy|=down;break;
       case 3:input.block=true;break;
       case 4:input.use|=down;break;
       case 5:if(down)locked=!locked;break;
       case 6:if(down){Show("pausa");return;}break;
       case 7:if(down){Show("bolsa");return;}break;
       case 8:input.skill|=down;break;
       case 9:input.shift|=down;break;
       case 10:input.potion|=down;break;
       case 11:
          var d=f.delta.ReadValue()*(720f/Mathf.Max(1,Screen.height)*sensitivity*1.85f);
          if(!locked&&!Cinematic){yaw=(yaw+d.x)%360;pitch=Mathf.Clamp(pitch-d.y,-25,65);}break;
       case 12:pad=Vector2.ClampMagnitude((pos-origin)/88,1);break;
       }
    }
    stick.anchoredPosition=new Vector2(origin.x-36+pad.x*60,36-origin.y-pad.y*60);
    if(pad.magnitude>.13f){
       input.x=pad.x;input.z=-pad.y;input.sprint=pad.magnitude>.94f;
    }
    FollowTarget();input.locked=locked;input.yaw=yaw;
 }
}
}