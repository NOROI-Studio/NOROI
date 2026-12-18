using UnityEngine;
using static Noroi.Shapes;
using static UnityEngine.Mathf;

namespace Noroi
{
    public sealed partial class Architecture
    {
        void House(int i)
        {
            bool west=i<3;
            int row=i%3;
            bool rotten=i==0||i==4;
            float side=west?-1:1;
            float x=(rotten?10f:R(9.35f,10.51f))*side,z=10+8*row+(rotten?0:R(-.47f,.45f));
            Transform house=Group(i==0?"Casa de costura":i==2?"Residência do prefeito":"Minka "+i,root,x,0,z);
            house.localRotation=Quaternion.Euler(0,-90*side+(rotten?0:R(-6.5f,6.5f)),0);
            var m=new Joinery(house);
            float h=i==2?4.34f:i==1?3.1f:R(3.34f,3.72f);
            float w=rotten?3:R(2.75f,3.06f);
            Floor(m,house,w,rotten?(west?0:1):-1);
            m.Solid(0,h*.5f,-3,w*2,h,.16f);
            m.Solid(0,h+.25f,0,2*w,.28f,6);
            // Sawn cedar back wall and a deep oblique lintel.
            for(int j=0;j<17;j++)
                m.Block(j%4==0?timber:oak,(j-8)*w/8.5f,h*.5f,-3,2*w/17-.009f,h,.1f);
            for(int j=0;j<3;j++)m.Block(charred,0,.64f+j*1.2f,-2.91f,w*2,.093f,.085f);
            m.Block(charred,0,h,0,w*2,.12f,6);
            m.Block(timber,0,h-.32f,0,2*w,.23f,.19f);
            for(int k=-1;k<=1;k+=2)
            {
                m.Solid(k*w,h*.5f,0,.19f,h,6);
                m.Solid(k*(w+1)*.5f,h*.5f,3,w-1,h,.19f);
                Side(m,k*w,h,i);
                facade(m,k,w,h,i);
                for(int j=0;j<3;j++)
                {
                    m.Block(timber,k*w,h/2,j*3-3,.235f,h+.1f,.23f);
                    m.Block(charred,k*w,.55f,j*3-3,.275f,.73f,.28f);
                    m.Block(iron,k*w,.88f,j*3-3,.285f,.079f,.29f);
                }
                // Wrapped knee braces and the engawa outside the screens.
                m.Block(charred,k*(w-.08f),h*.5f,3.58f,.14f,h,.14f);
                m.Lath(timber,V(k*(w-.08f),h-.75f,3.58f),V(k*(w-.72f),h-.14f,3.58f),.11f,.12f);
                m.Block(rock,k*(w-.08f),.18f,3.58f,.28f,.42f,.28f);
                if(i!=1)
                {
                    m.Block(charred,k*(w-.65f),.86f,3.71f,1.27f,.087f,.088f);
                    m.Block(timber,k*(w-.65f),.45f,3.71f,1.27f,.055f,.052f);
                    for(int post=0;post<6;post++)
                        m.Block(timber,k*(w-.1f-post*.22f),.53f,3.71f,.056f,.63f,.054f);
                    m.Solid(k*(w-.65f),.46f,3.71f,1.27f,.88f,.08f);
                }
            }
            m.Block(timber,0,h-.11f,3.59f,2*w+.61f,.188f,.17f);
            m.Block(timber,0,2.53f,3,2*w,.15f,.25f);
            m.Solid(0,(h+2.55f)/2,3,2,h-2.55f,.22f);
            m.Block(charred,0,(h+2.55f)/2,3,1.94f,h-2.55f,.15f);
            m.Block(oak,0,2.81f,3.18f,1.12f,.4f,.09f,0,i==1?7:0);
            Crest(m,0,2.81f,3.24f,.16f);
            // Thread-calligraphy weathered shop sign.
            for(int j=0;j<4;j++)m.Block(charred,(j<2?-1:1)*.34f,2.72f+.12f*(j%2),3.231f,.19f,.027f,.02f,0,8);
            float hanger=west?1.34f:-1.34f;
            if(i!=1)
            {
                m.Turn(charred,hanger,2.61f,3.54f,h-2.61f,.012f,-1,6);
                Chochin(m,hanger,2.24f,3.54f,.92f);
                fixtures.Add(Lamp(house,"FF994B",hanger,2.02f,3.89f,4.9f,3.15f));
            }
            else
            {
                m.Lath(oak,V(-1.2f,.1f,3.4f),V(-2.9f,2.62f,3.35f),.14f,.14f);
                m.Lath(timber,V(1.35f,.11f,3.8f),V(2.8f,1.8f,3.3f),.15f,.09f);
            }
            if(i==2) Balcony(m,w);
            if(i==0) SewingRoom(m,house);
            else Interior(m,i);
            m.Finish();
            Roof(house,w,h,i);
        }
        void Floor(Joinery m,Transform t,float w,int trigger)
        {
            // 23 cm step, below the CharacterController's 35 cm step offset even after the floor collapses.
            m.Solid(0,.085f,-1,w*2,.29f,4);
            m.Solid(0,.085f,3.365f,w*2,.29f,.73f);
            for(int p=0;p<13;p++)
            {
                m.Block(p%3==1?timber:oak,0,.164f,-3+(p+.5f)*(4f/13),w*2,.13f,4f/13-.008f);
            }
            for(int side=-1;side<=1;side+=2)
            {
                m.Solid(side*(1+w)*.5f,.085f,2,w-1,.29f,2);
                for(int j=0;j<7;j++)m.Block(j%4==1?timber:oak,side*(1+w)*.5f,.16f,1+(j+.5f)*2/7,w-1,.14f,2f/7-.009f);
                m.Block(timber,w*side,.04f,.32f,.13f,.28f,6.77f);
            }
            for(int j=0;j<3;j++)m.Block(j%2==0?oak:timber,0,.129f,3.12f+j*.24f,w*2,.2f,.234f);
            m.Block(rock,0,.042f,3.95f,2.48f,.136f,.45f);
            m.Solid(0,.042f,3.95f,2.48f,.136f,.45f);
            var patch=m;
            if(trigger>=0)
            {
                boards[trigger]=Group("Assoalho apodrecido",t);
                patch=new Joinery(boards[trigger]);
                for(int j=0;j<6;j++)
                {
                    float x=-.82f+j*.33f,z=R(1.13f,2.62f);
                    patch.Lath(charred,V(x,.235f,z),V(x+.12f,.235f,z+.16f),.01f,.005f);
                    patch.Lath(charred,V(x+.12f,.235f,z+.16f),V(x+.08f,.235f,z+.3f),.012f,.005f);
                }
            }
            patch.Solid(0,.085f,2,2,.29f,2);
            for(int j=0;j<7;j++)patch.Block(j%2==0?timber:oak,0,.16f,1+(j+.5f)*2/7,2,.14f,2f/7-.012f);
            if(trigger>=0)patch.Finish();
        }
        static void Balcony(Joinery m,float w)
        {
            m.Block(timber,0,3.12f,3.38f,w*2,.18f,.72f);
            m.Block(lacquer,0,3.82f,3.7f,w*2,.07f,.1f);
            for(int i=0;i<=24;i++)m.Block(i%4==0?lacquer:oak,(i-12)*w/12,3.52f,3.7f,i%4==0?.089f:.041f,.63f,.056f);
            for(int i=0;i<4;i++)
            {
                m.Block(washi,(i-1.5f)*1.32f,3.67f,3.18f,1.2f,.88f,.018f);
                for(int j=0;j<4;j++)m.Block(timber,(i-1.5f)*1.32f+(j-1.5f)*.24f,3.67f,3.21f,.032f,.89f,.022f);
            }
        }
        static void Side(Joinery m,float x,float h,int i)
        {
            float s=Sign(x);
            Material paper=(i==0||i==2||i==5)?Mat("8B5029",true,"paper"):Mat("928473",false,"paper");
            for(int j=0;j<15;j++)
            {
                float z=(j-7)*.4f;
                m.Block(j%4==1?timber:oak,x,.62f,z,.135f,1.22f,.39f);
                m.Block(j%3==1?oak:timber,x,(h+2.38f)*.5f,z,.124f,h-2.38f,.393f);
                m.Block(j==1||j==13||j==14||j==0?timber:paper,x,1.8f,z,.111f,1.18f,.393f);
                m.Block(charred,x+s*.09f,1.8f,z,.074f,1.19f,.041f);
                m.Block(timber,x-s*.09f,1.8f,z,.067f,1.2f,.041f);
                if(i==1&&j<5)m.Block(timber,x+s*.13f,1.7f,z,.04f,1.14f,.344f);
            }
            for(int j=0;j<5;j++)m.Block(charred,x,1.22f+j*.29f,0,.255f,j==0||j==4?.085f:.026f,6);
            m.Block(charred,x,.27f,0,.26f,.23f,6);
            m.Block(timber,x,h,0,.3f,.22f,6.15f);
            // Coarse exterior shutters and pegged awning.
            for(int j=0;j<10;j++)m.Block(j%3==0?timber:charred,x+s*.44f,2.62f,(j-4.5f)*.527f,.9f,.08f,.52f,0,-10*s);
            for(int j=0;j<4;j++)
                m.Lath(oak,V(x,2.25f,j*1.54f-2.31f),V(x+s*.59f,2.54f,j*1.54f-2.31f),.066f,.08f);
            for(int j=0;j<3;j++)
            {
                m.Block(charred,x+s*.12f,1.84f,j*2-2,.135f,3.11f,.13f);
                m.Block(iron,x+s*.12f,.71f,j*2-2,.151f,.088f,.14f);
            }
        }
        static void facade(Joinery m,int sign,float width,float h,int i)
        {
            float x=sign*(width+1)*.5f,w=width-1;
            m.Block(timber,x,.44f,3,w,.88f,.16f);
            m.Block(timber,x,(h+2.53f)/2,3,w,h-2.53f,.13f);
            for(int j=0;j<8;j++)
            {
                float xx=x+w*(j-3.5f)/8;
                Material p=i==1&&j%2==1?charred:i==0?Mat("9A572D",true,"paper"):washi;
                m.Block(p,xx,1.68f,3,w/8,1.63f,.048f);
                m.Block(timber,xx,1.68f,3,.025f,1.63f,.143f);
            }
            for(int j=0;j<=6;j++)m.Block(charred,x,.84f+j*.28f,3,w,j==0?.11f:.026f,.154f);
            m.Block(charred,sign,.5f*h,3,.154f,h,.264f);
            for(int q=0;q<2;q++)
            {
                float y=R(1.34f,2.1f),angle=R(-12,12);
                m.Block(washi,sign,y,3.14f,.11f,.34f,.01f,0,angle);
                for(int k=0;k<4;k++)m.Block(silk,sign,y+(k-1.5f)*.061f,3.146f,.052f,.032f,.01f,0,angle+R(-25,25));
            }
        }

