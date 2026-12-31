using UnityEditor;
class SchoolHudSprites : AssetPostprocessor
{
 void OnPreprocessTexture(){
 if(!assetPath.StartsWith("Assets/Art/InventoryHUD/"))return;
 var t=(TextureImporter)assetImporter;
 t.textureType=TextureImporterType.Sprite;t.spriteImportMode=SpriteImportMode.Single;
 t.alphaIsTransparency=true;t.mipmapEnabled=false;t.textureCompression=TextureImporterCompression.Uncompressed;
 }
}
