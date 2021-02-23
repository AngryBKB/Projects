using UnityEngine;
using UnityEngine.UI;

namespace Framework.Core {
    public class XRawImage : RawImage {
        private Asset texAsset;
        public Asset TexAsset {
            get { return texAsset; }
            set {
                texAsset?.Release();
                
                texAsset = value;
                texture = texAsset?.texture;
                color = texture == null ? Color.clear : Color.white;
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

        public void Load(string texturePath, string materilaPath, Callback<XRawImage> onLoaded = null) {
            int count = 0;
            Callback<XRawImage> callback = null;
            if (onLoaded != null) {
                callback = xRawImage => {
                    if (++count == 2) {
                        onLoaded(xRawImage);
                    }
                };
            }

            LoadTexture(texturePath, callback);
            LoadMaterial(materilaPath, callback);
        }
        
        public void LoadTexture(string texturePath, Callback<XRawImage> onLoaded = null) {
            Assets.LoadAsync(texturePath).OnComplete += asset => {
                if (IsDestroyed()) {
                    return;
                }
                
                TexAsset = asset;
                onLoaded?.Invoke(this);
            };
        }

        public void LoadMaterial(string materialPath, Callback<XRawImage> onLoaded = null) {
            Assets.LoadAsync(materialPath).OnComplete += asset => {
                if (IsDestroyed()) {
                    return;
                }
                
                MatAsset = asset;
                onLoaded?.Invoke(this);
            };
        }

        protected override void OnDestroy() {
            TexAsset = null;
            MatAsset = null;
            base.OnDestroy();
        }
        
    }
}