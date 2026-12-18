using UnityEditor;
namespace Noroi {
public class SurfaceImport : AssetPostprocessor {
 void OnPreprocessTexture(){
    if(!assetPath.Contains("/_NOROI/Resources/Surfaces/"))return;
    var t=(TextureImporter)assetImporter;
    if(assetPath.EndsWith("_n.png"))t.textureType=TextureImporterType.NormalMap;
    if(assetPath.EndsWith("ether.png"))t.sRGBTexture=false;
    t.mipmapEnabled=true;t.anisoLevel=4;t.textureCompression=TextureImporterCompression.CompressedHQ;
 }
}
}