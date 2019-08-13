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
    CheckVersion,
    DownloadAsset,
    Error,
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

        yield return new WaitUntil(() => state == LauncherState.End);
        GameManager.Instance.StartGame();
    }

    private IEnumerator CheckCompressAssetBundle() {
        state = LauncherState.Compressing;
        text1.text = "解压";
        SetProgress(0);
        
        if (PlayerPrefs.GetString(isDecompressedAssetBundle, "False") != "True") {
            Log.Debug("Start Load AssetBundle Zip");
            
            var webRequest = UnityWebRequest.Get(PathHelper.AssetsZipPath);
            var operation = webRequest.SendWebRequest();
            while (!operation.isDone) {
                SetProgress(operation.progress);
            }

            byte[] bytes = webRequest.downloadHandler.data;
            webRequest.Dispose();
            
            Log.Debug("Start Decompress AssetBundle Zip");
            
            SetProgress(0);
            yield return Zip.Decompress(bytes, PathHelper.AssetsRootPath, OnAssetBundleCompressing, PathHelper.AssetsZipPassword);
        }
        
        SetProgress(1);
        yield return null;
    }

    private IEnumerator CheckHotUpdateAssetBundle() {
#if UNITY_EDITOR
        if (!GameManager.Instance.checkHotUpdate) {
            state = LauncherState.End;
            yield break;
        }
#endif
        
        text1.text = "检查更新";
        SetProgress(0);

#if !UNITY_EDITOR
        CheckInternet();
        yield return new WaitUntil(() => Application.internetReachability != NetworkReachability.NotReachable);
#endif

        state = LauncherState.CheckVersion;
        string version = File.ReadAllText(PathHelper.AppVersionPath);
        int localAppVersion = int.Parse(version.Split(':')[1]);

        var webRequest = UnityWebRequest.Get(PathHelper.AppVersionServerPath);
        webRequest.timeout = 2;
        yield return webRequest.SendWebRequest();

        SetProgress(0.5f);
        
        if (CheckRequestError(webRequest, () => StartCoroutine(CheckHotUpdateAssetBundle()))) {
            yield break;
        }

        version = webRequest.downloadHandler.text;
        webRequest.Dispose();

        int serverAppVersion = int.Parse(version.Split(':')[1]);
        SetProgress(1);

        if (localAppVersion == serverAppVersion) {
            Log.Debug("[Launcher] version一致，跳过更新");
            state = LauncherState.End;
            yield break;
        }

        Log.Debug("[Launcher] version不一致，更新资源");
        text1.text = "下载资源";
        SetProgress(0);
        
        webRequest = UnityWebRequest.Get(PathHelper.AssetBundleMD5FileServerPath);
        webRequest.timeout = 5;
        yield return webRequest.SendWebRequest();
        
        if (CheckRequestError(webRequest, () => StartCoroutine(CheckHotUpdateAssetBundle()))) {
            yield break;
        }

        byte[] serverData = webRequest.downloadHandler.data;
        byte[] localData = File.ReadAllBytes(PathHelper.AssetBundleMD5FilePath);
        webRequest.Dispose();

        Queue<DownLoadFileInfo> needDownLoadFiles = CompareFiles(localData, serverData, out var totalSize);
        if (needDownLoadFiles.Count == 0) {
            Log.Warning("没有可更新的资源");
            state = LauncherState.End;
            yield break;
        }

        string content = "发现需要更新的资源，大小" + (totalSize / 1048576f).ToString("F1") + "M\n是否更新？（请确保Wifi环境下更新！）";
        ShowTip(content, () => state = LauncherState.DownloadAsset);
        
        yield return new WaitUntil(() => state == LauncherState.DownloadAsset);
        yield return DownLoadABFiles(needDownLoadFiles, totalSize);

        File.WriteAllBytes(PathHelper.AssetBundleMD5FilePath, serverData);
        
        yield return new WaitUntil(() => state == LauncherState.End);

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

    private static Queue<DownLoadFileInfo> CompareFiles(byte[] localData, byte[] serverData, out int size) {
        size = 0;
        Queue<DownLoadFileInfo> needDownLoadFiles = new Queue<DownLoadFileInfo>();
        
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
                needDownLoadFiles.Enqueue(serverFile);
                size += serverFile.size;
            }
        }
        
        return needDownLoadFiles;
    }

    private void CheckInternet() {
        if (Application.internetReachability == NetworkReachability.NotReachable) {
            ShowTip("检测更新失败，请检查网络连接是否正常！\n是否重试？", CheckInternet);
        }
    }

    private IEnumerator DownLoadABFiles(Queue<DownLoadFileInfo> files, int totalSize, int maxDoneCount = 3) {
        text1.text = "下载资源";
        SetProgress(0);

        state = LauncherState.DownloadAsset;

        float downedSize = 0;
        Queue<DownLoadFileInfo> errorFiles = new Queue<DownLoadFileInfo>();
        while (files.Count > 0) {
            var file = files.Dequeue();
            
            if (file.downedCount > maxDoneCount) {
                errorFiles.Enqueue(file);
                continue;
            }
            
            file.downedCount++;
            string url = Path.Combine(PathHelper.AssetBundleServerPath, file.name);
            var webRequest = UnityWebRequest.Get(url);
            webRequest.timeout = 5;
            var operation = webRequest.SendWebRequest();
            while (!operation.isDone) {
                SetProgress((downedSize + webRequest.downloadedBytes) / totalSize);
                yield return null;
            }

            if (CheckRequestError(webRequest,
                () => StartCoroutine(DownLoadABFiles(files, totalSize - (int)downedSize, maxDoneCount)))) {
                yield break;   
            }

            byte[] data = webRequest.downloadHandler.data;
            webRequest.Dispose();

            var md5 = MD5.Value(data);
            if (md5 != file.md5) {
                Log.Error("[Launcher] down load file failed: " + file.name);
                files.Enqueue(file);
                continue;
            }
            
            string path = Path.Combine(PathHelper.AssetBundleRootPath, file.name);
            string directory = path.Substring(0, path.LastIndexOf('/'));
            Directory.CreateDirectory(directory);
            File.WriteAllBytes(path, data);
            
            downedSize += file.size;
            SetProgress(downedSize / totalSize);
            
            Log.Debug("[Launcher] down loaded file: " + file.name);
        }

        if (errorFiles.Count > 0) {
            ShowTip("资源下载失败，前检查网络是否正常！\n是否重试？", 
                () => StartCoroutine(DownLoadABFiles(errorFiles, totalSize - (int)downedSize, maxDoneCount + 3)));
            yield break;
        }

        state = LauncherState.End;
        SetProgress(1);
        yield return null;
    }

    private bool CheckRequestError(UnityWebRequest webRequest, Callback onError) {
        if (webRequest.isNetworkError) {
            Log.Debug("[Launcher] web request error: " + webRequest.error);
            state = LauncherState.Error;
            webRequest.Dispose();
            ShowTip("下载资源失败，请检查网络连接是否正常！\n是否重试？", onError);
            return true;
        }
        
        return false;
    }

    private void ShowTip(string content, Callback onOk) {
        tipTxt.text = content;
        tipGo.SetActive(true);
        
        sureBtn.onClick.AddListener(() => {
            HideTip();
            onOk?.Invoke();
        });
    }

    private void HideTip() {
        tipGo.SetActive(false);
        sureBtn.onClick.RemoveAllListeners();
    }

    private void SetProgress(float progress) {
        text.text = progress.ToString("0.0%");
    }

    private class DownLoadFileInfo {
        public string name;
        public string md5;
        public int size;
        public int downedCount;
    }
}