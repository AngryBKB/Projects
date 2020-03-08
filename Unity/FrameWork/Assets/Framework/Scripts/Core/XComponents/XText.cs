using UnityEngine;
using UnityEngine.UI;

namespace Framework.Core {
    public class XText : Text {
        public void Load(string fontPath, Callback<XText> onLoaded = null, string materialPath = null) {
            UnloadFont();
            ResourcesManager.Instance.LoadAssetAsync<Font>(fontPath, fnt => {
                font = (Font) fnt;

                if (materialPath != null) {
                    UnloadMaterial();
                    ResourcesManager.Instance.LoadAssetAsync<Material>(materialPath, mat => {
                        material = (Material) mat;
                        onLoaded?.Invoke(this);
                    });
                }
                else {
                    onLoaded?.Invoke(this);
                }
            });
        }
        
        protected override void OnDestroy() {
#if UNITY_EDITOR
            if (Application.isPlaying) {
                UnloadFont();
                UnloadMaterial();
            }
#else
            UnloadFont();
            UnloadMaterial();
#endif
            
            base.OnDestroy();
        }

        public void UnloadFont() {
            if (font != null) {
                ResourcesManager.Instance.UnloadAsset(font);
                font = null;
            }
        }
        
        public void UnloadMaterial() {
            if (material != null) {
                ResourcesManager.Instance.UnloadAsset(material);
                material = null;
            }
        }
    }
}