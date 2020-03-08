using UnityEngine;
using UnityEngine.UI;

namespace Framework.Core {
    public class XRawImage : RawImage {
        public void Load(string texturePath, Callback<XRawImage> onLoaded = null, string materialPath = null) {
            UnloadTexture();
            ResourcesManager.Instance.LoadAssetAsync<Texture2D>(texturePath, tex => {
                texture = (Texture) tex;
                color = texture != null ? Color.white : Color.clear;
                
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
                UnloadTexture();
                UnloadMaterial();
            }
#else
            UnloadTexture();
            UnloadMaterial();
#endif

            base.OnDestroy();
        }

    
        public void UnloadTexture() {
            if (texture != null) {
                ResourcesManager.Instance.UnloadAsset(texture);
                texture = null;
                color = Color.clear;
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