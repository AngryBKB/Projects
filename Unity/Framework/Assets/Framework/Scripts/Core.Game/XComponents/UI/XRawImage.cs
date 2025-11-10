using UnityEngine;
using UnityEngine.UI;

namespace Framework.Core.Game
{
    public class XRawImage : RawImage
    {
        private Asset texAsset;
        private Asset matAsset;

        private XComponentLoadInfo<XRawImage> textureInfo;
        private XComponentLoadInfo<XRawImage> materialInfo;
        
        public Asset LoadTexture(string texturePath, Callback<XRawImage> onLoaded = null, bool isWebAsset = false)
        {
            if (string.IsNullOrEmpty(texturePath))
            {
                UnloadTexture();
                return null;
            }
 
            UnloadTextureAsset();
            
            textureInfo = new XComponentLoadInfo<XRawImage>(texturePath, null, onLoaded);
            texAsset = isWebAsset ? Assets.current.LoadWeb<Texture>(texturePath) : Assets.current.LoadAssetAsync<Texture>(texturePath);
            texAsset.OnComplete += OnLoadTextureComplete;
            AssetReferenceHolder.Instance.AddReference(this, texAsset);
            return texAsset;
        }

        private void OnLoadTextureComplete(Asset _)
        {
            texture = texAsset.texture;
            if (textureInfo.onLoaded != null)
            {
                textureInfo.onLoaded.Invoke(this);
            }
        }

        public void UnloadTexture()
        {
            texture = null;
            textureInfo = XComponentLoadInfo<XRawImage>.empty;
            UnloadTextureAsset();
        }

        private void UnloadTextureAsset()
        {
            if (texAsset != null)
            {
                if (AssetReferenceHolder.hasInstance)
                {
                    AssetReferenceHolder.Instance.RemoveReference(this, texAsset);
                }
                
                texAsset.OnComplete -= OnLoadTextureComplete;
                texAsset.Release();
                texAsset = null;
            }
        }

        public Asset LoadMaterial(string materialPath, Callback<XRawImage> onLoaded = null)
        {
            if (string.IsNullOrEmpty(materialPath))
            {
                UnloadMaterial();
                return null;
            }

            UnloadMaterialAsset();
            
            materialInfo = new XComponentLoadInfo<XRawImage>(materialPath, null, onLoaded);
            matAsset = Assets.current.LoadAssetAsync<Material>(materialPath);
            matAsset.OnComplete += OnLoadMaterialComplete;
            AssetReferenceHolder.Instance.AddReference(this, matAsset);
            return matAsset;
        }

        private void OnLoadMaterialComplete(Asset _)
        {
            material = matAsset.material;
            if (materialInfo.onLoaded != null)
            {
                materialInfo.onLoaded.Invoke(this);
            }
        }
        
        public void UnloadMaterial()
        {
            material = null;
            materialInfo = XComponentLoadInfo<XRawImage>.empty;
            UnloadMaterialAsset();
        }

        private void UnloadMaterialAsset()
        {
            if (matAsset != null)
            {
                if (AssetReferenceHolder.hasInstance)
                {
                    AssetReferenceHolder.Instance.RemoveReference(this, matAsset);
                }
                
                matAsset.OnComplete -= OnLoadMaterialComplete;
                matAsset.Release();
                matAsset = null;
            }
        }

        protected override void OnDestroy()
        {
            UnloadTexture();
            UnloadMaterial();
            base.OnDestroy();
        }
    }
}