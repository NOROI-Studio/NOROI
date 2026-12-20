using UnityEngine;
using System;
using System.Collections.Generic;
using static UnityEngine.Mathf;
namespace Noroi {
// All shapes share one skinned mesh per LOD. Positions are defined in metres in the rest pose.
internal sealed class CostumeMesh {
    readonly List<Vector3> v=new List<Vector3>();
    readonly List<Vector2> uv=new List<Vector2>();
    readonly List<BoneWeight> bw=new List<BoneWeight>();
    readonly List<Material> materials=new List<Material>();
    readonly List<List<int>> parts=new List<List<int>>();
    readonly List<Vector2Int> seams=new List<Vector2Int>();
    readonly List<Transform> bones;
    List<int> indices;
    public readonly bool low;
    readonly bool fine;
    public CostumeMesh(List<Transform> bones,bool low,bool detailed=false){
        this.bones=bones;this.low=low;
        fine=detailed&&!low&&(!Application.isMobilePlatform||VisualQuality.Level>=2);
    }
    static float Hermite(float a,float b,float c,float d,float t){
        // Limit slopes at extrema so that thin collars and hems never invert.
        float u=(b-a)*(c-b)>0?2*(b-a)*(c-b)/(c-a):0;
        float v=(c-b)*(d-c)>0?2*(c-b)*(d-c)/(d-b):0;
        return Lerp(b,c,t*t*(3-2*t))+t*(1-t)*((1-t)*u-t*v);
    }
    static Vector3[] Curve(Vector3[] src,int steps){
        var pts=new Vector3[(src.Length-1)*steps+1];
        for(int k=0;k<src.Length-1;k++){
           Vector3 a=src[Max(0,k-1)],b=src[k],c=src[k+1],d=src[Min(k+2,src.Length-1)];
           for(int j=0;j<steps;j++){
              float t=j/(float)steps;
              pts[k*steps+j]=new Vector3(Hermite(a.x,b.x,c.x,d.x,t),Hermite(a.y,b.y,c.y,d.y,t),Hermite(a.z,b.z,c.z,d.z,t));
           }
        }
        pts[pts.Length-1]=src[src.Length-1];return pts;
    }
    public void Use(Material m){
        int i=materials.IndexOf(m);
        if(i<0){i=materials.Count;materials.Add(m);parts.Add(new List<int>());}
        indices=parts[i];
    }
    public BoneWeight Pin(Transform a,Transform b=null,float mix=0){
        int i=bones.IndexOf(a);
        return new BoneWeight{boneIndex0=i,boneIndex1=b?bones.IndexOf(b):i,weight0=1-mix,weight1=mix};
    }
    void Vertex(Vector3 p,Vector2 u,BoneWeight b){v.Add(p);uv.Add(u);bw.Add(b);}
    void Quad(int i,int j,bool reverse=false){
        if(reverse){indices.Add(i);indices.Add(j);indices.Add(i+1);indices.Add(j);indices.Add(j+1);indices.Add(i+1);}
        else {indices.Add(i);indices.Add(i+1);indices.Add(j);indices.Add(j);indices.Add(i+1);indices.Add(j+1);}
    }
    // Closed lathe with horizontal cross sections. Each ring can change its centre, shape and attachment.
    public void Loft(Transform bone,Vector3 center,(float y,float a,float b,float z)[] cuts,int n=24,
                     int folds=0,float amplitude=0, Func<float,BoneWeight> skin=null,Func<float,float,float,Vector3> perturb=null,bool portrait=false){
        n=low?Max(7,n/2):fine&&n>=24?Min(160,n*3/2):n;
        if(fine&&cuts.Length>=3&&n>=24&&cuts.Length<40){
           int steps=portrait?3:2;
           var rings=new (float y,float a,float b,float z)[(cuts.Length-1)*steps+1];
           for(int i=0;i<cuts.Length-1;i++){
              var a=cuts[Max(i-1,0)];var b=cuts[i];var c=cuts[i+1];var d=cuts[Min(i+2,cuts.Length-1)];
              for(int j=0;j<steps;j++){
                 float t=j/(float)steps;
                 rings[i*steps+j]=(Lerp(b.y,c.y,t),Hermite(a.a,b.a,c.a,d.a,t),Hermite(a.b,b.b,c.b,d.b,t),Hermite(a.z,b.z,c.z,d.z,t));
              }
           }
           rings[rings.Length-1]=cuts[cuts.Length-1];cuts=rings;
        }
        float maxWidth=0;foreach(var k in cuts)maxWidth=Max(maxWidth,k.a);
        float h=cuts[cuts.Length-1].y-cuts[0].y;
        var weight=Pin(bone);
        for(int row=0;row<cuts.Length;row++){
            int start=v.Count;
            var r=cuts[row];float y=center.y+r.y;
            float t=(r.y-cuts[0].y)/h;
            if(skin!=null)weight=skin(y);
            for(int i=0;i<=n;i++){
                float u=i/(float)n, angle=u*2*PI;
                float m=1+amplitude*(Sin(angle*folds+t*.63f)+.42f*Sin(3*angle-t*4));
                Vector3 p=new Vector3(Sin(angle)*r.a*m,r.y,r.z+Cos(angle)*r.b*m);
                if(perturb!=null)p+=perturb(angle,t,y);
                Vertex(center+p,portrait?new Vector2(u,t):new Vector2(u*Max(.3f,maxWidth*11),t*h*2.8f),weight);
                if(i<n && row>0)Quad(start+i-n-1,start+i);
            }
            seams.Add(new Vector2Int(start,start+n));
        }
    }
    public void Jewel(Transform bone,Vector3 p,float x,float y,float z,int n=10){
        if(fine){
           int rows=n>=14?12:n>=9?7:5;
           var rings=new (float,float,float,float)[rows+1];
           for(int i=0;i<=rows;i++){
              float angle=PI*(i/(float)rows-.5f),r=Max(.001f,Cos(angle));
              rings[i]=(y*Sin(angle),x*r,z*r,0);
           }
           Loft(bone,p,rings,n>=14?23:n+2);return;
        }
        Loft(bone,p,new[]{(-y,.001f,.001f,0f),(-y*.7f,x*.7f,z*.7f,0f),(0f,x,z,0f),(y*.7f,x*.7f,z*.7f,0f),(y,.001f,.001f,0f)},n);
    }
    public void Tube(Transform bone,float radius,params Vector3[] path){
        Tape(bone,path,radius,radius,1,low?3:6);
    }
    // Sweep an ellipse along the tangent, parallel-transporting its local frame.
    public void Tape(Transform bone,Vector3[] path,float width,float thickness,float tip=1,int sides=8,
                     Func<float,BoneWeight> skin=null,Vector3 axis=default){
        if(fine&&path.Length>=3&&path.Length<=24){
           if(path.Length<8)path=Curve(path,width>.008f?4:2);
           else if(width>=.008f)path=Curve(path,2);
           if(width>.007f)sides=Max(sides,12);
        }
        Vector3 u=axis;float length=0;
        var weight=Pin(bone);sides=low?Max(3,sides/2):sides;
        for(int i=0;i<path.Length;i++){
            float t=i/(float)(path.Length-1);
            if(skin!=null)weight=skin(t);
            var d=(path[Min(i+1,path.Length-1)]-path[Max(i-1,0)]).normalized;
            u=Vector3.ProjectOnPlane(u,d);
            if(u.sqrMagnitude<.0001f)u=Vector3.Cross(d,Abs(d.y)>.92f?Vector3.forward:Vector3.up);
            u.Normalize();var w=Vector3.Cross(d,u);
            if(i>0)length+=Vector3.Distance(path[i],path[i-1]);
            float scale=Lerp(1,tip,t*t);int start=v.Count;
            for(int j=0;j<=sides;j++){
                float a=2*PI*j/sides;
                Vertex(path[i]+scale*(u*(width*Cos(a))+w*(thickness*Sin(a))),new Vector2(j/(float)sides,length*3),weight);
                if(j<sides && i>0)Quad(start+j-sides-1,start+j);
            }
            seams.Add(new Vector2Int(start,start+sides));
        }
    }
    // Two-sided cloth with UVs and a blend from a fixed seam to a moving hem.
    public void Panel(Transform a,Transform b,int width,int height,Func<float,float,Vector3> position,float first=0,float last=1){
        width=low?Max(1,width/2):width;height=low?Max(1,height/2):height;
        if(fine&&width>=4&&height>=3){width=width*3/2;height=height*3/2;}
        for(int side=0;side<2;side++)
        for(int i=0;i<=height;i++){
            float y=i/(float)height;var bone=Pin(a,b,Lerp(first,last,y));int start=v.Count;
            for(int j=0;j<=width;j++){
                float x=j/(float)width;
                Vertex(position(x,y),new Vector2(x,y),bone);
                if(i>0 && j<width)Quad(start+j-width-1,start+j,side==1);
            }
        }
    }
    public SkinnedMeshRenderer Apply(Transform root,Transform hips){
        var obj=Shapes.Group(low?"Traje distante":"Traje bordado",root);
        var smr=obj.gameObject.AddComponent<SkinnedMeshRenderer>();
        Mesh mesh=new Mesh{name=obj.name};
        if(v.Count>65534)mesh.indexFormat=UnityEngine.Rendering.IndexFormat.UInt32;
        mesh.SetVertices(v);mesh.SetUVs(0,uv);mesh.boneWeights=bw.ToArray();
        var bind=new Matrix4x4[bones.Count];
        for(int i=0;i<bind.Length;i++)bind[i]=bones[i].worldToLocalMatrix*root.localToWorldMatrix;
        mesh.bindposes=bind;mesh.subMeshCount=parts.Count;
        for(int i=0;i<parts.Count;i++)mesh.SetTriangles(parts[i],i,false);
        mesh.RecalculateBounds();mesh.RecalculateNormals();
        var normals=mesh.normals;
        foreach(var pair in seams)normals[pair.x]=normals[pair.y]=(normals[pair.x]+normals[pair.y]).normalized;
        mesh.normals=normals;mesh.RecalculateTangents();
        smr.bones=bones.ToArray();smr.rootBone=hips;smr.sharedMesh=mesh;
        smr.localBounds=new Bounds(Vector3.zero,new Vector3(3.4f,3.1f,4.8f));
        smr.sharedMaterials=materials.ToArray();
        smr.quality=SkinQuality.Bone2;
        return smr;
    }
}
}
