using UnityEngine;
using UnityEngine.UI;

namespace Framework.Core {
    public class XImage : Image {
        public void Load(string spritePath, string spriteName, Callback<XImage> onLoaded = null, string materialPath = null) {
            UnloadImage();
            ResourcesManager.Instance.LoadSubAssetAsync<Sprite>(spritePath, spriteName, spr => {
                sprite = (Sprite) spr;
                color = sprite != null ? Color.white : Color.clear;
                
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
                UnloadImage();
                UnloadMaterial();
            }
#else
            UnloadImage();
            UnloadMaterial();
#endif
            
            base.OnDestroy();
        }

        public void UnloadImage() {
            if (sprite != null) {
                ResourcesManager.Instance.UnloadAsset(sprite);
                sprite = null;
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