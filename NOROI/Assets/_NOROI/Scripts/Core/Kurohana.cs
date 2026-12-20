using System;
namespace Noroi {
public static class Kurohana {
 public static readonly float[] X={-10,10,-10,10,-4,5,0,0,-4,4,-3,3,-4,-22,22,0,-21,21,0};
 public static readonly float[] Z={10,18,26,10,23,30,33,2,7,16,4,7,30,12,39,64,19,33,58};
 public static readonly string[] Names={"Agulha de Osso","Quimono Rasgado","Carta de Inocência","Boneca de Pano","Pente de Cabelo","Desenho Infantil","Invocar Fusuma","Atravessar o Véu","Acender lanterna","Acender lanterna","Vovó Tsuru","Tetsu","Hana","Receber bênção do poente","Receber bênção do nascente","Receber bênção do norte","Sino de Bronze","Laço de Seda","Garça de Papel"};
 public static readonly string[] Stories={
 "A agulha fechava feridas. Fusuma perde vitalidade.",
 "Ela tentou proteger as crianças. Seus fios perdem força.",
 "O prefeito falsificou a acusação. O selo bloqueia o ataque em área.",
 "A boneca guarda o último abraço da filha.",
 "Um fio negro ainda prende as flores do pente.",
 "Sob dois rostos, uma palavra escrita a carvão. Mamãe.",
 "","","","",
 "Tsuru  •  Três estalos. Fique imóvel até passar o ruído.",
 "Tetsu  •  Procure a agulha na primeira casa à esquerda. Cuidado com o piso.",
 "Hana  •  Levaram a carta para a casa do prefeito, perto do santuário.","","","","O sino chamava as crianças para jantar.","A filha prendeu este laço no cabelo da mãe.","A última dobra guarda um pedido de perdão."};
 public static int Relic(int slot)=>slot<6?slot:slot+10;
 public static string Clue(World w,Actor a){
    float best=float.MaxValue;int id=-1;
    for(int k=3;k<9;k++){
       int i=Relic(k);float d=Dist(a.x,a.z,X[i],Z[i]);
       if(Visible(w,i)&&d<best){id=i;best=d;}
    }
    if(id<0)return "";
    string ns=Z[id]>a.z?"norte":"sul",ew=X[id]>a.x?"leste":"oeste";
    string dir=Math.Abs(X[id]-a.x)>Math.Abs(Z[id]-a.z)?ew:ns;
    return best<2.35f?"E   •   "+Names[id]:Names[id]+"   •   "+dir+"   "+(int)Math.Ceiling(best)+" m";
 }
 public static float Dist(float x,float z,float u,float v)=>(float)Math.Sqrt((x-u)*(x-u)+(z-v)*(z-v));
 public static float Flame(World w,Actor a){
    float r=w.stage==Stage.Purificada?10:6;
    if(a.z>29 && w.stage!=Stage.Purificada)r-=2;
    foreach(var b in w.party)if(b!=null && b!=a && b.hp>0 && Dist(a.x,a.z,b.x,b.z)<6)r+=2;
    foreach(var e in w.enemies)if(e.hp>0 && Dist(a.x,a.z,e.x,e.z)<5)r+=1;
    return r+(a.form>0?3:0);
 }
 public static bool Visible(World w,int i){
    if(i>=16)return w.stage==Stage.Descanso && (w.items&(1<<(i-10)))==0;
    if(i>=13)return (w.shrines&(1<<i))==0;
    if(i<6)return (w.items&(1<<i))==0 && w.stage==(i<3?Stage.Investigacao:Stage.Descanso);
    if(i==6)return w.stage==Stage.Investigacao;
    if(i==7)return w.stage==Stage.Santuario;
    if(i<10)return (w.lamps&(1<<i))==0;
    return true;
 }
 public static int Near(World w,Actor a){
    foreach(var b in w.party)if(b!=null && b!=a && b.hp<=0 && Dist(a.x,a.z,b.x,b.z)<2.5)return 20+b.id;
    for(int i=0;i<X.Length;i++)if(Visible(w,i)&&Dist(a.x,a.z,X[i],Z[i])<2.35)return i;
    return -1;
 }
 public static void Use(World w,Actor a){
    int i=Near(w,a);if(i<0||a.hp<=0)return;
    if(i>=20){w.party[i-20].hp=50;w.party[i-20].death=0;w.party[i-20].heal=1;return;}
    if(i>=16){w.items|=1<<(i-10);a.Say(Stories[i]);return;}
    if(i>=13){
       w.shrines|=1<<i;a.hp=Math.Min(100,a.hp+35);a.heal=1;a.power=100;a.herbs++;
       a.Say("Bênção recebida. +35 PV, uma erva e poder restaurado.");return;
    }
    if(i<6)w.items|=1<<i;
    else if(i==6)w.StartFight();
    else if(i==7){
       w.Wake();a.Say("Fusuma está caçando. Ataque seu véu ou procure os três fragmentos.");
    }
    else if(i<10)w.lamps|=1<<i;
    else if(i<13 && (w.trapped&(1<<i))!=0){
       w.trapped&=~(1<<i);a.herbs++;a.speaker=i==11?-1:0;a.dialogue++;a.Say("Você rompeu os fios. Recebeu uma erva.");return;
    }
    if(i>=10 && i<=12){a.speaker=i;a.dialogue++;}
    if(Stories[i]!="")foreach(var b in w.party)b?.Say(Stories[i]);
 }
}
}
