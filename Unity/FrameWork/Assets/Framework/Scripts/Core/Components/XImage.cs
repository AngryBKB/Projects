using UnityEngine;
using UnityEngine.UI;

public class XImage : Image {

    public void LoadImage(string path, Callback<XImage> onLoaded) {
        ResourcesManager.LoadAssetAsync<Sprite>(path, obj => {
            UnloadAsset();
            
            sprite = (Sprite) obj;
            onLoaded?.Invoke(this);
        });
    }

    protected override void OnDestroy() {
        UnloadAsset();
        
        base.OnDestroy();
    }

    public void UnloadAsset() {
        if (sprite != null) {
            ResourcesManager.Unload(sprite);
            sprite = null;
        }
    }
}