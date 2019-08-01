using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class Launcher : MonoBehaviour {
    private const string isDecompressedAssetBundle = "isDecompressedAssetBundle";
    
    private Text text;
    private void Start() {
        //PlayerPrefs.DeleteAll();
        text = transform.Find("Text").GetComponent<Text>();
        SetProgress(0);
        
        StartCoroutine(CheckAssetBundle());
    }
    
    private IEnumerator CheckAssetBundle() {
        if (PlayerPrefs.GetString(isDecompressedAssetBundle, "False") == "True") {
            DecompressAssetBundleComplete();
        }
        else {
            Log.Debug("Start Decompress AssetBundle");
            yield return Zip.Decompress(PathHelper.AssetBundleZipPath, PathHelper.AssetBundleRootPath, OnAssetBundleCompressing);
        }

        yield return null;
    }

    private void OnAssetBundleCompressing(long unzipSize, long totalSize, bool completed) {
        float progess = (float) unzipSize / totalSize;
        SetProgress(progess);
                
        if (completed) {
            PlayerPrefs.SetString(isDecompressedAssetBundle, "True");
            DecompressAssetBundleComplete();
        }
    }

    private void DecompressAssetBundleComplete() {
        Log.Debug("Decompress AssetBundle completed!");
        
        SetProgress(1);
        
        
        // TODO
        DestroyImmediate(gameObject);
        GameManager.Instance.StartGame();
    }

    private void SetProgress(float progress) {
        text.text = progress.ToString("0.0%");
    }
}