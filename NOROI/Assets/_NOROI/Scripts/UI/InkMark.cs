using UnityEngine;
using UnityEngine.UI;

namespace Noroi {
/// <summary>Original linework for the Portadores. Coordinates use a 100 × 100 design grid.</summary>
public sealed class InkMark : MaskableGraphic {
    public enum Glyph { Shade, Veil, Mist, Sun, Crest, Rhombus, Seal, Leaf, Gate, Wings, Blade, Knot,
                        Eye, Enso, Ring, Stroke, Dot, Needle, Kimono, Letter, Doll, Comb, Drawing, Thread, Fray }
    public Glyph glyph;
    float value=1;
    public float Fill {
        set { float n=Mathf.Clamp01(value);if(Mathf.Abs(n-this.value)>.001f || n==0 && n!=this.value){this.value=n;SetVerticesDirty();} }
    }
    VertexHelper buffer;
    Rect bounds;
    int V(float x,float y,float opacity=1) {
        Color ink=color;ink.a*=opacity;
        buffer.AddVert(new Vector3(bounds.xMin+x*.01f*bounds.width,bounds.yMax-y*.01f*bounds.height,0),ink,Vector2.zero);
        return buffer.currentVertCount-1;
    }
    void Quad(int i) {
        buffer.AddTriangle(i,i+1,i+2);
        buffer.AddTriangle(i,i+2,i+3);
    }
    void Grad(float a,float b,float c,float d,float left=0,float right=100) {
        int v=V(left,0,a);V(right,0,b);V(right,100,c);V(left,100,d);Quad(v);
    }
    void Line(float x,float y,float u,float v,float width=3,float opacity=1) {
        var off=new Vector2(v-y,x-u).normalized*(width*.5f);
        int k=V(x+off.x,y+off.y,opacity);
        V(u+off.x,v+off.y,opacity);V(u-off.x,v-off.y,opacity);V(x-off.x,y-off.y,opacity);Quad(k);
    }
    void Gem(float x,float y,float w,float h,float alpha=1){
        int v=V(x,y-h,alpha);V(x+w,y,alpha);V(x,y+h,alpha);V(x-w,y,alpha);Quad(v);
    }
    void Arc(float x,float y,float r,float w=2,float a=0,float b=360,float opacity=1) {
        int steps=Mathf.Max(2,Mathf.CeilToInt(Mathf.Abs(b-a)/7));
        for(int j=0;j<=steps;j++){
            float t=Mathf.Lerp(a,b,j/(float)steps)*Mathf.Deg2Rad;
            float dx=Mathf.Cos(t),dy=Mathf.Sin(t);
            int k=V(x+(r-w*.5f)*dx,y+(r-w*.5f)*dy,opacity);
            V(x+(r+w*.5f)*dx,y+(r+w*.5f)*dy,opacity);
            if(j>0){buffer.AddTriangle(k-2,k-1,k+1);buffer.AddTriangle(k-2,k+1,k);}
        }
    }
    void Flower(int count,float radius,float width) {
        for(int i=0;i<count;i++){
            float t=i*(2*Mathf.PI/count);
            float dx=Mathf.Cos(t),dy=Mathf.Sin(t);
            int v=V(50+dy*7,50-dx*7);
            V(50+dy*radius*.62f+dx*width,50-dx*radius*.62f+dy*width);
            V(50+dy*radius,50-dx*radius);
            V(50+dy*radius*.62f-dx*width,50-dx*radius*.62f-dy*width);
            Quad(v);
        }
        Arc(50,50,4,6);
    }
    protected override void OnPopulateMesh(VertexHelper vh){
        vh.Clear();buffer=vh;bounds=rectTransform.rect;
        switch(glyph){
            case Glyph.Shade: Grad(1,0,0,1);break;
            case Glyph.Veil: Grad(1,1,0,0);break;
            case Glyph.Mist: Grad(0,1,1,0,0,28);Grad(1,1,1,1,28,72);Grad(1,0,0,1,72,100);break;
            case Glyph.Stroke:
                for(int i=0;i<16;i++){
                    float y=i*6.25f;
                    int v=V(i*.25f,y,.85f);V(92+7*Mathf.Cos(i*6.8f),y,0);
                    V(95+4*Mathf.Sin(i*5.8f),y+6.25f,0);V(3*Mathf.Abs(Mathf.Sin(i*17)),y+6.25f,.72f);Quad(v);
                }break;
            case Glyph.Fray:
                for(int i=0;i<16;i++){
                    float y=20+Mathf.Sin(i*4.33f)*14+i*3;
                    Line(0,y,35+(i%8)*1.6f,46+Mathf.Sin(i)*9,.33f+i%3*.17f,.25f+i%4*.1f);
                    Line(100,100-y,65-(i%8)*1.6f,54-Mathf.Sin(i)*9,.33f+i%3*.17f,.25f+i%4*.1f);
                }break;
            case Glyph.Sun:
                for(int i=0;i<146;i++){
                    float y=(i+.5f)/146f*96-48;
                    float r=Mathf.Sqrt(48*48-y*y);
                    float grain=Mathf.Sin(i*15.7f);
                    Line(50-r+grain*1.5f,y+50,50+r+Mathf.Cos(i*13.9f)*1.1f,y+50,.94f,.58f+grain*.23f);
                }
                Arc(50,50,49.3f,.7f,38,217,.45f);break;
            case Glyph.Crest:
                Arc(50,50,45,1.8f);Arc(50,50,41,.9f);
                Flower(8,35,6);break;
            case Glyph.Rhombus:
                Gem(50,50,50,50);break;
            case Glyph.Seal:
                for(int s=-1;s<=1;s+=2){
                    Line(50,2,50+48*s,50,1.8f);
                    Line(50,98,50+48*s,50,1.8f);
                    Line(50,9,50+41*s,50,.95f,.6f);
                    Line(50,91,50+41*s,50,.95f,.6f);
                }break;
            case Glyph.Leaf:
                Line(43,93,55,40,5);
                for(int i=0;i<3;i++){
                    float y=i*19+46;
                    int v=V(49-i*4,y+7);V(23-i*4,y-6);V(17-i*4,y-25);V(41-i*4,y-13);Quad(v);
                    v=V(55-i*4,y+5);V(76-i*4,y+2);V(91-i*4,y-18);V(67-i*4,y-16);Quad(v);
                }
                Gem(55,25,8,21);break;
            case Glyph.Gate:
                Line(9,22,91,22,7);Line(8,22,1,17,5);Line(91,22,98,17,5);
                Line(17,39,83,39,5);Line(50,25,50,38,6);
                Line(30,22,26,84,7);Line(70,22,74,84,7);
                Line(20,83,31,83,6);Line(69,83,80,83,6);break;
            case Glyph.Wings:
                for(int s=-1;s<=1;s+=2){
                    Line(50,79,50+32*s,45,6);Line(50+32*s,45,50+44*s,9,6);
                    Line(50,62,50+21*s,38,5);Line(50+21*s,38,50+23*s,23,4);
                }
                Gem(50,34,7,22);Gem(50,86,4,9);break;
            case Glyph.Blade:
                Line(9,92,34,67,7);Line(15,53,48,86,5);Line(33,65,75,29,8);Line(30,61,69,28,3);
                Line(74,30,90,9,6);Line(69,28,90,9,3);break;
            case Glyph.Knot:
                Flower(6,43,11);break;
            case Glyph.Eye:
                Arc(50,49,17,5);Gem(50,49,5,13);
                for(int s=-1;s<=1;s+=2){
                    Line(6,49,50,49+25*s,4);Line(94,49,50,49+25*s,4);
                    Line(50,49+32*s,50,49+45*s,4);
                }break;
            case Glyph.Enso:
                for(int i=0;i<5;i++)Arc(50+i*.6f,50-i*.3f,41+i*1.65f,1.45f+i*.28f,-68+3*i,238+i*8,.75f);
                break;
            case Glyph.Ring: if(value>0)Arc(50,50,47,4,-90,-90+value*360);break;
            case Glyph.Dot: Arc(50,50,24,48);break;
            case Glyph.Needle:
                Arc(77,22,9,4);Line(72,30,9,92,4);Arc(54,27,23,2,-10,156);break;
            case Glyph.Kimono:
                for(int s=-1;s<=1;s+=2){
                    Line(50+s*10,14,50+43*s,27,6);Line(50+43*s,27,50+43*s,56,6);
                    Line(50+s*10,14,50-s*10,40,5);Line(50+s*16,39,50+23*s,85,6);
                    Line(50,85,50+23*s,85,6);
                }
                Line(33,48,67,48,8);break;
            case Glyph.Letter:
                Line(13,25,87,25,5);Line(13,75,87,75,5);
                for(int s=-1;s<=1;s+=2){
                    Line(50,53,50+37*s,25,4);Line(50+37*s,25,50+37*s,75,4);
                }break;
            case Glyph.Doll:
                Arc(50,25,15,6);Line(18,53,82,53,8);Line(50,41,50,71,13);
                Line(50,68,33,90,8);Line(50,68,67,90,8);break;
            case Glyph.Comb:
                Arc(50,56,34,5,180,360);Line(16,56,84,56,6);for(int j=0;j<9;j++)Line(18+j*8,56,18+j*8,77,4);break;
            case Glyph.Drawing:
                Arc(69,31,11,5);Line(11,73,40,35,5);Line(40,35,71,73,5);Line(54,57,84,48,5);Line(84,48,95,73,5);Line(7,74,96,74,5);break;
            case Glyph.Thread:
                Arc(48,48,31,4);Arc(48,48,25,4);Arc(48,48,19,4);Line(48,79,90,88,4);break;
        }
    }
}
}
