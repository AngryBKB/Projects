using UnityEngine;
using UnityEngine.UI;

namespace Framework.Core.Game
{
    public class XImage : Image
    {
        private Asset imgAsset;
        private Asset matAsset;

        private XComponentLoadInfo<XImage> spriteInfo;
        private XComponentLoadInfo<XImage> materialInfo;

        public Asset LoadSprite(string spritePath, string spriteName, Callback<XImage> onLoaded = null, bool isWebAsset = false)
        {
            if (string.IsNullOrEmpty(spritePath) || string.IsNullOrEmpty(spriteName))
            {
                UnloadSprite();
                return null;
            }

            UnloadSpriteAsset();

            spriteInfo = new XComponentLoadInfo<XImage>(spritePath, spriteName, onLoaded);
            imgAsset = isWebAsset ? Assets.current.LoadWeb(spritePath, typeof(Sprite)) : Assets.current.LoadAssetWithSubAssetsAsync<Sprite>(spritePath);
            imgAsset.OnComplete += OnLoadSpriteComplete;
            AssetReferenceHolder.Instance.AddReference(this, imgAsset);
            return imgAsset;
        }
        
        public Asset LoadSprite(string spritePath, Callback<XImage> onLoaded = null, bool isWebAsset = false)
        {
            if (string.IsNullOrEmpty(spritePath))
            {
                UnloadSprite();
                return null;
            }

            UnloadSpriteAsset();
            
            spriteInfo = new XComponentLoadInfo<XImage>(spritePath, null, onLoaded);
            imgAsset = isWebAsset ? Assets.current.LoadWeb<Sprite>(spritePath) : Assets.current.LoadAssetAsync<Sprite>(spritePath);
            imgAsset.OnComplete += OnLoadSpriteComplete;
            AssetReferenceHolder.Instance.AddReference(this, imgAsset);
            return imgAsset;
        }

        private void OnLoadSpriteComplete(Asset _)
        {
            if (spriteInfo.name == null)
            {
                sprite = imgAsset.sprite;
            }
            else
            {
                sprite = imgAsset.GetSprite(spriteInfo.name);
            }
            
            if (spriteInfo.onLoaded != null)
            {
                spriteInfo.onLoaded.Invoke(this);
            }
        }

        public void UnloadSprite()
        {
            sprite = null;
            spriteInfo = XComponentLoadInfo<XImage>.empty;
            UnloadSpriteAsset();
        }

        private void UnloadSpriteAsset()
        {
            if (imgAsset != null)
            {
                if (AssetReferenceHolder.hasInstance)
                {
                    AssetReferenceHolder.Instance.RemoveReference(this, imgAsset);
                }
                
                imgAsset.OnComplete -= OnLoadSpriteComplete;
                imgAsset.Release();
                imgAsset = null;
            }
        }

        public Asset LoadMaterial(string materialPath, Callback<XImage> onLoaded = null)
        {
            if (string.IsNullOrEmpty(materialPath))
            {
                UnloadMaterial();
                return null;
            }

            UnloadMaterialAsset();

            materialInfo = new XComponentLoadInfo<XImage>(materialPath, null, onLoaded);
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
            materialInfo = XComponentLoadInfo<XImage>.empty;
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
            UnloadSprite();
            UnloadMaterial();
            base.OnDestroy();
        }
    }
}