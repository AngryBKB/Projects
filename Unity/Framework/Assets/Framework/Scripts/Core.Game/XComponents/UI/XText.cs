using UnityEngine;
using UnityEngine.UI;
using State = Framework.Core.Game.XComponentLoadOperation.State;

namespace Framework.Core.Game
{
    public class XText : Text
    {
        private Asset fntAsset;
        private Asset matAsset;
        
        private XComponentLoadOperation fontOperation;
        private XComponentLoadOperation materialOperation;

        protected override void OnEnable()
        {
            base.OnEnable();
            if (fontOperation != null && fontOperation.state == State.Waiting)
            {
                LoadFontInternal();
            }
            
            if (materialOperation != null && materialOperation.state == State.Waiting)
            {
                LoadMaterialInternal();
            }
        }
        
        public XComponentLoadOperation LoadFont(string fontPath)
        {
            XComponentLoadOperation.CheckLastOperation(ref fontOperation);
            if (string.IsNullOrEmpty(fontPath))
            {
                UnloadFont();
                return XComponentLoadOperation.errorOperation;
            }

            UnloadFontAsset();
            
            fontOperation = new XComponentLoadOperation(this, fontPath, null);

            if (enabled)
            {
                LoadFontInternal();
            }
            
            return fontOperation;
        }

        private void LoadFontInternal()
        {
            fntAsset = Assets.current.LoadAssetAsync<Font>(fontOperation.path);
            
            fontOperation.state = State.Loading;
            fntAsset.OnComplete += OnLoadFontComplete;
        }
        
        private void OnLoadFontComplete(Asset _)
        {
            var info = fontOperation;
            fontOperation = null;
            
            info.state = State.Loaded;
            info.isError = fntAsset.isError;
            if (!info.isError)
            {
                font = fntAsset.font;
            }
            else
            {
                font = null;
            }

            info.Complete();
        }

        public void UnloadFont()
        {
            font = null;
            UnloadFontAsset();
            XComponentLoadOperation.CheckLastOperation(ref fontOperation);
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

        public XComponentLoadOperation LoadMaterial(string materialPath)
        {
            XComponentLoadOperation.CheckLastOperation(ref materialOperation);

            if (string.IsNullOrEmpty(materialPath))
            {
                UnloadMaterial();
                return XComponentLoadOperation.errorOperation;
            }

            UnloadMaterialAsset();

            materialOperation = new XComponentLoadOperation(this, materialPath, null, false);

            if (enabled)
            {
                LoadMaterialInternal();
            }
            
            return materialOperation;
        }

        private void LoadMaterialInternal()
        {
            matAsset = Assets.current.LoadAssetAsync<Material>(materialOperation.path);
            
            materialOperation.state = State.Loading;
            matAsset.OnComplete += OnLoadMaterialComplete;
        }
        
        private void OnLoadMaterialComplete(Asset _)
        {
            var info = materialOperation;
            materialOperation = null;
            
            info.state = State.Loaded;
            info.isError = matAsset.isError;
            if (!info.isError)
            {
                material = matAsset.material;
            }
            else
            {
                material = null;
            }

            info.Complete();
        }

        public void UnloadMaterial()
        {
            material = null;
            UnloadMaterialAsset();
            XComponentLoadOperation.CheckLastOperation(ref materialOperation);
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
            UnloadFont();
            UnloadMaterial();
            base.OnDestroy();
        }
    }
}