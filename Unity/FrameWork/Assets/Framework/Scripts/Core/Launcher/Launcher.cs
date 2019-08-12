using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public enum LauncherState {
    None,
    Compressing,
    DownloadAsset,
    End
}

public class Launcher : MonoBehaviour {
    private const string isDecompressedAssetBundle = "isDecompressedAssetBundle";
    
    private Text text;
    private Text text1;

    private GameObject tipGo;
    private Text tipTxt;
    private Button cancelBtn;
    private Button sureBtn;

    public LauncherState state { get; private set; }

    private void Awake() {
        text = transform.Find("Text").GetComponent<Text>();
        text1 = transform.Find("Text1").GetComponent<Text>();

        tipGo = transform.Find("Image").gameObject;
        tipTxt = transform.Find("Image/Text").GetComponent<Text>();
        cancelBtn = transform.Find("Image/CancelBtn").GetComponent<Button>();
        sureBtn = transform.Find("Image/SureBtn").GetComponent<Button>();

        HideTip();
        state = LauncherState.None;
        
        cancelBtn.onClick.AddListener(() => {
#if UNITY_EDITOR
            EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        });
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
        state = LauncherState.Compressing;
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
#if UNITY_EDITOR
        if (!GameManager.Instance.checkHotUpdate) {
            yield break;
        }
#endif
        
        text1.text = "检查更新";
        SetProgress(0);

        CheckInternet();

        while (Application.internetReachability == NetworkReachability.NotReachable) {
            yield return null;
        }

        string version = File.ReadAllText(PathHelper.AppVersionPath);
        int localAppVersion = int.Parse(version.Split(':')[1]);

        var webRequest = UnityWebRequest.Get(PathHelper.AppVersionServerPath);
        yield return webRequest.SendWebRequest();

        SetProgress(0.5f);

        version = webRequest.downloadHandler.text;
        webRequest.Dispose();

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

        string content = "发现需要更新的资源，大小" + (totalSize / 1048576f).ToString("F1") + "M\n是否更新？（请确保Wifi环境下更新！）";
        ShowTip(content, () => state = LauncherState.DownloadAsset);

        while (state != LauncherState.DownloadAsset) {
            yield return null;
        }

        yield return DownLoadABFiles(needDownLoadFiles, totalSize);

        //File.WriteAllBytes(PathHelper.AssetBundleMD5FilePath, serverData);

        state = LauncherState.End;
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

    private void CheckInternet() {
        if (Application.internetReachability == NetworkReachability.NotReachable) {
            ShowTip("检测资源失败，请检查网络连接是否通畅！", CheckInternet);
        }
    }

    private IEnumerator DownLoadABFiles(IEnumerable<DownLoadFileInfo> files, int totalSize) {
        text1.text = "下载资源";
        SetProgress(0);

        state = LauncherState.DownloadAsset;

        float downedSize = 0;
        foreach (var file in files) {
            string url = Path.Combine(PathHelper.AssetBundleServerPath, file.name);
            var webRequest = UnityWebRequest.Get(url);
            var operation = webRequest.SendWebRequest();
            while (!operation.isDone) {
                SetProgress((downedSize + webRequest.downloadedBytes) / totalSize);
                yield return null;
            }

            byte[] data = webRequest.downloadHandler.data;
            webRequest.Dispose();

            var md5 = MD5.Value(data);
            if (md5 != file.md5) {
                Log.Error("[Launcher] down load file failed: " + file.name);
                continue;
            }
            
            string path = Path.Combine(PathHelper.AssetBundleRootPath, file.name);
            string directory = path.Substring(0, path.LastIndexOf('/'));
            Directory.CreateDirectory(directory);
            File.WriteAllBytes(path, data);
            
            downedSize += file.size;
            SetProgress(downedSize / totalSize);
            
            Log.Warning("[Launcher] down load file: " + file.name);
        }

        SetProgress(1);
        yield return null;
    }

    private void ShowTip(string content, Callback onOk) {
        tipTxt.text = content;
        tipGo.SetActive(true);
        
        sureBtn.onClick.RemoveAllListeners();
        sureBtn.onClick.AddListener(() => {
            HideTip();
            onOk?.Invoke();
        });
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