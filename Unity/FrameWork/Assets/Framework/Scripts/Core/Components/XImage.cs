using UnityEngine;
using UnityEngine.UI;

public class XImage : Image {

    public void LoadImage(string path, Callback<XImage> onLoaded) {
        ResourcesManager.LoadAssetAsync<Sprite>(path, obj => {
            UnLoadAsset();
            
            sprite = (Sprite) obj;
            onLoaded?.Invoke(this);
        });
    }

    protected override void OnDestroy() {
        UnLoadAsset();
        
        base.OnDestroy();
    }

    public void UnLoadAsset() {
        if (sprite != null) {
            ResourcesManager.Unload(sprite);
            sprite = null;
        }
    }
}