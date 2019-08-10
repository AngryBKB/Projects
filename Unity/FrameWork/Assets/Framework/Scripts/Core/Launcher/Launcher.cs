using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class Launcher : MonoBehaviour {
    private const string isDecompressedAssetBundle = "isDecompressedAssetBundle";
    
    private Text text;
    private Text text1;

    private GameObject tipGo;
    private Text tipTxt;
    private Button cancelBtn;
    private Button sureBtn;

    private bool isDownLoad;

    private void Awake() {
        text = transform.Find("Text").GetComponent<Text>();
        text1 = transform.Find("Text1").GetComponent<Text>();

        tipGo = transform.Find("Image").gameObject;
        tipTxt = transform.Find("Image/Text").GetComponent<Text>();
        cancelBtn = transform.Find("Image/CancelBtn").GetComponent<Button>();
        sureBtn = transform.Find("Image/SureBtn").GetComponent<Button>();
        
        cancelBtn.onClick.AddListener(() => {
            isDownLoad = false;
#if UNITY_EDITOR
            EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        });
        
        sureBtn.onClick.AddListener(() => {
            HideTip();
            isDownLoad = true;
        });

        HideTip();
        isDownLoad = false;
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
        text1.text = "解压";
        SetProgress(0);
        if (PlayerPrefs.GetString(isDecompressedAssetBundle, "False") == "True") {
            SetProgress(1);
        }
        else {
            Log.Debug("Start Decompress AssetBundle");
            yield return Zip.Decompress(PathHelper.AssetsZipPath, PathHelper.AssetsRootPath, OnAssetBundleCompressing, PathHelper.AssetsZipPassword);
        }
        
        yield return null;
    }

    private IEnumerator CheckHotUpdateAssetBundle() {
        // TODO

        text1.text = "检查更新";
        SetProgress(0);
        
        string version = File.ReadAllText(PathHelper.AppVersionPath);
        int localAppVersion = int.Parse(version.Split(':')[1]);

        var webRequest = UnityWebRequest.Get(PathHelper.AppVersionServerPath);
        yield return webRequest.SendWebRequest();

        SetProgress(0.5f);

        version = webRequest.downloadHandler.text;
        webRequest.Dispose();
        Log.Error("version: " + version);
        int serverAppVersion = int.Parse(version.Split(':')[1]);
        SetProgress(1);

        if (localAppVersion == serverAppVersion) {
            Log.Debug("version一致，跳过更新");
            yield break;
        }

        Log.Debug("version不一致，更新资源");
        text1.text = "下载资源";
        SetProgress(0);
        
        webRequest = UnityWebRequest.Get(PathHelper.AssetBundleMD5FileServerPath);
        yield return webRequest.SendWebRequest();
        
        byte[] serverData = webRequest.downloadHandler.data;
        byte[] localData = File.ReadAllBytes(PathHelper.AssetBundleMD5FilePath);
        webRequest.Dispose();

        List<DownLoadFileInfo> needDownLoadFiles = CompareFiles(localData, serverData, out var totalSize);
        if (needDownLoadFiles.Count == 0) {
            Log.Warning("没有可更新的资源");
            yield break;
        }

        ShowTip(totalSize);

        while (!isDownLoad) {
            yield return null;
        }

        yield return DownLoadFiles(needDownLoadFiles, totalSize);
        
        //File.WriteAllBytes(PathHelper.AssetBundleMD5FilePath, serverData);

        SetProgress(1);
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
            float progress = (float) unzipSize / totalSize;
            SetProgress(progress);
        }
    }

    private static List<DownLoadFileInfo> CompareFiles(byte[] localData, byte[] serverData, out int size) {
        size = 0;
        List<DownLoadFileInfo> needDownLoadFiles = new List<DownLoadFileInfo>();
        
        Dictionary<string, DownLoadFileInfo> localFiles = new Dictionary<string, DownLoadFileInfo>();
        var binaryBuffer = new BinaryBuffer(localData);
        while (binaryBuffer.CanRead()) {
            var info = new DownLoadFileInfo {
                name = binaryBuffer.ReadString(), md5 = binaryBuffer.ReadString(), size = binaryBuffer.ReadInt()
            };
            
            localFiles.Add(info.name, info);
        }
        
        List<DownLoadFileInfo> serverFiles = new List<DownLoadFileInfo>();
        binaryBuffer.Reset(serverData);
        while (binaryBuffer.CanRead()) {
            var info = new DownLoadFileInfo {
                name = binaryBuffer.ReadString(), md5 = binaryBuffer.ReadString(), size = binaryBuffer.ReadInt()
            };
            
            serverFiles.Add(info);
        }
        
        foreach (var serverFile in serverFiles) {
            if (!localFiles.ContainsKey(serverFile.name) || localFiles[serverFile.name].md5 != serverFile.md5) {
                needDownLoadFiles.Add(serverFile);
                size += serverFile.size;
            }
        }
        
        return needDownLoadFiles;
    }

    private IEnumerator DownLoadFiles(List<DownLoadFileInfo> files, int totalSize) {
        SetProgress(0);

        float downedSize = 0;
        foreach (var file in files) {
            string url = Path.Combine(PathHelper.AssetBundleServerPath, file.name);
            var webRequest = UnityWebRequest.Get(url);
            yield return webRequest.SendWebRequest();

            byte[] data = webRequest.downloadHandler.data;
            webRequest.Dispose();
            
            string path = Path.Combine(PathHelper.AssetBundleRootPath, file.name);
            string directory = path.Substring(0, path.LastIndexOf('/'));
            Directory.CreateDirectory(directory);
            File.WriteAllBytes(path, data);
            
            downedSize += file.size;
            SetProgress(downedSize / totalSize);

            Log.Debug("down load file: " + file.name);
        }

        SetProgress(1);
        yield return null;
    }

    private void ShowTip(int size) {
        tipTxt.text = "发现需要更新的资源，大小" + (size / 1048576f).ToString(".0") + "M\n是否更新？";
        tipGo.SetActive(true);
    }

    private void HideTip() {
        tipGo.SetActive(false);
    }

    private void SetProgress(float progress) {
        text.text = progress.ToString("0.0%");
    }

    private class DownLoadFileInfo {
        public string name;
        public string md5;
        public int size;
    }
}