using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using static Noroi.Shapes;
using G = Noroi.InkMark.Glyph;

namespace Noroi {
public sealed partial class NoroiGame {
    const string Ivory="F6EBD6",Amber="E0BC7F",Muted="B5B7B4",Dark="071018",SpiritBlue="8EE5E4",Vermilion="CF463A";
    const TextAnchor Center=TextAnchor.MiddleCenter,Right=TextAnchor.MiddleRight;
    RectTransform canvas,panel;
    Font serif,sans;
    Figure preview;
    float previewAngle,previewZoom=1,row;
    string[] classes=>chapter.classes;
    string[] attributes=>chapter.attributes;
    CanvasGroup veil;
    float fadedAt;

    void InitUI(){
        var go=new GameObject("Véu",typeof(RectTransform),typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));
        canvas=go.GetComponent<RectTransform>();
        go.GetComponent<Canvas>().renderMode=RenderMode.ScreenSpaceOverlay;
        var sc=go.GetComponent<CanvasScaler>();
        sc.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;
        sc.referenceResolution=new Vector2(1280,720);
        sc.screenMatchMode=CanvasScaler.ScreenMatchMode.Expand;
        new GameObject("Eventos",typeof(EventSystem),typeof(InputSystemUIInputModule));
        serif=Resources.Load<Font>("NoroiFonts/Marcellus-Regular");
        sans=Resources.Load<Font>("NoroiFonts/AlegreyaSans-Medium");
        if(!sans)sans=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if(!serif)serif=sans;
        sensitivity=PlayerPrefs.GetFloat("sens",.11f);
        AudioListener.volume=PlayerPrefs.GetFloat("vol",.8f);
        audioBed.volume=PlayerPrefs.GetFloat("mus",.5f);
        audioBed.voices=PlayerPrefs.GetFloat("voz",.86f);
        audioBed.effects=PlayerPrefs.GetFloat("fx",.7f);
    }

    void LateUpdate(){
        if(veil && veil.alpha<1)veil.alpha=Mathf.SmoothStep(.2f,1,(Time.unscaledTime-fadedAt)*5);
    }

    static RectTransform Box(Transform parent,float x,float y,float w,float h,string color=null,float opacity=1){
        var r=new GameObject("Papel",typeof(RectTransform),typeof(CanvasRenderer)).GetComponent<RectTransform>();
        r.SetParent(parent,false);
        r.anchorMin=r.anchorMax=r.pivot=Vector2.up;
        r.anchoredPosition=new Vector2(x,-y);r.sizeDelta=new Vector2(w,h);
        if(color!=null){
            var c=Tint(color);c.a=opacity;
            var img=r.gameObject.AddComponent<Image>();img.color=c;img.raycastTarget=false;
        }
        return r;
    }
    static InkMark Mark(Transform parent,G symbol,float x,float y,float w,float h,string hex,float opacity=1){
        var r=Box(parent,x,y,w,h);
        var art=r.gameObject.AddComponent<InkMark>();
        art.glyph=symbol;art.raycastTarget=false;
        var c=Tint(hex);c.a=opacity;art.color=c;
        return art;
    }
    Text Label(Transform parent,string text,float x,float y,float w,float h,int size=20,string color=Ivory,TextAnchor align=TextAnchor.MiddleLeft,bool roman=false){
        var t=Box(parent,x,y,w,h).gameObject.AddComponent<Text>();
        t.font=roman?serif:sans;t.fontSize=size;t.color=Tint(color);t.text=text;
        t.raycastTarget=false;t.alignment=align;t.supportRichText=false;
        t.verticalOverflow=VerticalWrapMode.Overflow;
        var shadow=t.gameObject.AddComponent<Shadow>();
        shadow.effectDistance=new Vector2(1,-1);
        shadow.effectColor=new Color(0,.015f,.034f,.86f);
        return t;
    }

