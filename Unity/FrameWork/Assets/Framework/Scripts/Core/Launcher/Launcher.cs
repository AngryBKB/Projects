using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class Launcher : MonoBehaviour {
    private const string isDecompressedAssetBundle = "isDecompressedAssetBundle";
    
    private Text text;
    private Text text1;

    private void Awake() {
        text = transform.Find("Text").GetComponent<Text>();
        text1 = transform.Find("Text1").GetComponent<Text>();
    }

    private void Start() {
        SetProgress(0);
        StartCoroutine(CheckAssetBundle());
    }
    
    private IEnumerator CheckAssetBundle() {
        yield return CheckCompressAssetBundle();

        yield return CheckHotUpdateAssetBundle();

        GameManager.Instance.StartGame();
    }

    private IEnumerator CheckCompressAssetBundle() {
        if (PlayerPrefs.GetString(isDecompressedAssetBundle, "False") == "True") {
            text1.text = "true";
            SetProgress(1);
        }
        else {
            text1.text = "false";
            Log.Debug("Start Decompress AssetBundle");
            yield return Zip.Decompress(PathHelper.AssetBundleZipPath, PathHelper.AssetBundleRootPath, OnAssetBundleCompressing, PathHelper.AssetBundleZipPassword);
        }

        PathHelper.CopyDirectory(Application.streamingAssetsPath + "/AppConfig", Application.persistentDataPath, @"^((?!\.meta).)*$");
        
        yield return null;
    }

    private IEnumerator CheckHotUpdateAssetBundle() {
        // TODO
//        var reader = File.OpenText(PathHelper.AppConfigVersionPath);
//        string temp = reader.ReadToEnd();
//        reader.Close();
//
//        int localVersoin = int.Parse(temp.Split(':').Last().Trim());
//        text1.text = localVersoin.ToString();
        
        yield return null;
    }

    private void OnAssetBundleCompressing(long unzipSize, long totalSize, bool completed) {
        if (completed) {
            Log.Debug("Decompress AssetBundle completed!");
            PlayerPrefs.SetString(isDecompressedAssetBundle, "True");
            PlayerPrefs.Save();
            SetProgress(1);
        }
        else {
            float progerss = (float) unzipSize / totalSize;
            SetProgress(progerss);
        }
    }

    private void SetProgress(float progress) {
        text.text = progress.ToString("0.0%");
    }
}