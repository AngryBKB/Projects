using UnityEngine;
using UnityEngine.UI;

public class XImage : Image {

    public void LoadImage(string path, Callback<XImage> onLoaded) {
        ResourcesManager.LoadAssetAsync<Sprite>(path, obj => {
            UnloadImag();
            
            sprite = (Sprite) obj;
            onLoaded?.Invoke(this);
        });
    }

    protected override void OnDestroy() {
        UnloadImag();
        
        base.OnDestroy();
    }

    public void UnloadImag() {
        if (sprite != null) {
            ResourcesManager.Unload(sprite);
            sprite = null;
        }
    }
}