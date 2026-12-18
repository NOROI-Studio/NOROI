using UnityEngine;
using UnityEngine.UI;
using static Noroi.Shapes;
using G = Noroi.InkMark.Glyph;

namespace Noroi {
public sealed partial class NoroiGame {
    struct Gauge {
        RectTransform strip;float width,height;
        public Gauge(RectTransform p,float x,float y,float w,float h,string hex){
            width=w;height=h;
            Box(p,x-1,y-2,w+2,h+4,"080E12",.88f);
            Box(p,x,y,w,h,"393839",.92f);
            strip=Box(p,x,y,w,h,hex);
            var shine=Mark(strip,G.Veil,0,0,w,h,"FFFFFF",.25f).rectTransform;
            shine.anchorMin=Vector2.zero;shine.anchorMax=Vector2.one;shine.offsetMin=shine.offsetMax=Vector2.zero;
            Box(p,x,y+h+1,w,1,Amber,.5f);
            Mark(p,G.Rhombus,x+w+1,y+h*.5f-3,6,6,Amber);
        }
        public void Set(float percent,bool snap=false){
            float desired=width*Mathf.Clamp01(percent);
            float next=snap?desired:Mathf.Lerp(strip.sizeDelta.x,desired,1-Mathf.Exp(-16*Time.unscaledDeltaTime));
            if(Mathf.Abs(next-desired)<.1f)next=desired;
            if(strip.sizeDelta.x!=next)strip.sizeDelta=new Vector2(next,height);
        }
    }

    Gauge life,breath,charge,bossLife,echoLeft,echoRight,callProgress;
    Text allyNames,objective,counts,prompt,warning,alertSub,skillCooldown,formTime,herbCount,resource;
    RectTransform bossPanel,interaction,challenge,alertGroup;
    InkMark skillReady,formReady,crest,skillGlyph,formGlyph,herbGlyph;
    float enteredAt,previousCooldown,readyGlow;
    bool explainedWalk,explainedFight;
    Stage previousStage=(Stage)(-1);

    void BuildHud(){
        Mark(panel,G.Veil,0,0,1280,142,Dark,.57f);
        Mark(panel,G.Stroke,22,30,337,49,Dark,.54f);
        life=new Gauge(panel,78,41,217,9,"B02E2D");
        breath=new Gauge(panel,78,57,186,5,"9AB98C");
        charge=new Gauge(panel,78,69,155,4,"63C4D4");
        Mark(panel,G.Dot,23,22,72,72,"0A1117",.97f);
        Mark(panel,G.Enso,20,18,78,78,Amber,.85f);
        Mark(panel,G.Seal,31,29,56,56,Amber,.81f);
        crest=Mark(panel,G.Gate,42,40,34,34,Ivory);
        allyNames=Label(panel,"",42,100,310,79,17,SpiritBlue,TextAnchor.UpperLeft);
        resource=Label(panel,"",104,78,266,21,15,Muted);

        Label(panel,"K U R O H A N A",969,24,241,27,20,Amber,Right,true);
        Mark(panel,G.Crest,1220,21,34,34,Amber);
        Mark(panel,G.Mist,920,58,345,1,Amber,.67f);
        objective=Label(panel,"",856,65,389,51,20,Ivory,TextAnchor.UpperRight);
        counts=Label(panel,"",870,116,375,22,16,"D4D9D2",Right);
        bossPanel=Box(panel,419,19,442,89);
        Label(bossPanel,"F U S U M A",10,0,422,33,23,Ivory,Center,true);
        bossLife=new Gauge(bossPanel,19,39,402,7,"B63033");
        echoLeft=new Gauge(bossPanel,90,56,108,4,"CE896E");
        echoRight=new Gauge(bossPanel,244,56,108,4,"CE896E");
        Mark(bossPanel,G.Knot,210,49,22,22,Amber);
        bossPanel.gameObject.SetActive(false);

        Skill(1036,"Q",G.Gate,SpiritBlue,out skillGlyph,out skillReady,out skillCooldown);
        Skill(1112,"R",G.Wings,Amber,out formGlyph,out formReady,out formTime);
        Skill(1188,"H",G.Leaf,"B1CCA1",out herbGlyph,out _,out herbCount);
        interaction=Box(panel,255,587,770,65);
        Mark(interaction,G.Mist,0,0,770,65,Dark,.74f);
        Mark(interaction,G.Mist,92,1,586,1,Amber,.51f);
        Mark(interaction,G.Mist,92,63,586,1,Amber,.51f);
        prompt=Label(interaction,"",32,3,706,59,20,Ivory,Center);
        interaction.gameObject.SetActive(false);

        alertGroup=Box(panel,0,180,1280,165);
        challenge=Box(alertGroup,0,0,1280,165);
        Mark(challenge,G.Fray,0,-77,1280,283,Vermilion,.92f);
        Mark(challenge,G.Mist,315,-14,650,182,Dark,.68f);
        Mark(challenge,G.Enso,556,-12,168,168,Vermilion,.62f);
        callProgress=new Gauge(challenge,545,151,190,3,"ED9181");
        warning=Label(alertGroup,"",160,19,960,78,54,Ivory,Center,true);
        alertSub=Label(alertGroup,"",190,100,900,37,22,Ivory,Center);
        alertGroup.gameObject.SetActive(false);
        previousStage=(Stage)(-1);
    }

