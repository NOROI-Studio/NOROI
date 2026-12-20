using UnityEngine;
namespace Noroi {
public sealed class ArcLifetime:MonoBehaviour {
 internal Mesh owned;
 void OnDestroy(){if(owned)Destroy(owned);}
}
}
