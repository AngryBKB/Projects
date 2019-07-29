using UnityEngine;
using UnityEngine.UI;

public class XRawImage : RawImage {

    public void LoadTexture(string path, Callback<XRawImage> onLoaded) {
        ResourcesManager.LoadAssetAsync<Texture>(path, obj => {
            UnloadTexture();
            
            color = Color.white;
            texture = (Texture) obj;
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