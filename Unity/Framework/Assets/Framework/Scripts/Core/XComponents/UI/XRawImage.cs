//using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

namespace Framework.Core
{
    public class XRawImage : RawImage
    {
        private Asset texAsset;
        private Asset matAsset;

        private XComponentLoadInfo<XRawImage> textureInfo;
        private XComponentLoadInfo<XRawImage> materialInfo;

        // public async UniTask Load(string texturePath, string materialPath, Callback<XRawImage> onLoaded = null)
        // {
        //     await (LoadTexture(texturePath), LoadMaterial(materialPath));
        //     if (IsDestroyed())
        //     {
        //         return;
        //     }
        //
        //     onLoaded.SInvoke(this);
        // }

        public Asset LoadTexture(string texturePath, Callback<XRawImage> onLoaded = null, bool isWebAsset = false)
        {
            if (string.IsNullOrEmpty(texturePath))
            {
                UnloadTexture();
                return null;
            }

            UnloadTextureAsset();
            
            textureInfo = new XComponentLoadInfo<XRawImage>(texturePath, null, onLoaded);
            texAsset = isWebAsset ? GameEntry.assets.LoadWeb(texturePath, typeof(Texture)) : GameEntry.assets.LoadAssetAsync<Texture>(texturePath);
            texAsset.OnComplete += OnLoadTextureComplete;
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
            matAsset = GameEntry.assets.LoadAssetAsync<Material>(materialPath);
            matAsset.OnComplete += OnLoadMaterialComplete;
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