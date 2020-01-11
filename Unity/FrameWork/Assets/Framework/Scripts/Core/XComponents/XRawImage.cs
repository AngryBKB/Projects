using UnityEngine;
using UnityEngine.UI;

namespace Framework.Core {
    public class XRawImage : RawImage {
        public void LoadTexture(string path, Callback<XRawImage> onLoaded = null) {
            ResourcesManager.LoadAssetAsync<Texture2D>(path, obj => {
                UnloadTexture();
            
                texture = (Texture) obj;
                color = texture != null ? Color.white : Color.clear;
                onLoaded?.Invoke(this);
            });
        }

        protected override void OnDestroy() {
            UnloadTexture();
            base.OnDestroy();
        }
    
        public void UnloadTexture() {
            if (texture != null) {
                ResourcesManager.Unload(texture);
                texture = null;
                color = Color.clear;
            }
        }
    }
}