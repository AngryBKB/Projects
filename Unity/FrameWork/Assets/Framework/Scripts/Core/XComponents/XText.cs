using UnityEngine;
using UnityEngine.UI;

namespace Framework.Core {
    public class XText : Text {

        public void LoadFont(string path, Callback<XText> onLoaded = null) {
            ResourcesManager.LoadAssetAsync<Font>(path, obj => {
                UnloadFont();

                font = (Font) obj;
                onLoaded?.Invoke(this);
            });
        }

        protected override void OnDestroy() {
            UnloadFont();
            base.OnDestroy();
        }

        public void UnloadFont() {
            if (font != null) {
                ResourcesManager.Unload(font);
                font = null;
            }
        }
    }
}