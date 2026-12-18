using System;
namespace Noroi {
public static class Kurohana {
 public static readonly float[] X={-10,10,-10,10,-4,5,0,0,-4,4,-3,3,-4};
 public static readonly float[] Z={10,18,26,10,23,30,33,2,7,16,4,7,30};
 public static readonly string[] Names={"Agulha de Osso","Quimono Rasgado","Carta de Inocência","Boneca de Pano","Pente de Cabelo","Desenho Infantil","Invocar Fusuma","Atravessar o Véu","Acender lanterna","Acender lanterna","Vovó Tsuru","Tetsu","Hana"};
 public static readonly string[] Stories={
 "A agulha fechava feridas. Fusuma perde vitalidade.",
 "Ela tentou proteger as crianças. Seus fios perdem força.",
 "O prefeito falsificou a acusação. O selo bloqueia o ataque em área.",
 "A boneca guarda o último abraço da filha.",
 "Um fio negro ainda prende as flores do pente.",
 "Sob dois rostos, uma palavra escrita a carvão. Mamãe.",
 "","","","",
 "Tsuru  •  Quando ela chamar seu nome, pare. Até o último sussurro.",
 "Tetsu  •  Procure a agulha na primeira casa à esquerda. Cuidado com o piso.",
 "Hana  •  Levaram a carta para a casa do prefeito, perto do santuário."};
 public static float Dist(float x,float z,float u,float v)=>(float)Math.Sqrt((x-u)*(x-u)+(z-v)*(z-v));
 public static float Flame(World w,Actor a){
    float r=w.stage==Stage.Purificada?10:6;
    if(a.z>29 && w.stage!=Stage.Purificada)r-=2;
    foreach(var b in w.party)if(b!=null && b!=a && b.hp>0 && Dist(a.x,a.z,b.x,b.z)<6)r+=2;
    foreach(var e in w.enemies)if(e.hp>0 && Dist(a.x,a.z,e.x,e.z)<5)r+=1;
    return r+(a.form>0?3:0);
 }
 public static bool Visible(World w,int i){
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
    if(i>=20){w.party[i-20].hp=50;return;}
    if(i<6)w.items|=1<<i;
    else if(i==6)w.StartFight();
    else if(i==7)w.stage=Stage.Investigacao;
    else if(i<10)w.lamps|=1<<i;
    if(Stories[i]!="")foreach(var b in w.party)b?.Say(Stories[i]);
 }
}
}
