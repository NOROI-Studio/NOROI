using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using static Noroi.Shapes;
namespace Noroi {
public sealed partial class NoroiGame {
 RectTransform canvas,panel;Text objective,stats,warning,prompt,party;Font font;Figure preview;
 string[] classes=>chapter.classes;
 string[] attributes=>chapter.attributes;
 float row;
 void InitUI(){
    var go=new GameObject("Véu",typeof(RectTransform),typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));
    canvas=go.GetComponent<RectTransform>();go.GetComponent<Canvas>().renderMode=RenderMode.ScreenSpaceOverlay;
    var sc=go.GetComponent<CanvasScaler>();sc.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;sc.referenceResolution=new Vector2(1280,720);sc.screenMatchMode=CanvasScaler.ScreenMatchMode.Expand;
    new GameObject("Eventos",typeof(EventSystem),typeof(InputSystemUIInputModule));
    font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
    sensitivity=PlayerPrefs.GetFloat("sens",.11f);AudioListener.volume=PlayerPrefs.GetFloat("vol",.8f);
    audioBed.volume=PlayerPrefs.GetFloat("mus",.5f);audioBed.effects=PlayerPrefs.GetFloat("fx",.7f);
 }
 RectTransform Box(Transform parent,float x,float y,float w,float h,string color=null,float opacity=.9f){
    var r=new GameObject("Papel",typeof(RectTransform)).GetComponent<RectTransform>();r.SetParent(parent,false);
    r.anchorMin=r.anchorMax=r.pivot=Vector2.up;r.anchoredPosition=new Vector2(x,-y);r.sizeDelta=new Vector2(w,h);
    if(color!=null){var c=Tint(color);c.a=opacity;r.gameObject.AddComponent<Image>().color=c;}return r;
 }
 Text Label(Transform p,string s,float x,float y,float w,float h,int size=20,string color=Paper,TextAnchor align=TextAnchor.MiddleLeft){
    var t=Box(p,x,y,w,h).gameObject.AddComponent<Text>();t.font=font;t.fontSize=size;t.color=Tint(color);t.text=s;t.alignment=align;t.raycastTarget=false;t.supportRichText=false;t.verticalOverflow=VerticalWrapMode.Overflow;return t;
 }
 void Choice(string name,System.Action act){
    var r=Box(panel,42,row,365,39,"281F2C",.95f);row+=45;
    var b=r.gameObject.AddComponent<Button>();b.targetGraphic=r.GetComponent<Image>();var c=b.colors;c.highlightedColor=Tint("FFB994");c.colorMultiplier=1.6f;b.colors=c;
    Box(r,0,0,3,39,Red);Label(r,name,16,0,345,39,18);
    b.onClick.AddListener(()=>{if(!connecting)act();});
 }
 void Field(string value,System.Action<string> set){
    var r=Box(panel,42,row,365,39,"343547");row+=46;
    var f=r.gameObject.AddComponent<InputField>();f.textComponent=Label(r,"",12,0,340,39);f.targetGraphic=r.GetComponent<Image>();f.characterLimit=18;f.text=value;f.onValueChanged.AddListener(s=>set(s));
 }
 void Show(string next){
    page=next;bool play=next=="jogo";
    Cursor.visible=!play;Cursor.lockState=play?CursorLockMode.Locked:CursorLockMode.None;
    if(panel){panel.gameObject.SetActive(false);Destroy(panel.gameObject);}
    if(preview!=null){Destroy(preview.root.gameObject);preview=null;}
    panel=Box(canvas,0,0,play?1280:450,720,play?null:"0E101B");
    if(play){
       panel.anchorMin=panel.anchorMax=panel.pivot=new Vector2(.5f,.5f);
       stats=Label(Box(panel,20,20,385,116,"101521",.83f),"",14,4,360,108,17);
       party=Label(panel,"",35,140,390,110,16,Ice);
       objective=Label(Box(panel,785,20,466,104,"101521",.83f),"",9,0,445,104,18,Paper,TextAnchor.MiddleRight);
       warning=Label(panel,"",180,200,920,125,36,"FF7766",TextAnchor.MiddleCenter);
       prompt=Label(Box(panel,220,600,840,90,"101521",.82f),"",8,0,824,90,19,Paper,TextAnchor.MiddleCenter);return;
    }
    Label(panel,"N O R O I",42,24,380,75,54);
    Label(panel,"O   V A L E   D A S   L E M B R A N Ç A S",46,91,390,30,14,Ice);
    Box(panel,45,130,350,2,Red);row=155;
    switch(page){
       case "menu":
          Choice("Jogar   /   "+profile.name,()=>Begin(0));Choice("Criar sessão",()=>Begin(1));Choice("Entrar em sessão",()=>Show("ip"));
          Choice("Personagem",()=>Show("personagem"));Choice("Configurações",()=>Show("config"));Choice("Créditos",()=>Show("creditos"));Choice("Sair",Application.Quit);
          Label(panel,error,44,490,355,120,16,Gold);break;
       case "ip":
          Label(panel,"IPv4 do anfitrião    /    TCP 27470",44,row,360,40);row+=45;
          Field(address,s=>address=s);Choice("Conectar",()=>Begin(2));Back();break;
       case "creditos":
          Label(panel,"João e Diego\n\nAldeia de Kurohana   /   Capítulo I\nModelos e áudio procedurais provisórios",44,row,355,170);row+=190;Back();break;
       case "personagem":
          preview=new Figure(null,profile);preview.root.position=new Vector3(0,0,-3);preview.root.Rotate(0,165,0);
          Field(profile.name,s=>profile.name=s);
          if(profile.cleared==0)Choice("Classe   /   "+classes[profile.role],()=>Change(ref profile.role,3));
          else {Label(panel,classes[profile.role],42,row,365,39);row+=45;}
          Choice("Rosto   /   "+(profile.face+1),()=>Change(ref profile.face));
          Choice("Cabelo   /   "+(profile.hair+1),()=>Change(ref profile.hair));
          Choice("Cor   /   "+(profile.dye==0?"Preto":"Prata"),()=>Change(ref profile.dye));
          Choice("Pele   /   "+(profile.skin+1),()=>Change(ref profile.skin));
          Choice("Altura   /   "+(profile.height+1),()=>Change(ref profile.height,3));
          Choice("Porte   /   "+(profile.body+1),()=>Change(ref profile.body,3));
          Choice("Salvar e voltar",()=>{if(string.IsNullOrWhiteSpace(profile.name))profile.name="Akira";save.Write(profile);Show("menu");});break;
       case "config":
          Choice("Tela cheia   /   "+(Screen.fullScreen?"Sim":"Não"),()=>Screen.fullScreen=!Screen.fullScreen);
          Choice("Resolução   /   1280 × 720",()=>Screen.SetResolution(1280,720,Screen.fullScreen));
          Choice("Resolução   /   1920 × 1080",()=>Screen.SetResolution(1920,1080,Screen.fullScreen));
          Choice("Qualidade   /   "+QualitySettings.names[QualitySettings.GetQualityLevel()],()=>{QualitySettings.SetQualityLevel((QualitySettings.GetQualityLevel()+1)%QualitySettings.names.Length);Show("config");});
          Option("Mouse","sens",sensitivity*3,v=>sensitivity=.01f+v*.3f);
          Option("Volume geral","vol",AudioListener.volume,v=>AudioListener.volume=v);
          Option("Música","mus",audioBed.volume,v=>audioBed.volume=v);Option("Efeitos","fx",audioBed.effects,v=>audioBed.effects=v);
          Back();break;
       case "pausa":
          Choice("Continuar",()=>Show("jogo"));Choice("Inventário",()=>Show("bolsa"));Choice("Configurações",()=>Show("config"));Choice("Voltar ao menu",Leave);
          if(!solo)Label(panel,"A sessão continua durante o menu.",42,row,360,55,16,Ice);break;
       case "bolsa":
          var w=session.world;
          string list=profile.name+"   /   Nível "+(1+profile.xp/300)+"   /   "+profile.xp+" XP\nLâmina ritual   •   Ervas × "+session.Me?.herbs+"\n";
          for(int i=0;i<6;i++)if((w.items&(1<<i))!=0)list+="\n"+Kurohana.Names[i];
          if(profile.cleared!=0)list+="\nFio de Fusuma   •   Purificada";
          Label(panel,list,42,row,365,244,18);row+=255;
          if(profile.cleared!=0 && profile.spent==0){
             for(int i=0;i<3;i++){int k=i;Choice("+1   "+attributes[profile.role*3+k],()=>{profile.Spend(k);save.Write(profile);Show("bolsa");});}
          }
          Choice("Voltar",()=>Show("jogo"));break;
    }
 }
 void Back()=>Choice("Voltar",()=>Show(session==null?"menu":"pausa"));
 void Change(ref int value,int n=2){value=(value+1)%n;Show("personagem");}
 void Option(string name,string key,float value,System.Action<float> write){
    Choice(name+"   /   "+Mathf.RoundToInt(value*100)+"%",()=>{var v=value>.89f?0:value+.1f;write(v);PlayerPrefs.SetFloat(key,key=="sens"?sensitivity:v);Show("config");});
 }
 void Hud(World w,Actor a){
    string resource=a.profile.role==0?"Fé":a.profile.role==1?"Instinto":"Essência";
    stats.text=$"{a.profile.name}    /    {classes[a.profile.role]}\nVida {a.hp:0}     Vigor {a.energy:0}     {resource} {a.power:0}\nQ  Técnica {a.cd:0}s    R  Forma    H  Erva × {a.herbs}\nF  Pesado   •   Tab  Bolsa   •   Esc  Menu";
    int f=0,m=0;
    for(int i=0;i<3;i++){f+=(w.items>>i)&1;m+=(w.items>>(i+3))&1;}
    string goal=w.stage switch{
       Stage.Santuario=>"Aproxime-se do portão e atravesse o Véu",
       Stage.Investigacao=>"Investigue as casas ou invoque Fusuma no torii ao norte",
       Stage.Confronto=>$"Fusuma   {w.enemies[0].hp:0} PV   /   Ecos   {w.enemies[1].hp:0}  •  {w.enemies[2].hp:0}",
       Stage.Derrotada=>"Os fios se rompem…",Stage.Descanso=>"Volte à aldeia. Procure a casa, as flores e o torii",
       _=>"Fusuma purificada   •   Abra a bolsa com Tab"};
    objective.text=$"K U R O H A N A    /    I\n{goal}\nFragmentos   {f}/3      Lembranças   {m}/3";
    int n=Kurohana.Near(w,a);
    prompt.text=a.read>0?a.note:n>=0?"[ E ]   "+(n>=20?"Reviver aliado":Kurohana.Names[n]):w.stage==Stage.Purificada?"+300 XP    /    Fio de Fusuma    /    Ponto de evolução":"WASD   Andar     Shift   Correr     Espaço   Esquiva     Mouse   Golpear / Defender";
    warning.text=a.hp<=0?"Aguarde um aliado":a.execution>0?"O fio apertou":a.call>0?a.profile.name+"…\nPARE.":w.stage==Stage.Purificada && w.timer>0?"“Você se lembrou de mim.\nAgora posso voltar para casa.”":a.root>0?"Preso pelos fios":"";
    party.text="";foreach(var b in w.party)if(b!=null && b!=a)party.text+=$"{b.profile.name}    {b.hp:0} PV\n";
 }
}
}