        void Roof(Transform house,float w,float h,int index)
        {
            var m=new Joinery(Group("Kawara • beirais curvos",house));
            float half=w+.73f,depth=4.07f,rise=index==2?2.12f:index==1?1.25f:1.67f;
            Vector3 Surface(float a,float b)
            {
                float d=Abs(b);
                return V(a*half,h+.11f+rise*Pow(1-d,1.52f)+.34f*Pow(Abs(a),5)*(.36f+.64f*d),depth*b);
            }
            for(int s=-1;s<=1;s+=2)
            {
                // Gable infill projects below the sweeping ceramic courses.
                for(int j=0;j<22;j++)
                {
                    float z=(j-10.5f)*.27f;
                    float depthOfPlank=Surface(w/half,z/depth).y-h;
                    m.Block(j%3==1?oak:timber,w*s,h+depthOfPlank*.5f,z,.135f,depthOfPlank+.12f,.266f);
                }
                m.Block(charred,s*(w+.08f),h+.5f*rise,0,.176f,rise+.21f,.168f);
                m.Block(oak,s*(w+.1f),h+.52f,0,.139f,.166f,3.51f);
                for(int row=0;row<10;row++)
                {
                    float a=row*.1f*s,b=(row+1)*.1f*s;
                    for(int x=-5;x<5;x++)
                    {
                        float l=x*.2f,r=l+.2f;
                        Vector3 p=Surface(l,a),q=Surface(r,a),u=Surface(r,b),v=Surface(l,b);
                        bool hole=index==1 && x>=0 && x<2 && row>=4 && row<9 && s>0;
                        if(!hole)
                        {
                            m.Quad((row+x)%6==0?ridge:tile,p,q,u,v,true);
                            m.Lath(tile,v,u,.063f,.072f);
                        }
                        if(row==9)m.Lath(charred,v-Vector3.up*.126f,u-Vector3.up*.126f,.18f,.21f);
                    }
                    for(int x=-13;x<=13;x++)
                    {
                        float k=x/13f;
                        if(index==1 && x>0 && x<5 && row>=4 && row<9 && s>0)continue;
                        Vector3 p=Surface(k,a)+Vector3.up*.035f,q=Surface(k,b)+Vector3.up*.035f;
                        m.Shaft(x%4==0?tile:ridge,p,q,.069f,6,-1,row==9);
                        if(row==9)
                        {
                            m.Shaft(iron,q,q+Vector3.forward*s*.06f,.091f,8);
                            m.Lath(oak,p-Vector3.up*.21f,q-Vector3.up*.21f,.086f,.086f);
                        }
                        if(Abs(x)==13)
                        {
                            m.Lath(oak,p-Vector3.up*.23f,q-Vector3.up*.23f,.14f,.32f);
                            m.Lath(charred,p-Vector3.up*.085f,q-Vector3.up*.085f,.17f,.124f);
                            m.Shaft(tile,p,q,.114f,8);
                        }
                    }
                }
            }
            for(int j=-5;j<5;j++)
            {
                var a=Surface(j*.2f,0);var b=Surface((j+1)*.2f,0);
                m.Lath(charred,a+Vector3.up*.14f,b+Vector3.up*.14f,.37f,.29f);
                m.Shaft(ridge,a+Vector3.up*.31f,b+Vector3.up*.31f,.121f,10);
            }
            for(int s=-1;s<=1;s+=2)
            {
                var p=Surface(s,0);
                m.Shaft(iron,p,p+V(.19f*s,.67f,0),.28f,8,.095f);
                m.Shaft(bronze,p+V(0,.18f,0),p+V(.32f*s,.18f,0),.103f,12);
            }
            for(int j=0;j<62;j++)
            {
                var p=Surface(R(-1,1),R(-1,1));
                if(index!=1)m.Turn(Mat("525B37",false,"stone"),p.x,p.y-.04f,p.z,.136f,R(.088f,.24f),.05f,7);
            }
            m.Finish();
        }
    }
}
