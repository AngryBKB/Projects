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
        
        public void LoadTexture(string texturePath, Callback<XRawImage> onLoaded = null, string materialPath = null) {
            //UnloadTexture();
            Assets.LoadAsync<Texture2D>(texturePath, asset => {
                TexAsset = asset;
                if (materialPath != null) {
                    LoadMaterial(materialPath, onLoaded);
                }
                else {
                    onLoaded?.Invoke(this);
                }
            });
        }
        
        public void LoadMaterial(string materialPath, Callback<XRawImage> onLoaded = null) {
            //UnloadMaterial();
            Assets.LoadAsync<Material>(materialPath, asset => {
                MatAsset = asset;
                onLoaded?.Invoke(this);
            });
        }

        protected override void OnDestroy() {
#if UNITY_EDITOR
            if (Application.isPlaying) {
                // UnloadTexture();
                // UnloadMaterial();
                TexAsset = null;
                MatAsset = null;
            }
#else
            // UnloadTexture();
            // UnloadMaterial();
            TexAsset = null;
            MatAsset = null;
#endif

            base.OnDestroy();
        }

    
        // public void UnloadTexture() {
        //     if (TexAsset != null) {
        //         //ResourceManager.Instance.UnloadAsset(texture);
        //         texture = null;
        //         color = Color.clear;
        //         TexAsset.Release();
        //         TexAsset = null;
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