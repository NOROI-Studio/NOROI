using UnityEngine;
namespace Noroi {
public sealed class FigureLifetime:MonoBehaviour{
    internal Mesh closeMesh,farMesh;
    internal Avatar avatar;
    void OnDestroy(){
        if(closeMesh)Destroy(closeMesh);
        if(farMesh)Destroy(farMesh);
        if(avatar)Destroy(avatar);
    }
}
}
