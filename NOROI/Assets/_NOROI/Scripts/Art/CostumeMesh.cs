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
    public CostumeMesh(List<Transform> bones,bool low){this.bones=bones;this.low=low;}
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
                     int folds=0,float amplitude=0, Func<float,BoneWeight> skin=null,Func<float,float,float,Vector3> perturb=null){
        n=low?Max(7,n/2):n;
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
                Vertex(center+p,new Vector2(u*Max(.3f,maxWidth*11),t*h*2.8f),weight);
                if(i<n && row>0)Quad(start+i-n-1,start+i);
            }
            seams.Add(new Vector2Int(start,start+n));
        }
    }
    public void Jewel(Transform bone,Vector3 p,float x,float y,float z,int n=10){
        Loft(bone,p,new[]{(-y,.001f,.001f,0f),(-y*.7f,x*.7f,z*.7f,0f),(0f,x,z,0f),(y*.7f,x*.7f,z*.7f,0f),(y,.001f,.001f,0f)},n);
    }
    public void Tube(Transform bone,float radius,params Vector3[] path){
        Tape(bone,path,radius,radius,1,low?3:6);
    }
    // Sweep an ellipse along the tangent, parallel-transporting its local frame.
    public void Tape(Transform bone,Vector3[] path,float width,float thickness,float tip=1,int sides=8,
                     Func<float,BoneWeight> skin=null,Vector3 axis=default){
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
    public void Panel(Transform a,Transform b,int width,int height,Func<float,float,Vector3> position){
        width=low?Max(1,width/2):width;height=low?Max(1,height/2):height;
        for(int side=0;side<2;side++)
        for(int i=0;i<=height;i++){
            float y=i/(float)height;var bone=Pin(a,b,y);int start=v.Count;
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
