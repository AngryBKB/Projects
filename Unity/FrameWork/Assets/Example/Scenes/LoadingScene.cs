using System;
using UnityEngine;

public class LoadingScene : Scene {
    private static bool isLoad = false;
    public override void Enter() {
        if (isLoad) {
            SceneManager.Instance.LoadScene(new TestScene());
            return;
        }

        Log.Debug("start loading");

        AssetBundle.UnloadAllAssetBundles(true);
        GameManager.Instance.AddCoroutine(Zip.Decompress(Application.streamingAssetsPath + "/AssetBundles.zip",
            Application.persistentDataPath + "/AssetBundles",
            (unzipSize, totalSize) => {
                if (unzipSize == totalSize) {
                    isLoad = true;
                    GameManager.Instance.Restart();
                }
            }));
    }
}