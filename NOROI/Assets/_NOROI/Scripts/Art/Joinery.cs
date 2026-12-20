using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;

namespace Noroi
{
    // Geometry is emitted in building space. No GameObject per slat, stitch, tile or lantern rib.
    internal sealed class Joinery
    {
        readonly Transform root;
        static Material distant;
        readonly List<Vector3> vertices = new List<Vector3>();
        readonly List<Vector2> uv = new List<Vector2>();
        readonly Dictionary<Material,List<int>> faces = new Dictionary<Material,List<int>>();
        public Joinery(Transform parent) { root = parent; }
        public void Finish()
        {
            if (vertices.Count == 0) return;
            var mesh = new Mesh { name = root.name };
            if (vertices.Count >= 65535) mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
            mesh.SetVertices(vertices);
            mesh.SetUVs(0,uv);
            mesh.subMeshCount = faces.Count;
            int slot = 0;
            var materials = new Material[faces.Count];
            foreach(var group in faces)
            {
                materials[slot] = group.Key;
                mesh.SetTriangles(group.Value,slot++,false);
            }
            mesh.RecalculateBounds();
            mesh.RecalculateNormals();
            mesh.RecalculateTangents();
            root.gameObject.AddComponent<MeshFilter>().sharedMesh = mesh;
            var close=root.gameObject.AddComponent<MeshRenderer>();
            close.sharedMaterials=materials;
            if(faces.Count>=4){
                // The silhouette uses a single vertex-lit material beyond the detailed range.
                if(!distant)distant=new Material(Resources.Load<Shader>("Distance"));
                var colors=new Color[vertices.Count];
                var all=new List<int>();
                foreach(var part in faces){
                    Color c=part.Key.color.linear;
                    c.a=part.Key.IsKeywordEnabled("_EMISSION")?1:0;
                    foreach(int index in part.Value)colors[index]=c;
                    all.AddRange(part.Value);
                }
                var proxy=new Mesh{name="Vista distante",indexFormat=mesh.indexFormat};
                proxy.SetVertices(vertices);proxy.normals=mesh.normals;proxy.colors=colors;proxy.SetTriangles(all,0);
                var far=Shapes.Group("Distante",root).gameObject;
                far.AddComponent<MeshFilter>().sharedMesh=proxy;
                var r=far.AddComponent<MeshRenderer>();r.sharedMaterial=distant;
                r.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
                var lod=root.gameObject.AddComponent<LODGroup>();
                lod.size=mesh.bounds.size.magnitude;
                lod.localReferencePoint=mesh.bounds.center;
                lod.SetLODs(new[]{new LOD(Clamp(lod.size/16,.11f,.64f),new Renderer[]{close}),
                                  new LOD(.014f,new Renderer[]{r})});
                proxy.UploadMeshData(true);
            }
            mesh.UploadMeshData(true);
        }
        List<int> Triangles(Material mat)
        {
            if(!faces.TryGetValue(mat,out var list)) faces.Add(mat,list = new List<int>());
            return list;
        }
        public void Quad(Material mat,Vector3 a,Vector3 b,Vector3 c,Vector3 d,bool both=false)
        {
            int k=vertices.Count;
            var t=Triangles(mat);
            float u=(b-a).magnitude,v=(d-a).magnitude;
            vertices.Add(a); vertices.Add(b); vertices.Add(c); vertices.Add(d);
            uv.Add(Vector2.zero); uv.Add(new Vector2(u,0)); uv.Add(new Vector2(u,v)); uv.Add(new Vector2(0,v));
            t.Add(k); t.Add(k+1); t.Add(k+2); t.Add(k); t.Add(k+2); t.Add(k+3);
            if(both)Quad(mat,d,c,b,a);
        }
        public void Panel(Material mat,Vector3 center,Vector3 x,Vector3 y)
        {
            Quad(mat,center-x-y,center+x-y,center+x+y,center-x+y);
        }
        public void Block(Material mat,float x,float y,float z,float w,float h,float d,float yaw=0,float roll=0)
        {
            Box(mat,new Vector3(x,y,z),new Vector3(w,h,d),Quaternion.Euler(0,yaw,roll));
        }
        void Box(Material mat,Vector3 p,Vector3 size,Quaternion q)
        {
            Vector3 x=q*Vector3.right*(size.x*.5f),y=q*Vector3.up*(size.y*.5f),z=q*Vector3.forward*(size.z*.5f);
            Panel(mat,p+z,x,y); Panel(mat,p-z,-x,y);
            Panel(mat,p+x,-z,y); Panel(mat,p-x,z,y);
            Panel(mat,p+y,x,-z); Panel(mat,p-y,x,z);
        }
        public void Lath(Material mat, Vector3 a,Vector3 b,float width,float height)
        {
            var v=b-a;
            if(v.sqrMagnitude<.0000001f)return;
            Box(mat,(a+b)*.5f,new Vector3(width,height,v.magnitude+.003f),Quaternion.LookRotation(v,Abs(v.normalized.y)>.999f?Vector3.forward:Vector3.up));
        }
        public void Shaft(Material mat,Vector3 a,Vector3 b,float radius,int sides=8,float end=-1,bool caps=true)
        {
            if(end<0)end=radius;
            Vector3 axis=(b-a).normalized;
            if(axis.sqrMagnitude<.5f)return;
            Vector3 u=Vector3.Cross(axis,Abs(axis.y)>.95f?Vector3.forward:Vector3.up).normalized,v=Vector3.Cross(axis,u);
            int k=vertices.Count;
            var t=Triangles(mat);
            float length=(b-a).magnitude;
            for(int i=0;i<=sides;i++)
            {
                float s=i*2*PI/sides;
                Vector3 radial=u*Cos(s)+v*Sin(s);
                vertices.Add(a+radial*radius);vertices.Add(b+radial*end);
                uv.Add(new Vector2(s*radius,0));uv.Add(new Vector2(s*radius,length));
                if(i!=0)
                {
                    int n=k+i*2;
                    t.Add(n-2);t.Add(n);t.Add(n+1);t.Add(n-2);t.Add(n+1);t.Add(n-1);
                }
            }
            if(!caps)return;
            for(int j=0;j<2;j++)
            {
                var p=j==0?a:b;
                float r=j==0?radius:end;
                int first=vertices.Count;
                for(int i=0;i<sides;i++)
                {
                    float angle=(j==0?-1:1)*i*2*PI/sides;
                    var tc=new Vector2(r*Cos(angle),r*Sin(angle));
                    vertices.Add(p+u*tc.x+v*tc.y);uv.Add(tc);
                    if(i>=2){t.Add(first);t.Add(first+i-1);t.Add(first+i);}
                }
            }
        }
        public void Turn(Material m,float x,float y,float z,float h,float r,float r2=-1,int sides=16,bool caps=true)
        {
            Shaft(m,new Vector3(x,y,z),new Vector3(x,y+h,z),r,sides,r2,caps);
        }
        public void Solid(float x,float y,float z,float w,float h,float d)
        {
            var layer=root.gameObject.AddComponent<BoxCollider>();
            layer.center=new Vector3(x,y,z);layer.size=new Vector3(w,h,d);
        }
    }
}
