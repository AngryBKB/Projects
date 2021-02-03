using UnityEngine;
using UnityEngine.UI;

namespace Framework.Core {
    public class XText : Text {
        private Asset fontAsset;

        public Asset FontAsset {
            get { return fontAsset; }
            set {
                fontAsset?.Release();

                fontAsset = value;
                font = fontAsset?.font;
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
        
        public void LoadFont(string fontPath, Callback<XText> onLoaded = null, string materialPath = null) {
            //UnloadFont();
            Assets.LoadAsync<Font>(fontPath, asset => {
                FontAsset = asset;

                if (materialPath != null) {
                    LoadMaterial(materialPath, onLoaded);
                }
                else {
                    onLoaded?.Invoke(this);
                }
            });
        }

        public void LoadMaterial(string materialPath, Callback<XText> onLoaded = null) {
            //UnloadMaterial();
            Assets.LoadAsync<Material>(materialPath, asset => {
                MatAsset = asset;
                onLoaded?.Invoke(this);
            });
        }
        
        protected override void OnDestroy() {
#if UNITY_EDITOR
            if (Application.isPlaying) {
                // UnloadFont();
                // UnloadMaterial();
                FontAsset = null;
                MatAsset = null;
            }
#else
            // UnloadFont();
            // UnloadMaterial();
            FontAsset = null;
            MatAsset = null;
#endif
            
            base.OnDestroy();
        }

        // public void UnloadFont() {
        //     if (fontAsset != null) {
        //         //ResourceManager.Instance.UnloadAsset(font);
        //         font = null;
        //         fontAsset.Release();
        //         fontAsset = null;
        //     }
        // }
        //
        // public void UnloadMaterial() {
        //     if (matAsset != null) {
        //         material = null;
        //         matAsset.Release();
        //         matAsset = null;
        //         //ResourceManager.Instance.UnloadAsset(material);
        //     }
        // }
    }
}