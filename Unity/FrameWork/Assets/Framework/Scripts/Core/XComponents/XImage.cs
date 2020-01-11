using UnityEngine;
using UnityEngine.UI;

namespace Framework.Core {
    public class XImage : Image {
        public void LoadImage(string path, Callback<XImage> onLoaded = null) {
            ResourcesManager.LoadAssetAsync<Sprite>(path, obj => {
                UnloadImage();

                sprite = (Sprite) obj;
                color = sprite != null ? Color.white : Color.clear;
                onLoaded?.Invoke(this);
            });
        }

        protected override void OnDestroy() {
            UnloadImage();
            base.OnDestroy();
        }

        public void UnloadImage() {
            if (sprite != null) {
                ResourcesManager.Unload(sprite);
                sprite = null;
                color = Color.clear;
            }
        }
    }
}