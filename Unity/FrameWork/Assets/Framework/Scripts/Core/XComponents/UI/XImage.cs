using UnityEngine;
using UnityEngine.UI;

namespace Framework.Core {
    public class XImage : Image
    {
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
        
        public void Load(string spritePath, string spriteName, string materilaPath, Callback<XImage> onLoaded = null)
        {
            int count = 0;
            Callback<XImage> callback = null;
            if (onLoaded != null) {
                callback = ximage => {
                    if (++count == 2) {
                        onLoaded(ximage);
                    }
                };
            }

            LoadSprite(spritePath, spriteName, callback);
            LoadMaterial(materilaPath, callback);
        }
        
        public void LoadSprite(string spritePath, string spriteName, Callback<XImage> onLoaded = null) {
            Assets.LoadAsync(spritePath).OnComplete += asset => {
                if (IsDestroyed()) {
                    return;
                }
                
                spName = spriteName;
                ImgAsset = asset;
                onLoaded?.Invoke(this);
            };
        }
        
        public void LoadMaterial(string materialPath, Callback<XImage> onLoaded = null) {
            Assets.LoadAsync(materialPath).OnComplete += asset => {
                if (IsDestroyed()) {
                    return;
                }
                
                MatAsset = asset;
                onLoaded?.Invoke(this);
            };
        }
        
        protected override void OnDestroy() {
            spName = "";
            ImgAsset = null;
            MatAsset = null;
            base.OnDestroy();
        }
    }
}