using UnityEngine;
using UnityEngine.UI;

namespace Framework.Core {
    public class XImage : Image {
        private string spName;
        
        private Asset imgAsset;
        // public Asset ImgAsset {
        //     get { return imgAsset; }
        //     set {
        //         imgAsset?.Release();
        //
        //         imgAsset = value;
        //         sprite = imgAsset?.GetSprite(spName);
        //         color = sprite == null ? Color.clear : Color.white;
        //     }
        // }

        public Asset GetImgAsset() {
            return imgAsset;
        }

        public void SetImgAsset(Asset asset, string spriteName = "") {
            imgAsset?.Release();

            imgAsset = asset;
            spName = spriteName;
            sprite = imgAsset?.GetSprite(spriteName);
            color = sprite == null ? Color.clear : Color.white;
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
        
        public void LoadSprite(string spritePath, string spriteName, Callback<XImage> onLoaded = null, string materialPath = null) {
            //UnloadImage();
            Assets.LoadAsync<Sprite>(spritePath, asset => {
                SetImgAsset(asset, spriteName);
                
                if (materialPath != null) {
                    LoadMaterial(materialPath, onLoaded);
                }
                else {
                    onLoaded?.Invoke(this);
                }
            });
        }
        
        public void LoadMaterial(string materialPath, Callback<XImage> onLoaded = null) {
            //UnloadMaterial();
            Assets.LoadAsync<Material>(materialPath, asset => {
                MatAsset = asset;
                onLoaded?.Invoke(this);
            });
        }
        
        protected override void OnDestroy() {
#if UNITY_EDITOR
            if (Application.isPlaying) {
                // UnloadImage();
                // UnloadMaterial();
                SetImgAsset(null);
                MatAsset = null;
            }
#else
            // UnloadImage();
            // UnloadMaterial();
            SetImgAsset(null);
            MatAsset = null;
#endif
            
            base.OnDestroy();
        }

        // public void UnloadImage() {
        //     if (sprite != null) {
        //         ResourceManager.Instance.UnloadAsset(sprite);
        //         sprite = null;
        //         color = Color.clear;
        //     }
        // }
        //
        // public void UnloadMaterial() {
        //     if (material != null) {
        //         ResourceManager.Instance.UnloadAsset(material);
        //         material = null;
        //     }
        // }
    }
}