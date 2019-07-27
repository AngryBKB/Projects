using UnityEngine;
using UnityEngine.UI;

public class XRawImage : RawImage {

    public void LoadTexture(string path, Callback<XRawImage> onLoaded) {
        ResourcesManager.LoadAssetAsync<Texture>(path, obj => {
            UnLoadAsset();
            
            texture = (Texture) obj;
            onLoaded?.Invoke(this);
        });
    }

    protected override void OnDestroy() {
        UnLoadAsset();
        
        base.OnDestroy();
    }
    
    public void UnLoadAsset() {
        if (texture != null) {
            ResourcesManager.Unload(texture);
            texture = null;
        }
    }
}