    void Skill(float x,string key,G symbol,string color,out InkMark icon,out InkMark ring,out Text count){
        var slot=Box(panel,x,600,65,86);
        Mark(slot,G.Rhombus,-5,-5,75,75,Dark,.9f);
        Mark(slot,G.Seal,-5,-5,75,75,Amber,.93f);
        icon=Mark(slot,symbol,14,14,37,37,color);
        ring=Mark(slot,G.Ring,7,7,51,51,color,.52f);
        Label(slot,key,0,69,65,21,17,Ivory,Center);
        count=Label(slot,"",45,42,34,26,18,Ivory,Center);
    }

    void Hud(World w,Actor a){
        int role=a.profile.role;
        bool refresh=w.stage!=previousStage;
        if(refresh){
            enteredAt=Time.unscaledTime;
            previousStage=w.stage;
            bossPanel.gameObject.SetActive(w.stage==Stage.Confronto);
            crest.glyph=role==0?G.Gate:role==1?G.Wings:G.Eye;crest.SetVerticesDirty();
            skillGlyph.glyph=role==0?G.Knot:role==1?G.Blade:G.Eye;skillGlyph.SetVerticesDirty();
        }
        life.Set(a.hp*.01f,refresh);breath.Set(a.energy*.01f,refresh);charge.Set(a.power*.01f,refresh);
        resource.text=role!=0 && a.taint>1?(role==1?"Corrupção   "+Mathf.CeilToInt(a.taint)+"%":"Estabilidade   "+Mathf.RoundToInt(100-a.taint)+"%"):"";
        var ready=a.cd<=0;
        if(ready && previousCooldown>0)readyGlow=Time.unscaledTime+1;
        previousCooldown=a.cd;
        skillReady.Fill=1-a.cd/7;
        skillGlyph.color=ready?(readyGlow>Time.unscaledTime?Color.white:Tint(SpiritBlue)):Tint("618490");
        formReady.Fill=a.form>0?a.form/8:a.power/50;
        formGlyph.color=Tint(a.form>0?Ivory:a.power>=50?Amber:"746451");
        herbGlyph.color=Tint(a.herbs>0?"B1CCA1":"526653");
        skillCooldown.text=ready?"":Mathf.CeilToInt(a.cd).ToString();
        formTime.text=a.form>0?Mathf.CeilToInt(a.form).ToString():"";
        herbCount.text=a.herbs.ToString();

        int f=0,m=0;
        for(int i=0;i<3;i++){f+=(w.items>>i)&1;m+=(w.items>>(i+3))&1;}
        objective.text=w.stage switch{
            Stage.Santuario=>"Atravesse o Véu no primeiro portão",
            Stage.Investigacao=>f==3?"Invoque Fusuma no portão ao norte":"Investigue as casas ou invoque Fusuma no portão ao norte",
            Stage.Confronto=>"Derrote a Costureira e os Ecos",
            Stage.Derrotada=>"Os fios se rompem…",
            Stage.Descanso=>"Procure as Lembranças na aldeia",
            _=>profile.spent==0?"A maldição se desfez. Abra a bolsa com Tab":"Fusuma descansa em paz"
        };
        var progressY=w.stage==Stage.Investigacao && f<3 ? -116 : -93;
        if(counts.rectTransform.anchoredPosition.y!=progressY)
            counts.rectTransform.anchoredPosition=new Vector2(870,progressY);
        counts.text=w.stage==Stage.Santuario?"I     /     A Costureira de Rostos":
            w.stage==Stage.Investigacao?"Fragmentos de Verdade     "+f+" / 3":
            w.stage==Stage.Descanso?"Lembranças     "+m+" / 3":"";
        if(w.stage==Stage.Confronto && w.enemies.Length==3){
            bossLife.Set(w.enemies[0].hp/w.enemies[0].max,refresh);
            echoLeft.Set(w.enemies[1].hp/w.enemies[1].max,refresh);
            echoRight.Set(w.enemies[2].hp/w.enemies[2].max,refresh);
        }
        string party="";
        foreach(var b in w.party)if(b!=null && b!=a)party+=b.profile.name+"    "+(b.hp<=0?"Caído":Mathf.CeilToInt(b.hp)+" PV")+"\n";
        allyNames.text=party;
        int n=Kurohana.Near(w,a);
        bool stop=a.call>0 && w.stage==Stage.Investigacao;
        bool farewell=w.stage==Stage.Purificada && w.timer>0;
        bool trapped=a.root>0||a.execution>0;
        bool special=stop||a.hp<=0||trapped||farewell;
        if(alertGroup.gameObject.activeSelf!=special)alertGroup.gameObject.SetActive(special);
        if(special){
            challenge.gameObject.SetActive(stop);
            callProgress.Set(a.call/2.45f,true);
            warning.text=a.hp<=0?"Você caiu":a.execution>0?"O fio apertou":stop?"PARE.":trapped?"Preso pelos fios":"Fusuma";
            alertSub.text=a.hp<=0?"Aguarde o resgate de um aliado":stop?a.profile.name+"…   Não se mova.":trapped?"":"“Você se lembrou de mim. Agora posso voltar para casa.”";
            warning.rectTransform.localScale=Vector3.one*(stop?1+.035f*Mathf.Sin(Time.unscaledTime*9):1);
        }
        float elapsed=Time.unscaledTime-enteredAt;
        if(a.moving||elapsed>6)explainedWalk=true;
        if(w.stage==Stage.Confronto && (a.swing>0||elapsed>6))explainedFight=true;
        string copy=stop||trapped||a.hp<=0?"":
            a.read>0?a.note:n>=0?"E     /     "+(n>=20?"Reviver aliado":Kurohana.Names[n]):
            farewell?"+300 XP      /      Fio de Fusuma      /      1 ponto de evolução":
            !explainedWalk && w.stage==Stage.Santuario?"W A S D    Caminhar          Shift    Correr          Esc    Menu":
            !explainedFight && w.stage==Stage.Confronto?"Mouse esq.    Golpear          Mouse dir.    Defender          Espaço    Esquivar":"";
        if(interaction.gameObject.activeSelf!=(copy!=""))interaction.gameObject.SetActive(copy!="");
        prompt.text=copy;
    }
}
}
