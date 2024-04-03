//using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

namespace Framework.Core
{
    public class XText : Text
    {
        private Asset fntAsset;
        private Asset matAsset;
        
        private XComponentLoadInfo<XText> fontInfo;
        private XComponentLoadInfo<XText> materialInfo;

        // public async UniTask Load(string fontPath, string materialPath, Callback<XText> onLoaded = null)
        // {
        //     await (LoadFont(fontPath), LoadMaterial(materialPath));
        //     if (IsDestroyed())
        //     {
        //         return;
        //     }
        //
        //     onLoaded.SInvoke(this);
        // }

        public Asset LoadFont(string fontPath, Callback<XText> onLoaded = null)
        {
            if (string.IsNullOrEmpty(fontPath))
            {
                UnloadFont();
                return null;
            }

            UnloadFontAsset();

            fontInfo = new XComponentLoadInfo<XText>(fontPath, null, onLoaded);
            fntAsset = GameEntry.assets.LoadAssetAsync<Font>(fontPath);
            fntAsset.OnComplete += OnLoadFontComplete;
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
            materialInfo = XComponentLoadInfo<XText>.empty;
            OnLoadMaterialAsset();
        }

        private void OnLoadMaterialAsset()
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
            UnloadFont();
            UnloadMaterial();
            base.OnDestroy();
        }
    }
}