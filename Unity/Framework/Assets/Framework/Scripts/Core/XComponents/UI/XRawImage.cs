//using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

namespace Framework.Core
{
    public class XRawImage : RawImage
    {
        private string texPath;
        private string matPath;
        private Asset texAsset;
        private Asset matAsset;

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
                return null;
            }

            texAsset?.Release();
            texPath = texturePath;

            var asset = isWebAsset ? GameEntry.assets.LoadWeb(texturePath, typeof(Texture)) : GameEntry.assets.LoadAsset(texturePath, typeof(Texture));
            
            //await asset;
            asset.OnComplete += _ =>
            {
                if (IsDestroyed() || texPath != texturePath)
                {
                    asset.Release();
                }
                else
                {
                    texAsset = asset;
                    texture = texAsset.texture;
                    color = texture == null ? Color.clear : Color.white;
                    onLoaded.TryInvoke(this);
                }
            };

            return asset;
        }

        public void UnloadTexture()
        {
            texture = null;
            color =  Color.clear;
            texPath = "";
            if (texAsset != null)
            {
                texAsset.Release();
                texAsset = null;
            }
        }

        public Asset LoadMaterial(string materialPath, Callback<XRawImage> onLoaded = null)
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
            UnloadTexture();
            UnloadMaterial();
            base.OnDestroy();
        }
    }
}