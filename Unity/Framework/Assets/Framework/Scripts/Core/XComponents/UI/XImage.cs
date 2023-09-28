//using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

namespace Framework.Core
{
    public class XImage : Image
    {
        private string spPath;
        private string spName;
        private string matPath;
        private Asset imgAsset;
        private Asset matAsset;

        // public async UniTask Load(string spritePath, string spriteName, string materialPath, Callback<XImage> onLoaded = null)
        // {
        //     await (LoadSprite(spritePath, spriteName), LoadMaterial(materialPath));
        //     if (IsDestroyed())
        //     {
        //         return;
        //     }
        //
        //     onLoaded.TryInvoke(this);
        // }

        public Asset LoadSprite(string spritePath, string spriteName, Callback<XImage> onLoaded = null, bool isWebAsset = false)
        {
            if (string.IsNullOrEmpty(spritePath) || string.IsNullOrEmpty(spriteName))
            {
                return null;
            }
            
            imgAsset?.Release();
            spPath = spritePath;
            spName = spriteName;
            
            var asset = isWebAsset ? GameEntry.assets.LoadWeb(spritePath, typeof(Sprite)) : GameEntry.assets.LoadAssetWithSubAssets(spritePath, typeof(Sprite));

            //await asset;
            asset.OnComplete += _ =>
            {
                if (IsDestroyed() || spPath != spritePath || spName != spriteName)
                {
                    asset.Release();
                }
                else
                {
                    imgAsset = asset;
                    sprite = imgAsset.GetSprite(spName);
                    color = sprite == null ? Color.clear : Color.white;
                    onLoaded.TryInvoke(this);
                }
            };

            return asset;
        }

        public Asset LoadSprite(string spritePath, Callback<XImage> onLoaded = null, bool isWebAsset = false)
        {
            if (string.IsNullOrEmpty(spritePath))
            {
                return null;
            }

            imgAsset?.Release();
            spPath = spritePath;
            
            var asset = isWebAsset ? GameEntry.assets.LoadWeb(spritePath, typeof(Sprite)) : GameEntry.assets.LoadAsset(spritePath, typeof(Sprite));
            
            //await asset;
            asset.OnComplete += _ =>
            {
                if (IsDestroyed() || spPath != spritePath)
                {
                    asset.Release();
                }
                else
                {
                    imgAsset = asset;
                    sprite = imgAsset.sprite;
                    color = sprite == null ? Color.clear : Color.white;
                    onLoaded.TryInvoke(this);
                }
            };

            return asset;
        }

        public void UnloadSprite()
        {
            sprite = null;
            color = Color.clear;
            spName = "";

            if (imgAsset != null)
            {
                imgAsset.Release();
                imgAsset = null;
            }
        }

        public Asset LoadMaterial(string materialPath, Callback<XImage> onLoaded = null)
        {
            if (string.IsNullOrEmpty(materialPath))
            {
                return null;
            }

            matAsset?.Release();
            matPath = materialPath;
            
            var asset = GameEntry.assets.LoadAsset(materialPath, typeof(Material));
            //await asset;
            asset.OnComplete += _ =>
            {
                if (IsDestroyed() || matPath != materialPath)
                {
                    asset.Release();
                }
                else
                {
                    matAsset = asset;
                    material = matAsset.material;
                    onLoaded.TryInvoke(this);
                }
            };

            return asset;
        }
        
        public void UnloadMaterial()
        {
            material = null;
            matPath = "";
            if (matAsset != null)
            {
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