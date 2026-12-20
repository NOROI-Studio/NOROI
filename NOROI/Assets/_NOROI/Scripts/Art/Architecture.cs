using UnityEngine;
using System.Collections.Generic;
using static Noroi.Shapes;
using static UnityEngine.Mathf;

namespace Noroi
{
    public sealed partial class Architecture
    {
        // Tinted URP surfaces are shared by every building.
        static Material timber=>Mat("573B32",false,"wood");
        static Material oak=>Mat("946144",false,"wood");
        static Material charred=>Mat("302427",false,"wood");
        static Material lacquer=>Mat("AC3729",false,"wood");
        static Material bronze=>Mat("D0A05B",false,"metal");
        static Material iron=>Mat("32303A",false,"metal");
        static Material tile=>Mat("414A55",false,"roof");
        static Material ridge=>Mat("59636B",false,"roof");
        static Material rock=>Mat("706C65",false,"stone");
        static Material washi=>Mat("E4D4AB",false,"paper");
        static Material hemp=>Mat("B68E56",false,"cloth");
        static Material silk=>Mat("86242D",false,"cloth");
        static Material blood=>Mat("5E1722",false,"cloth");
        static Material ember=>Mat("FF923E",true,"paper");
        static Material fire=>Mat("FFD28C",true,"paper");
        static Material emberSilk=>Mat("D95026",true,"paper");
        static Vector3 V(float x,float y,float z)=>new Vector3(x,y,z);
        static float R(float lo,float hi)=>Random.Range(lo,hi);
        readonly List<Light> fixtures=new List<Light>();
        readonly Transform root;
        readonly Transform[] boards;
        readonly List<Transform> cloths=new List<Transform>();
        Transform doll,threads,curse;
        Light candle;
        public Architecture(Transform parent,Transform[] boards)
        {
            this.boards=boards;
            root=Group("Aldeia • madeira, telha e papel",parent);
            var seed=Random.state;
            Random.InitState(3465);
            Gate(2,1); Gate(33,.86f); Gate(59,1.12f);
            for(int i=0;i<6;i++)House(i);
            Well();
            Arena();
            Random.state=seed;
        }
        public void Tick(World w,Actor me)
        {
            float t=Time.time;
            bool haunted=w.stage!=Stage.Purificada;
            bool warning=me.call>0||me.execution>0;
            for(int i=0;i<fixtures.Count;i++)
            {
                var l=fixtures[i];
                bool near=(l.transform.position-V(me.x,me.y,me.z)).sqrMagnitude<15*15;
                if(l.enabled!=near)l.enabled=near;
                if(near) l.intensity=(l==candle?4.8f:3.15f)*(.94f+.08f*Sin(7.5f*t+i)+.07f*Sin(13*t+i*2))*(warning?.48f:1);
            }
            if(curse.gameObject.activeSelf!=haunted)curse.gameObject.SetActive(haunted);
            for(int i=0;i<cloths.Count;i++)
            {
                var part=cloths[i];
                if((part.position-V(me.x,me.y,me.z)).sqrMagnitude>17*17)continue;
                part.localRotation=Quaternion.Euler((warning?19:5)*Sin(t*1.4f+i)+2*Cos(3*t),0,2*Sin(i+2*t));
            }
            threads.localRotation=Quaternion.Euler(0,0,(warning?6:.8f)*Sin(3*t));
            if(threads.gameObject.activeSelf!=haunted)threads.gameObject.SetActive(haunted);
            doll.localRotation=Quaternion.Euler(0,(me.x< -8 && me.z>9 && haunted)?138:8,0);
        }
        // Eight-sided stone tōrō with a pagoda cap. The returned node links flame and light to the same bit.
        public static Transform Lantern(Transform parent,float x,float y,float z,bool lit=true)
        {
            Transform t=Group("Ishi-dōrō",parent,x,y,z);
            var m=new Joinery(t);
            m.Turn(rock,0,-.08f,0,.28f,.41f,.34f,8);
            m.Turn(rock,0,.2f,0,.12f,.27f,.17f,8);
            m.Turn(rock,0,.32f,0,.6f,.145f,.12f,8);
            m.Turn(rock,0,.92f,0,.1f,.15f,.36f,8);
            m.Turn(rock,0,1.02f,0,.1f,.36f,.32f,8);
            for(int i=0;i<4;i++)
            {
                float a=PI*(i+.5f)*.5f;
                m.Block(rock,.27f*Cos(a),1.32f,.27f*Sin(a),.065f,.44f,.065f);
            }
            m.Turn(rock,0,1.54f,0,.07f,.4f,.48f,8);
            m.Turn(rock,0,1.61f,0,.11f,.48f,.24f,8);
            m.Turn(rock,0,1.72f,0,.12f,.24f,.09f,8);
            m.Turn(rock,0,1.84f,0,.12f,.085f,.115f,8);
            m.Turn(rock,0,1.96f,0,.14f,.115f,.01f,8);
            m.Solid(0,.78f,0,.52f,1.8f,.52f);m.Finish();
            var glow=Group("Fogo votivo",t,0,1.33f,0);var c=new Joinery(glow);
            c.Turn(fire,0,-.2f,0,.23f,.077f,.053f,8);c.Turn(ember,0,.03f,0,.12f,.057f,.003f,8);c.Finish();
            Lamp(glow,"FFAE60",0,.02f,0,6,4);glow.gameObject.SetActive(lit);
            return glow;
        }
        // Hand-stretched paper and bamboo lantern. A warm core light grades into cinnabar at the caps.
        static void Chochin(Joinery m,float x,float y,float z,float s)
        {
            float Radius(float u)=>s*(.136f+.099f*Pow(Max(0,Sin(PI*u)),.57f));
            float Base(float u)=>y+s*(u-.5f)*.68f;
            const int count=14;
            for(int i=0;i<count;i++)
            {
                float u=i/(float)count;
                m.Turn(i<2||i>11?emberSilk:i>=5&&i<=8?fire:ember,x,Base(u),z,.68f*s/count,Radius(u),Radius(u+1f/count),14,false);
                if(i>0)m.Turn(timber,x,Base(u),z,.006f*s,Radius(u)+s*.004f,-1,14,false);
            }
            m.Turn(charred,x,Base(1),z,.088f*s,.143f*s,-1,16);
            m.Turn(charred,x,Base(0)-.068f*s,z,.07f*s,.144f*s);
            m.Turn(bronze,x,Base(0)-.038f*s,z,.015f*s,.15f*s);
            m.Turn(bronze,x,Base(0)-.122f*s,z,.07f*s,.03f*s);
            m.Turn(silk,x,Base(0)-.29f*s,z,.19f*s,.047f*s,.018f*s);
        }
        static void Rope(Joinery m,Vector3 start,Vector3 end,float drop,float thickness,bool shide)
        {
            Vector3 Point(float u)=>Vector3.Lerp(start,end,u)-Vector3.up*(4*drop*u*(1-u));
            int n=shide?40:16;
            Vector3 prev=start;
            for(int i=1;i<=n;i++)
            {
                var p=Point((float)i/n);
                m.Shaft(shide&&i%3==0?oak:hemp,prev,p,thickness,8,thickness*1.075f,false);
                prev=p;
            }
            if(!shide)return;
            for(int i=1;i<8;i++)
            {
                Vector3 p=Point(i/8f);
                if(i%2==0)
                {
                    m.Turn(hemp,p.x,p.y-.315f,p.z,.305f,.062f,.028f,8);
                    m.Turn(bronze,p.x,p.y-.15f,p.z,.044f,.055f,.05f,8);
                }
                else
                {
                    Vector3 wide=Vector3.right*.088f;
                    for(int k=0;k<5;k++)
                    {
                        var q=p+V(k%2==0?.085f:-.103f,-.112f,.018f);
                        m.Quad(washi,p-wide,p+wide,q+wide,q-wide,true);
                        p=q;
                    }
                }
            }
        }
        static void Crest(Joinery m,float x,float y,float z,float radius)
        {
            for(int i=0;i<8;i++)
            {
                float a=PI*i/4f;
                m.Block(bronze,x+.66f*radius*Sin(a),y+.66f*radius*Cos(a),z,radius*.25f,radius*.65f,.022f,0,-45*i);
            }
            m.Shaft(bronze,V(x,y,z-.015f),V(x,y,z+.015f),radius*.24f,12);
        }
        void Gate(float z,float scale)
        {
            var t=Group("Torii • limiar de Kurohana",root,0,0,z);
            t.localScale=Vector3.one*scale;
            var m=new Joinery(t);
            for(int side=-1;side<=1;side+=2)
            {
                float x=2.72f*side;
                m.Turn(rock,x,-.1f,0,.31f,.54f,.47f,8);
                m.Turn(iron,x,.21f,0,.15f,.4f,.35f,20);
                m.Turn(iron,x,.36f,0,.71f,.317f,.295f,20);
                m.Turn(bronze,x,.54f,0,.042f,.333f,-1,20);
                m.Turn(bronze,x,1.035f,0,.047f,.318f,-1,20);
                m.Shaft(lacquer,V(x,1.05f,0),V(x*.95f,4.37f,0),.28f,24,.238f);
                m.Solid(x*.978f,2.1f,0,.58f,4.4f,.58f);
                for(int i=0;i<4;i++)
                    m.Turn(i==0?bronze:iron,x*.95f,4.01f+.084f*i,0,.084f,.263f+.056f*i,-1,20);
                m.Block(lacquer,x*.95f,4.355f,0,1.05f,.17f,.78f);
                m.Block(charred,side*2.98f,3.76f,0,.11f,.46f,.285f,0,4*side);
                for(int i=0;i<2;i++)
                {
                    float b=side*(1.97f-i*.599f),h=i==0?2.9f:3.12f;
                    m.Turn(iron,b,h+.39f,-.32f,3.65f-h-.39f,.013f,-1,6);
                    m.Block(iron,b,3.69f,-.2f,.04f,.04f,.34f);
                    Chochin(m,b,h,-.32f,i==0?1.07f:.72f);
                }
                fixtures.Add(Lamp(t,"FF963F",side*1.8f,2.6f,-.58f,5.4f,3.4f));
            }
            m.Block(lacquer,0,3.75f,0,7.02f,.26f,.24f);
            m.Block(charred,0,3.61f,0,6.99f,.055f,.25f);
            // Swept roof, stacked lacquer and bronze fascia.
            for(int i=0;i<20;i++)
            {
                float a=(i-10)*.432f,b=a+.432f;
                float Rise(float u)=>4.48f+Pow(Abs(u)/4.32f,4)*.55f;
                Vector3 p=V(a,Rise(a),0),q=V(b,Rise(b),0);
                m.Lath(lacquer,p,q,.58f,.26f);
                m.Lath(bronze,p+Vector3.up*.145f,q+Vector3.up*.145f,.65f,.035f);
                m.Lath(iron,p+Vector3.up*.25f,q+Vector3.up*.25f,.83f,.18f);
            }
            m.Block(bronze,0,4.07f,-.21f,.59f,.92f,.19f);
            m.Block(charred,0,4.07f,-.22f,.52f,.85f,.21f);
            Crest(m,0,4.07f,-.34f,.225f);
            Rope(m,V(-2.71f,3.55f,.24f),V(2.71f,3.55f,.24f),.36f,.057f,true);
            m.Finish();
        }
    }
}