    void ActionAt(Transform parent,string label,float x,float y,float width,float height,Action effect,bool emphasized=false,int size=20,bool middle=false){
        var r=Box(parent,x,y,width,height);r.name=label;
        var wash=Mark(r,middle?G.Mist:G.Stroke,0,0,width,height,"FFFFFF");wash.raycastTarget=true;
        var b=r.gameObject.AddComponent<Button>();b.targetGraphic=wash;
        var c=b.colors;c.fadeDuration=.14f;
        c.normalColor=emphasized?new Color(.53f,.11f,.10f,.91f):new Color(.22f,.22f,.21f,.055f);
        c.highlightedColor=c.selectedColor=new Color(.76f,.25f,.15f,.85f);
        c.pressedColor=new Color(.88f,.49f,.2f,.98f);b.colors=c;
        if(!middle){
            Mark(r,G.Seal,11,height*.5f-8,16,16,Amber);
            Mark(r,G.Rhombus,15,height*.5f-4,8,8,emphasized?Ivory:Amber);
        }
        Label(r,label,middle?0:39,0,middle?width:width-45,height,size,emphasized?Ivory:"E9DFC9",middle?Center:TextAnchor.MiddleLeft,true);
        b.onClick.AddListener(()=>{effect();});
    }
    void Choice(string label,Action effect,bool strong=false){
        ActionAt(panel,label,65,row,385,43,effect,strong,21);row+=47;
    }
    void Field(string caption,string value,Action<string> set){
        Label(panel,caption,75,row,110,42,17,Amber);
        var r=Box(panel,192,row,270,40,Dark,.63f);
        var img=r.GetComponent<Image>();img.raycastTarget=true;
        Box(r,0,39,270,1,Amber,.65f);
        var f=r.gameObject.AddComponent<InputField>();f.targetGraphic=img;
        f.textComponent=Label(r,"",10,0,250,40,21);
        f.characterLimit=18;f.customCaretColor=true;f.caretColor=Tint(Ivory);
        f.selectionColor=new Color(.6f,.32f,.18f,.65f);
        f.text=value;f.onValueChanged.AddListener(s=>set(s));row+=51;
    }
    void Heading(string title,string kicker){
        Mark(panel,G.Crest,64,46,36,36,Amber);
        Label(panel,kicker,116,44,410,40,16,Amber);
        Label(panel,title,64,83,485,68,42,Ivory,TextAnchor.MiddleLeft,true);
        Mark(panel,G.Shade,65,155,440,1,Amber);
        row=181;
    }

    void Show(string next){
        bool changed=page!=next;
        page=next;bool play=page=="jogo";
        Cursor.visible=!play;Cursor.lockState=play&&!touchMode?CursorLockMode.Locked:CursorLockMode.None;
        if(panel){panel.gameObject.SetActive(false);Destroy(panel.gameObject);}
        if(preview!=null){Destroy(preview.root.gameObject);preview=null;}
        panel=Box(canvas,0,0,1280,720);
        panel.anchorMin=panel.anchorMax=panel.pivot=new Vector2(.5f,.5f);
        panel.name=page;
        veil=panel.gameObject.AddComponent<CanvasGroup>();fadedAt=Time.unscaledTime;
        veil.alpha=changed?.2f:1;
        if(play){BuildHud();Extras();return;}
        var wash=Box(panel,0,0,1280,720,Dark,page=="bolsa"?.89f:session!=null?.50f:.07f);
        wash.anchorMin=Vector2.zero;wash.anchorMax=Vector2.one;wash.offsetMin=wash.offsetMax=Vector2.zero;
        Mark(panel,G.Shade,-120,0,870,720,Dark,.99f);
        Mark(panel,G.Shade,-40,0,page=="menu"?510:620,720,Dark,.79f);
        switch(page){
            case "menu": TitleMenu();break;
            case "creditos":
                Heading("Créditos","O   V A L E   D A S   L E M B R A N Ç A S");
                Label(panel,"João   &   Diego",69,196,445,55,30,Ivory,TextAnchor.MiddleLeft,true);
                Label(panel,"Criação e direção de NOROI",71,250,422,34,19,Amber);
                Label(panel,"Tipografia\nMarcellus   /   Brian J. Bonislawsky, Astigmatic\nAlegreya Sans   /   The Alegreya Sans Project Authors\nSIL Open Font License 1.1",71,313,480,127,18,Muted);
                row=505;Back();break;
            case "personagem":
                if(changed){previewAngle=0;previewZoom=1;}
                CharacterMenu();break;
            case "config": SettingsMenu();break;
            case "pausa":
                Heading("Pausa","K U R O H A N A     /     I");
                Choice("Continuar",()=>Show("jogo"),true);
                Choice("Inventário",()=>Show("bolsa"));Choice("Configurações",()=>Show("config"));Choice("Voltar ao menu",Leave);
                Label(panel,touchMode?"Arraste à esquerda para mover e até a borda para correr.\nDeslize à direita para girar a câmera. Toque em Mira para seguir o inimigo.\nUse Esquiva para cancelar o golpe antes do impacto.":"Movimento    WASD       Corrida    Shift       Esquiva    Espaço\nAtaque    Mouse esq.       Defesa    Mouse dir.       Pesado    F\nTécnica    Q      Forma    R      Erva    H      Interação    E\nInventário    Tab       Menu    Esc",73,494,485,146,18,Muted);break;
            case "bolsa":
                if(changed)selectedItem=0;
                Inventory();break;
        }
    }

