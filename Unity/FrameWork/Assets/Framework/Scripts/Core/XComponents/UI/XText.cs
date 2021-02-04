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

        public void Load(string fontPath, string materilaPath, Callback<XText> onLoaded = null)
        {
            int count = 0;
            Callback<XText> callback = null;
            if (onLoaded != null)
            {
                callback = xtext =>
                {
                    if (++count == 2)
                    {
                        onLoaded?.Invoke(xtext);
                    }
                };
            }

            LoadFont(fontPath, callback);
            LoadMaterial(materilaPath, callback);
        }
        
        public void LoadFont(string fontPath, Callback<XText> onLoaded = null) {
            Assets.LoadAsync<Font>(fontPath, asset => {
                FontAsset = asset;
                onLoaded?.Invoke(this);
            });
        }

        public void LoadMaterial(string materialPath, Callback<XText> onLoaded = null) {
            Assets.LoadAsync<Material>(materialPath, asset => {
                MatAsset = asset;
                onLoaded?.Invoke(this);
            });
        }
        
        protected override void OnDestroy() {
            FontAsset = null;
            MatAsset = null;
            base.OnDestroy();
        }
    }
}