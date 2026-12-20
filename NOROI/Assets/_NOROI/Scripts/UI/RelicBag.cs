using UnityEngine;
using UnityEngine.UI;
using G = Noroi.InkMark.Glyph;

namespace Noroi {
public sealed partial class NoroiGame {
    int selectedItem;
    readonly G[] itemSymbols={G.Blade,G.Leaf,G.Needle,G.Kimono,G.Letter,G.Doll,G.Comb,G.Drawing,G.Thread,G.Gate,G.Knot,G.Wings};
    static string ItemName(int i)=>i==0?"Lâmina ritual":i==1?"Erva medicinal":i==8?"Fio de Fusuma":Kurohana.Names[i>=9?i+7:i-2];
    static string Category(int i)=>i==0?"Arma equipada":i==1?"Consumível":i==8?"Material":i<5?"Fragmento de Verdade":"Lembrança";
    void Inventory(){
        var w=session.world;var player=session.Me;
        Heading("Inventário",profile.name.ToUpperInvariant()+"     /     NÍVEL  "+(1+profile.xp/300)+"     /     "+profile.xp+" XP");
        Label(panel,"E Q U I P A M E N T O     E     C U R A",70,168,430,32,16,Amber);
        ItemButton(0,69,209);ItemButton(1,183,209);
        Label(panel,"F R A G M E N T O S     D E     V E R D A D E",70,326,430,32,16,Amber);
        Label(panel,"L E M B R A N Ç A S",70,478,420,32,16,Amber);
        for(int i=0;i<9;i++){
            int x=69+(i%3)*114,y=i<3?365:i<6?509:576;
            if((w.items&(1<<i))!=0)ItemButton(i>=6?i+3:i+2,x,y);
            else{
                Mark(panel,G.Seal,x,y,i>=3?59:86,i>=3?59:86,Muted,.33f);
                Mark(panel,G.Rhombus,x+(i>=3?25:38),y+(i>=3?25:38),10,10,Muted,.5f);
            }
        }
        if(profile.cleared!=0)ItemButton(8,297,209);
        ActionAt(panel,"Voltar",65,640,335,44,()=>Show("jogo"),true);
        Box(panel,480,64,1,587,Amber,.33f);
        Mark(panel,G.Rhombus,475,348,11,11,Amber,.73f);

        int id=selectedItem;
        Mark(panel,G.Enso,804,63,136,136,Amber,.51f);
        Mark(panel,itemSymbols[id],833,92,78,78,Ivory);
        Label(panel,Category(id).ToUpperInvariant(),539,203,666,34,17,Amber,Center);
        Label(panel,ItemName(id),539,235,666,60,36,Ivory,Center,true);
        var text=id==0?"A lâmina que atravessa o Véu. Três acertos seguidos ativam "+(profile.role==0?"Flor de jade e recuperam 12 PV.":profile.role==1?"Corte carmesim e causam 16 de dano extra.":"Nó da lua e interrompem a conjuração."):
            id==1?"Restaura até 45 pontos de vida. Pressione H durante a jornada para consumir uma erva.":
            id==8?"Um fio preservado quando o último nó se desfez. Fusuma nunca mais terá o nome esquecido.":Kurohana.Stories[id>=9?id+7:id-2];
        Label(panel,text,598,300,549,78,21,Ivory,Center);
        string detail=id==0?"Leve    17         /         Terceiro golpe    28         /         Pesado    39":
            id==1?"Vida atual    "+Mathf.CeilToInt(player?.hp??0)+"      /      Após usar    "+Mathf.CeilToInt(Mathf.Min(100,(player?.hp??0)+((player?.herbs??0)>0?45:0))):
            "Quantidade     1";
        Label(panel,detail,537,389,670,35,18,SpiritBlue,Center);
        Mark(panel,G.Mist,557,449,630,1,Amber,.6f);
        if(profile.cleared!=0 && profile.spent==0){
            Label(panel,"Escolha um atributo para evoluir",535,461,670,39,22,Amber,Center,true);
            for(int i=0;i<3;i++){
                int k=i;
                ActionAt(panel,"+1    "+attributes[profile.role*3+k],683,508+47*k,379,43,()=>{
                    profile.Spend(k);save.Write(profile);Show("bolsa");
                },false,19,true);
            }
        }else{
            Label(panel,classes[profile.role],538,482,670,49,24,Amber,Center,true);
            string technique=profile.role==0?"Cura aliados próximos e fere inimigos.":profile.role==1?"Atinge inimigos próximos com força ampliada.":"Interrompe inimigos e retarda o próximo ataque.";
            Label(panel,"Q    "+technique+"\nR    Transforme-se ao reunir 50 de energia.",539,540,670,87,19,Ivory,Center);
        }
    }
    void ItemButton(int id,float x,float y){
        var r=Box(panel,x,y,86,86);
        if(id>=5&&id!=8)r.localScale=Vector3.one*.69f;
        var selected=selectedItem==id;
        var fill=Mark(r,G.Rhombus,0,0,86,86,"FFFFFF");fill.raycastTarget=true;
        var b=r.gameObject.AddComponent<Button>();b.targetGraphic=fill;
        var colors=b.colors;colors.normalColor=Shapes.Tint(selected?"783528":"1B2A31");
        colors.highlightedColor=colors.selectedColor=Shapes.Tint("885136");
        colors.pressedColor=Shapes.Tint("BC7844");b.colors=colors;
        Mark(r,G.Seal,0,0,86,86,selected?Ivory:Amber);
        Mark(r,itemSymbols[id],22,22,42,42,selected?Ivory:Amber);
        if(id==1)Label(r,(session.Me?.herbs??0).ToString(),57,58,30,24,18,SpiritBlue,Center);
        b.onClick.AddListener(()=>{selectedItem=id;Show("bolsa");});
    }
}
}
