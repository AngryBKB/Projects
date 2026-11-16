using UnityEngine;
using UnityEngine.UI;
using State = Framework.Core.Game.XComponentLoadOperation.State;

namespace Framework.Core.Game
{
    public class XImage : Image
    {
        private Asset imgAsset;
        private Asset matAsset;

        private XComponentLoadOperation spriteOperation;
        private XComponentLoadOperation materialOperation;

        protected override void OnEnable()
        {
            base.OnEnable();
            if (spriteOperation != null && spriteOperation.state == State.Waiting)
            {
                LoadSpriteInternal();
            }
            
            if (materialOperation != null && materialOperation.state == State.Waiting)
            {
                LoadMaterialInternal();
            }
        }

        public XComponentLoadOperation LoadSprite(string spritePath, string spriteName, bool isWebAsset = false)
        {
            XComponentLoadOperation.CheckLastOperation(ref spriteOperation);
            
            if (string.IsNullOrEmpty(spritePath) || string.IsNullOrEmpty(spriteName))
            {
                UnloadSprite();
                return XComponentLoadOperation.errorOperation;
            }

            UnloadSpriteAsset();

            spriteOperation = new XComponentLoadOperation(this, spritePath, spriteName, isWebAsset);

            if (enabled)
            {
                LoadSpriteInternal();
            }
            
            return spriteOperation;
        }
        
        public XComponentLoadOperation LoadSprite(string spritePath, bool isWebAsset = false)
        {
            XComponentLoadOperation.CheckLastOperation(ref spriteOperation);
            if (string.IsNullOrEmpty(spritePath))
            {
                UnloadSprite();
                return XComponentLoadOperation.errorOperation;
            }

            UnloadSpriteAsset();
            
            spriteOperation = new XComponentLoadOperation(this, spritePath, null, isWebAsset);

            if (enabled)
            {
                LoadSpriteInternal();
            }
            
            return spriteOperation;
        }
        
        private void LoadSpriteInternal()
        {
            if (spriteOperation.isWebAsset)
            {
                imgAsset = Assets.current.LoadWeb<Sprite>(spriteOperation.path);
            }
            else if (string.IsNullOrEmpty(spriteOperation.name))
            {
                imgAsset = Assets.current.LoadAssetAsync<Sprite>(spriteOperation.path);
            }
            else
            {
                imgAsset = Assets.current.LoadAssetWithSubAssetsAsync<Sprite>(spriteOperation.path);
            }
            
            spriteOperation.state = State.Loading;
            imgAsset.OnComplete += OnLoadSpriteComplete;
        }
        
        private void OnLoadSpriteComplete(Asset _)
        {
            var info = spriteOperation;
            spriteOperation = null;
            
            info.state = State.Loaded;
            info.isError = imgAsset.isError;
            if (!info.isError)
            {
                if (string.IsNullOrEmpty(info.name))
                {
                    sprite = imgAsset.sprite;
                }
                else
                {
                    sprite = imgAsset.GetSprite(info.name);
                }
            }
            else
            {
                sprite = null;
            }

            info.Complete();
        }
        
        public void UnloadSprite()
        {
            sprite = null;
            UnloadSpriteAsset();
            XComponentLoadOperation.CheckLastOperation(ref spriteOperation);
        }

        private void UnloadSpriteAsset()
        {
            if (imgAsset != null)
            {
                imgAsset.OnComplete -= OnLoadSpriteComplete;
                imgAsset.Release();
                imgAsset = null;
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
            UnloadSprite();
            UnloadMaterial();
            base.OnDestroy();
        }
    }
}