    void TitleMenu(){
        Mark(panel,G.Sun,157,36,152,152,"AF3025",.86f);
        Mark(panel,G.Crest,210,50,45,45,Amber,.87f);
        Label(panel,"N O R O I",41,77,383,117,78,Ivory,Center,true);
        Label(panel,"O   V A L E   D A S   L E M B R A N Ç A S",40,184,383,33,16,Amber,Center);
        Mark(panel,G.Mist,60,231,340,1.5f,Amber,.82f);
        Mark(panel,G.Rhombus,224,226,12,12,Amber);
        row=273;
        Choice("Jogar solo",Begin,true);
        if((profile.cleared&1)!=0)Choice("Repetir caçada",()=>{
            Begin();
            if(session==null)return;
            var world=session.world;
            world.stage=Stage.Santuario;
            world.items=world.lamps=world.floors=0;
            replay=true;
        });
        Choice("Personagem",()=>Show("personagem"));
        Choice("Configurações",()=>Show("config"));
        Choice("Créditos",()=>Show("creditos"));
        Choice("Sair",Application.Quit);
        if(string.IsNullOrWhiteSpace(error)){
            Mark(panel,G.Shade,71,623,335,1,Amber,.45f);
            Label(panel,profile.name+"     /     "+classes[profile.role],75,636,472,47,18,"DDC8A5");
        }else Label(panel,error,74,619,440,73,17,"FFB29C");
    }
    void Back()=>Choice("Voltar",()=>Show(session==null?"menu":"pausa"));

    void CharacterMenu(){
        Heading("Seu Portador","P E R S O N A G E M");
        preview=new Figure(null,profile);preview.root.position=new Vector3(0,0,-3);
        preview.root.Rotate(0,165+previewAngle,0);
        Field("Nome",profile.name,s=>profile.name=s);
        if(profile.cleared==0)Cycle("Classe",classes[profile.role],d=>Change(ref profile.role,d,3));
        else{Label(panel,classes[profile.role],73,row,390,43,20,Amber);row+=43;}
        Cycle("Rosto","Traços "+(profile.face+1),d=>Change(ref profile.face,d));
        Cycle("Cabelo",new[]{"Curto","Preso","Solto"}[profile.hair],d=>Change(ref profile.hair,d,3));
        Cycle("Cor do cabelo",profile.dye==0?"Preto":"Prata",d=>Change(ref profile.dye,d));
        Cycle("Pele","Tom "+(profile.skin+1),d=>Change(ref profile.skin,d));
        Cycle("Altura",new[]{"Baixa","Média","Alta"}[profile.height],d=>Change(ref profile.height,d,3));
        Cycle("Porte",new[]{"Leve","Médio","Robusto"}[profile.body],d=>Change(ref profile.body,d,3));
        row+=32;
        Choice("Salvar e voltar",()=>{
            profile.name=string.IsNullOrWhiteSpace(profile.name)?"Akira":profile.name.Trim();
            save.Write(profile);Show("menu");
        },true);
        Mark(panel,G.Mist,635,633,460,58,Dark,.8f);
        ActionAt(panel,"Girar  −",675,638,120,48,()=>previewAngle-=30,false,18,true);
        ActionAt(panel,previewZoom>1?"Afastar":"Aproximar",795,638,140,48,()=>{previewZoom=previewZoom>1?1:1.4f;Show("personagem");},false,18,true);
        ActionAt(panel,"Girar  +",935,638,120,48,()=>previewAngle+=30,false,18,true);
    }
    void Change(ref int value,int step,int count=2){value=(value+step+count)%count;Show("personagem");}
    void Cycle(string label,string value,Action<int> step){
        Label(panel,label,75,row,170,40,18,Muted);
        ActionAt(panel,"‹",209,row,38,39,()=>step(-1),false,26,true);
        Label(panel,value,246,row,195,39,18,Ivory,Center);
        ActionAt(panel,"›",440,row,38,39,()=>step(1),false,26,true);
        Mark(panel,G.Shade,70,row+40,438,1,Muted,.23f);
        row+=43;
    }

