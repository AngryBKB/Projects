using TMPro;
using UnityEngine;

namespace Framework.Core.Game
{
    public class XTextMeshProUGUI : TextMeshProUGUI
    {
        private Asset fntAsset;
        private Asset matAsset;
        
        private XComponentLoadInfo<XTextMeshProUGUI> fontInfo;
        private XComponentLoadInfo<XTextMeshProUGUI> materialInfo;

        // public async UniTask Load(string fontPath, string materialPath, Callback<XTextMeshProUGUI> onLoaded = null)
        // {
        //     await (LoadFont(fontPath), LoadMaterial(materialPath));
        //     if (IsDestroyed())
        //     {
        //         return;
        //     }
        //
        //     onLoaded.SInvoke(this);
        // }

        public Asset LoadFont(string fontPath, Callback<XTextMeshProUGUI> onLoaded = null)
        {
            if (string.IsNullOrEmpty(fontPath))
            {
                UnloadFont();
                return null;
            }

            UnloadFontAsset();

            fontInfo = new XComponentLoadInfo<XTextMeshProUGUI>(fontPath, null, onLoaded);
            fntAsset = Assets.current.LoadAssetAsync<TMP_FontAsset>(fontPath);
            fntAsset.OnComplete += OnLoadFontComplete;
            AssetReferenceHolder.Instance.AddReference(this, fntAsset);
            return fntAsset;
        }

        private void OnLoadFontComplete(Asset _)
        {
            font = fntAsset.asset as TMP_FontAsset;
            if (fontInfo.onLoaded != null)
            {
                fontInfo.onLoaded.Invoke(this);
            }
        }

        public void UnloadFont()
        {
            font = null;
            fontInfo = XComponentLoadInfo<XTextMeshProUGUI>.empty;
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

        public Asset LoadMaterial(string materialPath, Callback<XTextMeshProUGUI> onLoaded = null)
        {
            if (string.IsNullOrEmpty(materialPath))
            {
                UnloadMaterial();
                return null;
            }

            UnloadMaterialAsset();

            materialInfo = new XComponentLoadInfo<XTextMeshProUGUI>(materialPath, null, onLoaded);
            matAsset = Assets.current.LoadAssetAsync<Material>(materialPath);
            matAsset.OnComplete += OnLoadMaterialComplete;
            AssetReferenceHolder.Instance.AddReference(this, matAsset);
            return matAsset;
        }

        private void OnLoadMaterialComplete(Asset _)
        {
            fontMaterial = matAsset.material;
            if (materialInfo.onLoaded != null)
            {
                materialInfo.onLoaded.Invoke(this);
            }
        }

        public void UnloadMaterial()
        {
            if (m_fontAsset != null)
            {
                fontMaterial = m_fontAsset.material;
            }
            
            materialInfo = XComponentLoadInfo<XTextMeshProUGUI>.empty;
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
            UnloadFont();
            UnloadMaterial();
            base.OnDestroy();
        }
    }
}