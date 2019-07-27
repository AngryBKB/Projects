using UnityEngine;
using UnityEngine.UI;

public class XText : Text {

    public void LoadFont(string path, Callback<XText> onLoaded) {
        ResourcesManager.LoadAssetAsync<Font>(path, obj => {
            UnloadAsset();

            font = (Font) obj;
            onLoaded?.Invoke(this);
        });
    }

    protected override void OnDestroy() {
        UnloadAsset();
        
        base.OnDestroy();
    }

    public void UnloadAsset() {
        if (font != null) {
            ResourcesManager.Unload(font);
            font = null;
        }
    }
}