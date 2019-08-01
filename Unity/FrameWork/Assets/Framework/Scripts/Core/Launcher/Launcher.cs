using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class Launcher : MonoBehaviour {
    private const string isDecompressedAssetBundle = "isDecompressedAssetBundle";
    
    private Text text;

    private void Awake() {
        text = transform.Find("Text").GetComponent<Text>();
    }

    private void Start() {
        SetProgress(0);
        StartCoroutine(CheckAssetBundle());
    }
    
    private IEnumerator CheckAssetBundle() {
        yield return CheckCompressAssetBundle();

        yield return CheckHotUpdateAssetBundle();

        yield return StartGame();
        
        yield return null;
    }

    private IEnumerator CheckCompressAssetBundle() {
        if (PlayerPrefs.GetString(isDecompressedAssetBundle, "False") == "True") {
            SetProgress(1);
        }
        else {
            Log.Debug("Start Decompress AssetBundle");
            yield return Zip.Decompress(PathHelper.AssetBundleZipPath, PathHelper.AssetBundleRootPath, OnAssetBundleCompressing);
        }
        
        yield return null;
    }

    private IEnumerator CheckHotUpdateAssetBundle() {
        // TODO
        yield return null;
    }

    private IEnumerator StartGame() {
        GameManager.Instance.StartGame();
        DestroyImmediate(gameObject);
        yield return null;
    }

    private void OnAssetBundleCompressing(long unzipSize, long totalSize, bool completed) {
        float progess = (float) unzipSize / totalSize;
        SetProgress(progess);
                
        if (completed) {
            Log.Debug("Decompress AssetBundle completed!");
            PlayerPrefs.SetString(isDecompressedAssetBundle, "True");
            SetProgress(1);
        }
    }

    private void SetProgress(float progress) {
        text.text = progress.ToString("0.0%");
    }
}