    void SettingsMenu(){
        Heading("Configurações","I M A G E M    /    S O M");
        var qualities=new[]{"Baixo","Médio","Alto","Ultra"};
        Cycle("Qualidade",qualities[VisualQuality.Level],d=>{
            VisualQuality.Apply((VisualQuality.Level+4+d)%4);Show("config");
        });
        Cycle("Tela cheia",Screen.fullScreen?"Sim":"Não",d=>{
            Screen.fullScreen=!Screen.fullScreen;StartCoroutine(AfterResize());
        });
        Cycle("Resolução",Screen.width+" × "+Screen.height,d=>{
            int[] widths={1280,1600,1920,2560,3840};
            int i=0;
            while(i<widths.Length-1&&Screen.width>(widths[i]+widths[i+1])/2)i++;
            int w=widths[(i+d+widths.Length)%widths.Length];
            Screen.SetResolution(w,w*9/16,Screen.fullScreen);StartCoroutine(AfterResize());
        });
        Cycle("Tremor de câmera",VisualQuality.Shake?"Sim":"Não",d=>{VisualQuality.Shake=!VisualQuality.Shake;Show("config");});
        Cycle("Clarões intensos",VisualQuality.Flashes?"Sim":"Não",d=>{VisualQuality.Flashes=!VisualQuality.Flashes;Show("config");});
        row+=11;
        Dial("Sensibilidade","sens",Mathf.InverseLerp(.01f,.31f,sensitivity),v=>sensitivity=.01f+v*.3f);
        Dial("Volume geral","vol",AudioListener.volume,v=>AudioListener.volume=v);
        Dial("Música","mus",audioBed.volume,v=>audioBed.volume=v);
        Dial("Efeitos","fx",audioBed.effects,v=>audioBed.effects=v);
        Dial("Vozes","voz",audioBed.voices,v=>audioBed.voices=v);
        row+=4;Back();
    }
    System.Collections.IEnumerator AfterResize(){
        yield return null;yield return null;
        VisualQuality.RefreshResolution();if(page=="config")Show("config");
    }
    void Dial(string label,string key,float initial,Action<float> write){
        Label(panel,label,75,row,147,41,18,Muted);
        var r=Box(panel,222,row,195,40,Dark,0);
        r.GetComponent<Image>().raycastTarget=true;
        Box(r,0,18,195,4,"627171",.65f);
        var rail=Box(r,0,18,195,4);
        var fill=Box(rail,0,0,0,0,Amber);
        fill.offsetMin=fill.offsetMax=Vector2.zero;
        var handle=Mark(rail,G.Rhombus,0,0,16,16,Ivory).rectTransform;
        handle.pivot=new Vector2(.5f,.5f);handle.anchoredPosition=Vector2.zero;
        var v=Label(panel,Mathf.RoundToInt(initial*100)+"%",414,row,56,41,17,Ivory,Right);
        var slider=r.gameObject.AddComponent<Slider>();slider.fillRect=fill;slider.handleRect=handle;
        slider.targetGraphic=handle.GetComponent<InkMark>();slider.value=initial;
        slider.onValueChanged.AddListener(n=>{
            write(n);PlayerPrefs.SetFloat(key,key=="sens"?sensitivity:n);v.text=Mathf.RoundToInt(n*100)+"%";
        });
        row+=43;
    }
}
}
