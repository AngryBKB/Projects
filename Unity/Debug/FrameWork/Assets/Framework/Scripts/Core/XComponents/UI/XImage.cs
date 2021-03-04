using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

namespace Framework.Core
{
    public class XImage : Image
    {
        private string spName;
        private string spPath;
        private Asset imgAsset;

        public Asset ImgAsset
        {
            get { return imgAsset; }
            set
            {
                imgAsset?.Release();

                imgAsset = value;
                sprite = imgAsset?.GetSprite(spName);
                color = sprite == null ? Color.clear : Color.white;

                spName = "";
                spPath = "";
            }
        }

        private string matPath;
        private Asset matAsset;

        public Asset MatAsset
        {
            get { return matAsset; }
            set
            {
                matAsset?.Release();

                matAsset = value;
                material = matAsset?.material;

                matPath = "";
            }
        }

        public async UniTask Load(string spritePath, string spriteName, string materilaPath,
            Callback<XImage> onLoaded = null)
        {
            await (LoadSprite(spritePath, spriteName), LoadMaterial(materilaPath));
            if (IsDestroyed())
            {
                return;
            }

            onLoaded.SInvoke(this);
        }

        public async UniTask LoadSprite(string spritePath, string spriteName, Callback<XImage> onLoaded = null)
        {
            if (string.IsNullOrEmpty(spritePath))
            {
                return;
            }

            spName = spriteName;
            spPath = spritePath;
            var asset = await Assets.LoadAssetTask(spritePath);
            if (IsDestroyed() || spPath != spritePath || spName != spriteName)
            {
                asset.Release();
            }
            else
            {
                ImgAsset = asset;
                onLoaded.SInvoke(this);
            }
        }

        public async UniTask LoadMaterial(string materialPath, Callback<XImage> onLoaded = null)
        {
            if (string.IsNullOrEmpty(materialPath))
            {
                return;
            }

            matPath = materialPath;
            var asset = await Assets.LoadAssetTask(materialPath);
            if (IsDestroyed() || matPath != materialPath)
            {
                asset.Release();
            }
            else
            {
                MatAsset = asset;
                onLoaded.SInvoke(this);
            }
        }

        protected override void OnDestroy()
        {
            ImgAsset = null;
            MatAsset = null;
            base.OnDestroy();
        }
    }
}