using UnityEngine;
using UnityEngine.UI;

public class Launcher : MonoBehaviour {
    private Text text;
    private void Awake() {
        if (PlayerPrefs.GetString("isFirstLauncherGame") == "False") {
            GameManager.Instance.StartGame();
            return;
        }

        Log.Debug("Start loading");

        text = transform.Find("Text").GetComponent<Text>();
        text.text = "0.0%";
        StartCoroutine(Zip.Decompress(PathHelper.AssetBundleZipPath,
            PathHelper.AssetBundleRootPath,
            (unzipSize, totalSize, loaded) => {
                float progess = (float) unzipSize / totalSize;
                text.text = progess.ToString("0.0%");
                
                if (loaded) {
                    //PlayerPrefs.SetString("isFirstLauncherGame", "False");
                    GameManager.Instance.StartGame();
                    Destroy(gameObject);
                }
            }));
    }
}