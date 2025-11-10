using UnityEngine;
using UnityEngine.UI;

namespace Framework.Core.Game
{
    public class XText : Text
    {
        private Asset fntAsset;
        private Asset matAsset;
        
        private XComponentLoadInfo<XText> fontInfo;
        private XComponentLoadInfo<XText> materialInfo;

        public Asset LoadFont(string fontPath, Callback<XText> onLoaded = null)
        {
            if (string.IsNullOrEmpty(fontPath))
            {
                UnloadFont();
                return null;
            }

            UnloadFontAsset();

            fontInfo = new XComponentLoadInfo<XText>(fontPath, null, onLoaded);
            fntAsset = Assets.current.LoadAssetAsync<Font>(fontPath);
            fntAsset.OnComplete += OnLoadFontComplete;
            AssetReferenceHolder.Instance.AddReference(this, fntAsset);
            return fntAsset;
        }

        private void OnLoadFontComplete(Asset _)
        {
            font = fntAsset.font;
            if (fontInfo.onLoaded != null)
            {
                fontInfo.onLoaded.Invoke(this);
            }
        }

        public void UnloadFont()
        {
            font = null;
            fontInfo = XComponentLoadInfo<XText>.empty;
            UnloadFontAsset();
        }

        private void UnloadFontAsset()
        {
            if (fntAsset != null)
            {
                if (AssetReferenceHolder.hasInstance)
                {
                    AssetReferenceHolder.Instance.RemoveReference(this, fntAsset);
                }
                
                fntAsset.OnComplete -= OnLoadFontComplete;
                fntAsset.Release();
                fntAsset = null;
            }
        }

        public Asset LoadMaterial(string materialPath, Callback<XText> onLoaded = null)
        {
            if (string.IsNullOrEmpty(materialPath))
            {
                UnloadMaterial();
                return null;
            }

            OnLoadMaterialAsset();

            materialInfo = new XComponentLoadInfo<XText>(materialPath, null, onLoaded);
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
            materialInfo = XComponentLoadInfo<XText>.empty;
            OnLoadMaterialAsset();
        }

        private void OnLoadMaterialAsset()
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
            UnloadFont();
            UnloadMaterial();
            base.OnDestroy();
        }
    }
}