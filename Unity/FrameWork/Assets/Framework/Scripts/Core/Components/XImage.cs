using UnityEngine;
using UnityEngine.UI;

public class XImage : Image {

    public void LoadImage(string path, Callback<XImage> onLoaded) {
        ResourcesManager.LoadAssetAsync<Sprite>(path, obj => {
            UnloadImage();

            color = Color.white;
            sprite = (Sprite) obj;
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