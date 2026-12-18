using UnityEngine;
using static Noroi.Shapes;
using static UnityEngine.Mathf;

namespace Noroi
{
    public sealed partial class Architecture
    {
        static void Jar(Joinery m,float x,float y,float z,float s,Material glaze)
        {
            m.Turn(glaze,x,y,z,.37f*s,.18f*s,.31f*s,14,false);
            m.Turn(glaze,x,y+.37f*s,z,.15f*s,.31f*s,.255f*s,14,false);
            m.Turn(glaze,x,y+.52f*s,z,.08f*s,.255f*s,.14f*s,14,false);
            m.Turn(glaze,x,y+.6f*s,z,.12f*s,.14f*s,.125f*s,14,false);
            m.Turn(bronze,x,y+.69f*s,z,.046f*s,.15f*s,-1,14);
            m.Turn(charred,x,y+.736f*s,z,.001f,.12f*s,-1,14);
            for(int j=0;j<3;j++)m.Turn(hemp,x,y+s*(.175f+j*.049f),z,.022f*s,(.25f+j*.017f)*s,-1,14,false);
        }
        static void Table(Joinery m,float x,float z)
        {
            for(int side=-1;side<=1;side+=2)
            {
                m.Block(timber,x,.574f,z+.91f*side,.72f,.68f,.09f);
                m.Block(oak,x,.976f,z+.511f*side,.9f,.096f,.502f);
            }
            m.Block(oak,x,.976f,z,.9f,.096f,.514f);
            m.Block(oak,x,.973f,z-1.012f,.9f,.096f,.493f);
            m.Block(oak,x,.973f,z+1.012f,.9f,.096f,.493f);
            m.Solid(x,.623f,z,.9f,.82f,2.52f);
        }
        static void Interior(Joinery m,int index)
        {
            Table(m,2,-.78f);
            // Storage chests, paired sandals on the porch, low writing desk with a half-finished letter.
            for(int j=0;j<3;j++)
            {
                m.Block(j==0?timber:oak,-1.82f,.405f+j*.346f,-2.39f,1.46f,.332f,.69f);
                m.Block(iron,-1.82f,.405f+j*.346f,-2.04f,.27f,.024f,.049f);
                m.Block(bronze,-1.82f,.405f+j*.346f,-2.022f,.066f,.078f,.033f);
            }
            Jar(m,-1.75f,1.28f,-2.35f,.68f,index%2==1?ridge:silk);
            Jar(m,-2.33f,.23f,-1,.96f,iron);
            for(int k=0;k<4;k++)
            {
                m.Block(washi,1.91f,1.033f+k*.009f,-.5f-k*.08f,.42f,.003f,.63f,R(-17,13));
                m.Shaft(k==2?timber:washi,V(1.85f,1.085f,-1.36f-.105f*k),V(2.23f,1.085f,-1.36f-.105f*k),.047f,10);
            }
            if(index==2)
            {
                Chochin(m,1.95f,1.69f,.09f,.86f);
                m.Turn(charred,1.95f,1.02f,.09f,.37f,.06f);
            }
            for(int k=0;k<2;k++)
            {
                float x=1.34f+.185f*k;
                m.Block(oak,x,.255f,3.28f,.12f,.04f,.28f,7*k);
                m.Lath(silk,V(x-.05f,.28f,3.24f),V(x,.319f,3.35f),.023f,.019f);
                m.Lath(silk,V(x+.05f,.28f,3.24f),V(x,.319f,3.35f),.023f,.019f);
            }
        }
        void HangingRobe(Transform room,float x,float y,float z,Material cloth)
        {
            var t=Group("Kimono abandonado",room,x,y,z);
            cloths.Add(t);
            var m=new Joinery(t);
            m.Shaft(timber,V(-.78f,0,0),V(.78f,0,0),.022f,8);
            for(int j=-9;j<9;j++)
            {
                float Edge(int k)=>Abs(k)<=4?1.73f:1.02f;
                Vector3 P(int k,float v)=>V(k*.075f*(1+.14f*v),-Edge(k)*v,.053f*Sin(k*1.83f+v)+.09f*v*v);
                for(int k=0;k<5;k++)
                {
                    if((j==-7||j==2)&&k==4)continue;
                    float a=k*.2f,b=(k+1)*.2f;
                    m.Quad(k==3&&Abs(j)>4?hemp:cloth,P(j,a),P(j+1,a),P(j+1,b),P(j,b),true);
                }
            }
            m.Lath(hemp,V(-.21f,0,.093f),V(.17f,-.67f,.092f),.044f,.036f);
            m.Lath(hemp,V(.21f,0,.093f),V(-.17f,-.67f,.092f),.044f,.036f);
            m.Block(hemp,0,-.676f,.079f,.71f,.127f,.13f);
            m.Finish();
        }
        static void Toy(Joinery m,float x,float y,float z,float s)
        {
            m.Turn(silk,x,y,z,.23f*s,.141f*s,.076f*s);
            m.Turn(hemp,x,y+.103f*s,z,.042f*s,.122f*s,.113f*s);
            m.Turn(iron,x,y+.204f*s,z,.164f*s,.132f*s,.111f*s);
            m.Turn(washi,x,y+.22f*s,z+.048f*s,.067f*s,.052f*s,.105f*s);
            m.Turn(washi,x,y+.287f*s,z+.048f*s,.071f*s,.105f*s,.092f*s);
            m.Turn(charred,x,y+.351f*s,z+.024f*s,.06f*s,.132f*s,.098f*s);
            m.Turn(charred,x,y+.411f*s,z+.024f*s,.033f*s,.098f*s,.02f*s);
            for(int j=-1;j<=1;j+=2)
            {
                m.Shaft(silk,V(x+j*.095f*s,y+.179f*s,z),V(x+j*.16f*s,y+.07f*s,z+.11f*s),.041f*s,6,.061f*s);
                m.Block(charred,x+.042f*s*j,y+.31f*s,z+.144f*s,.032f*s,.019f*s,.018f*s);
            }
            for(int j=-2;j<3;j++)m.Block(blood,x+.021f*s*j,y+.272f*s,z+.146f*s,.009f*s,.031f*s,.015f*s,0,-18);
        }
        void SewingRoom(Joinery m,Transform room)
        {
            Table(m,-1.86f,-.42f);
            for(int j=0;j<8;j++)
            {
                float x=R(-2.13f,-1.67f),z=-1.36f+j*.21f;
                m.Turn(timber,x,1.025f,z,.22f,.042f,-1,10);
                m.Turn(j%3==0?washi:silk,x,1.049f,z,.144f,.069f,-1,12);
                m.Turn(oak,x,1.197f,z,.022f,.08f,-1,10);
                m.Turn(oak,x,1.029f,z,.022f,.08f,-1,10);
                if(j%2==0)m.Shaft(bronze,V(x,1.24f,z),V(x+.08f,1.423f,z+.021f),.005f,6,.001f);
            }
            m.Block(silk,-1.85f,1.033f,.541f,.93f,.02f,.359f);
            m.Block(silk,-1.381f,.764f,.541f,.026f,.55f,.359f);
            m.Block(hemp,-1.36f,.55f,.541f,.022f,.031f,.358f);
            // Hung garments leave an open central line of sight to the looking glass.
            m.Lath(oak,V(-2.91f,2.74f,-1.82f),V(2.91f,2.74f,-1.82f),.11f,.09f);
            for(int i=-1;i<=1;i+=2)
            {
                m.Turn(hemp,1.49f*i,2.41f,-1.82f,.34f,.014f);
                HangingRobe(room,1.49f*i,2.41f,-1.82f,i==1?blood:washi);
                m.Block(timber,i*.78f,1.61f,-2.68f,.082f,2.48f,.18f);
                m.Block(bronze,i*.72f,1.61f,-2.56f,.03f,2.38f,.02f);
                m.Block(bronze,0,1.58f+i*1.18f,-2.56f,1.47f,.036f,.024f);
                m.Block(timber,0,1.58f+i*1.236f,-2.66f,1.77f,.102f,.18f);
            }
            var mirror=Group("Espelho dos esquecidos",room,0,1.58f,-2.588f);
            var glass=new Joinery(mirror);
            var shader=Resources.Load<Shader>("KurohanaMirror");
            glass.Panel(shader?new Material(shader):iron,Vector3.zero,Vector3.right*.72f,Vector3.up*1.19f);
            glass.Finish();
            // Shelving and the three dolls. Only one turns to watch the player enter.
            for(int i=0;i<4;i++)
            {
                m.Block(timber,2.48f,.47f+.61f*i,.1f,.78f,.072f,2.91f);
                m.Block(oak,2.65f,1.29f,-1.2f+i*.874f,.127f,2.2f,.101f);
            }
            m.Solid(2.48f,1.31f,.1f,.8f,2.2f,2.91f);
            Toy(m,2.32f,.512f,.91f,1.15f); Toy(m,2.32f,1.727f,-.24f,1.12f);
            doll=Group("A testemunha",room,2.31f,1.126f,.36f);
            var dm=new Joinery(doll);Toy(dm,0,0,0,1.18f);dm.Finish();
            Jar(m,2.33f,.512f,-.18f,.7f,rock);
            for(int j=0;j<16;j++)
            {
                float k=R(-1.32f,-.47f);
                m.Turn(blood,k,.232f,-.83f+R(-.41f,.41f),.004f,R(.025f,.171f),-1,7);
            }
            for(int j=0;j<7;j++)m.Lath(charred,V(-.8f+j*.05f,.235f,.03f),V(-1+j*.05f,.235f,R(.36f,.76f)),.009f,.006f);
            Chochin(m,-1.39f,2.19f,.72f,.81f);
            m.Turn(iron,-1.39f,2.52f,.72f,.89f,.012f);
            candle=Lamp(room,"FF8345",-1.32f,1.83f,.83f,5.3f,4.8f); fixtures.Add(candle);
            threads=Group("Fios de Fusuma",room,0,1.5f,0);
            var lines=new Joinery(threads);
            for(int j=0;j<19;j++)
            {
                float sign=j%2==0?-1:1;
                Vector3 a=V(sign*2.61f,R(-1,1.57f),R(-2.41f,1.9f));
                Vector3 b=V(-sign*1.59f,R(.51f,1.63f),R(-1.26f,2.18f));
                Vector3 c=Vector3.Lerp(a,b,.58f)-Vector3.up*R(.04f,.23f);
                var color=j%3==0?silk:Mat("AB1C1E",true,"cloth");
                lines.Shaft(color,a,c,.0052f,4);lines.Shaft(color,c,b,.0052f,4);
            }
            lines.Finish();
        }
        void Well()
        {
            var t=Group("Poço dos votos",root,4,0,23);
            var m=new Joinery(t);
            for(int i=0;i<16;i++)
            {
                for(int j=0;j<4;j++)
                {
                    float a=(i+j*.5f)*PI/8;
                    m.Block((i+j)%4==1?ridge:rock,Cos(a),.081f+j*.211f,Sin(a),.36f,.208f,.38f,-a*Rad2Deg);
                }
            }
            m.Solid(0,.4f,0,1.98f,.85f,1.98f);
            m.Turn(iron,0,.14f,0,.025f,1.05f);
            for(int s=-1;s<=1;s+=2)
            {
                m.Block(timber,s*1.18f,1.25f,0,.132f,2.72f,.145f);
                m.Lath(timber,V(s*1.18f,1.7f,0),V(s*.61f,2.43f,0),.12f,.129f);
                for(int j=0;j<14;j++)
                {
                    m.Lath(j%3==0?oak:timber,V(-1.55f+j*.238f,2.79f,0),V(-1.55f+j*.238f,2.21f,1.43f*s),.231f,.084f);
                }
            }
            m.Block(charred,0,2.53f,0,3.14f,.17f,.21f);
            m.Shaft(oak,V(-1.61f,1.94f,0),V(1.39f,1.94f,0),.074f,12);
            m.Shaft(hemp,V(-.19f,1.94f,0),V(.25f,1.94f,0),.132f,12);
            m.Turn(hemp,.11f,.62f,0,1.26f,.013f);
            Jar(m,.11f,.32f,0,.6f,oak);
            Rope(m,V(-1.17f,2.31f,.162f),V(1.17f,2.31f,.162f),.153f,.026f,true);
            m.Finish();
        }
        void Arena()
        {
            Transform yard=Group("Pátio do fio vermelho",root,0,0,41);
            var m=new Joinery(yard);
            curse=Group("Costura do Véu",yard);
            var c=new Joinery(curse);
            for(int i=0;i<20;i++)
            {
                float a=PI*2*i/20;
                float x=10.8f*Sin(a),z=8.34f*Cos(a);
                if(z< -5.1f||z>6.5f)continue;
                m.Block(charred,x,2.21f,z,.277f,4.62f,.285f);
                m.Turn(rock,x,.08f,z,.57f,.393f,.25f,8);
                m.Block(lacquer,x,3.96f,z,1.85f,.127f,.154f);
                m.Block(bronze,x,4.17f,z,.338f,.09f,.35f);
                m.Solid(x,2.2f,z,.38f,4.4f,.38f);
                HangingRobe(yard,x,3.9f,z, i%2==0?washi:silk);
                for(int k=0;k<4;k++)
                {
                    var p=V(x,R(3.3f,4.57f),z);var q=V(-x,R(3.32f,4.5f),R(-5.4f,6.4f));
                    var u=(p+q)*.5f-Vector3.up*R(.071f,.45f);
                    Material r=k==1?Mat("A72D27",true,"cloth"):silk;
                    c.Shaft(r,p,u,.016f,5);c.Shaft(r,u,q,.016f,5);
                }
                for(int k=0;k<8;k++)
                {
                    var p=V(x,R(.1f,2),z);
                    var q=V(x*R(.38f,.7f),.08f,z+R(-2,2));
                    var h=V(x*.82f,R(.04f,.31f),(q.z+z)*.5f);
                    c.Shaft(blood,p,h,.12f,7,.078f);
                    c.Shaft(blood,h,q,.078f,7,.009f);
                }
            }
            // Altar beyond the fighting ground.
            for(int r=0;r<3;r++)
            {
                m.Block(rock,0,.078f+.15f*r,7.43f+.19f*r,5.56f-.4f*r,.149f,2.21f-.35f*r);
                m.Solid(0,.078f+.15f*r,7.43f+.19f*r,5.56f-.4f*r,.149f,2.21f-.35f*r);
            }
            m.Block(timber,0,1.53f,8.01f,3.57f,2.24f,.51f);
            m.Solid(0,1.53f,8.01f,3.57f,2.24f,.51f);
            m.Block(lacquer,0,2.63f,8,4.2f,.217f,1.02f);
            for(int s=-1;s<=1;s+=2)
            {
                m.Block(lacquer,s*1.71f,1.54f,7.63f,.28f,2.28f,.27f);
                m.Lath(lacquer,V(0,4.21f,7.11f),V(s*2.4f,2.79f,7.11f),.22f,.175f);
                for(int j=-5;j<=5;j++)m.Lath(tile,V(0,4.26f,8.17f+j*.231f),V(s*2.54f,2.83f,8.17f+j*.231f),.229f,.139f);
                m.Shaft(ridge,V(0,4.32f,6.85f),V(0,4.32f,9.41f),.111f);
                Chochin(m,s*1.29f,1.93f,7.24f,1);
                fixtures.Add(Lamp(yard,"FF884F",s*1.29f,1.78f,6.87f,5,4));
                Jar(m,s*2.06f,.3f,7.28f,.83f,bronze);
            }
            Rope(m,V(-1.71f,2.52f,7.45f),V(1.71f,2.52f,7.45f),.26f,.07f,true);
            Crest(m,0,1.34f,7.738f,.39f);
            m.Finish();c.Finish();
        }
    }
}
