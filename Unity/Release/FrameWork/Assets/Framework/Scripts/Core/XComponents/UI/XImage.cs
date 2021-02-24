using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

namespace Framework.Core {
    public class XImage : Image {
        private string spName;
        
        private Asset imgAsset;
        public Asset ImgAsset {
            get { return imgAsset; }
            set {
                imgAsset?.Release();
        
                imgAsset = value;
                sprite = imgAsset?.GetSprite(spName);
                color = sprite == null ? Color.clear : Color.white;
            }
        }

        private Asset matAsset;
        public Asset MatAsset {
            get { return matAsset; }
            set {
                matAsset?.Release();
                
                matAsset = value;
                material = matAsset?.material;
            }
        }
        
        public async UniTask Load(string spritePath, string spriteName, string materilaPath, Callback<XImage> onLoaded = null) {
            await (LoadSprite(spritePath, spriteName), LoadMaterial(materilaPath));
            if (IsDestroyed()) {
                return;
            }
            
            onLoaded?.Invoke(this);
        }
        
        public async UniTask LoadSprite(string spritePath, string spriteName, Callback<XImage> onLoaded = null) {
            var asset = await Assets.LoadTask(spritePath);
            if (IsDestroyed()) {
                return;
            }

            spName = spriteName;
            ImgAsset = asset;
            onLoaded?.Invoke(this);
        }
        
        public async UniTask LoadMaterial(string materialPath, Callback<XImage> onLoaded = null) {
            var asset = await Assets.LoadTask(materialPath);
            if (IsDestroyed()) {
                return;
            }

            MatAsset = asset;
            onLoaded?.Invoke(this);
        }
        
        protected override void OnDestroy() {
            spName = "";
            ImgAsset = null;
            MatAsset = null;
            base.OnDestroy();
        }
    }
}