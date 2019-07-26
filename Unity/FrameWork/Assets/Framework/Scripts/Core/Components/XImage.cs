using UnityEngine;
using UnityEngine.UI;

public class XImage : Image {

    public void LoadImage(string path) {
        ResourcesManager.LoadAssetAsync<Sprite>(path, obj => {
            if (sprite != null) {
                ResourcesManager.Unload(sprite);
            }
            
            sprite = (Sprite) obj;
        });
    }
}