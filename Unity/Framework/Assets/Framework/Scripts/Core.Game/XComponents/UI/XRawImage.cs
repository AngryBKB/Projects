using UnityEngine;
using UnityEngine.UI;
using State = Framework.Core.Game.XComponentLoadOperation.State;

namespace Framework.Core.Game
{
    public class XRawImage : RawImage
    {
        private Asset texAsset;
        private Asset matAsset;

        private XComponentLoadOperation textureOperation;
        private XComponentLoadOperation materialOperation;
        
        protected override void OnEnable()
        {
            base.OnEnable();
            if (textureOperation != null && textureOperation.state == State.Waiting)
            {
                LoadTextureInternal();
            }
            
            if (materialOperation != null && materialOperation.state == State.Waiting)
            {
                LoadMaterialInternal();
            }
        }
        
        public XComponentLoadOperation LoadTexture(string texturePath, bool isWebAsset = false)
        {
            XComponentLoadOperation.CheckLastOperation(ref textureOperation);

            if (string.IsNullOrEmpty(texturePath))
            {
                UnloadTexture();
                return XComponentLoadOperation.errorOperation;
            }
 
            UnloadTextureAsset();
            
            textureOperation = new XComponentLoadOperation(this, texturePath, null, isWebAsset);
            
            if (enabled)
            {
                LoadTextureInternal();
            }
            
            return textureOperation;
        }

        private void LoadTextureInternal()
        {
            texAsset = textureOperation.isWebAsset ? Assets.current.LoadWeb<Texture>(textureOperation.path) : Assets.current.LoadAssetAsync<Texture>(textureOperation.path);
            textureOperation.state = State.Loading;
            texAsset.OnComplete += OnLoadTextureComplete;
        }
        
        private void OnLoadTextureComplete(Asset _)
        {
            var info = textureOperation;
            textureOperation = null;
            
            info.state = State.Loaded;
            info.isError = texAsset.isError;
            if (!info.isError)
            {
                texture = texAsset.texture;
            }
            else
            {
                texture = null;
            }

            info.Complete();
        }

        public void UnloadTexture()
        {
            texture = null;
            UnloadTextureAsset();
            XComponentLoadOperation.CheckLastOperation(ref textureOperation);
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
            UnloadTexture();
            UnloadMaterial();
            base.OnDestroy();
        }
    }
}