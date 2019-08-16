using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class Launcher : MonoBehaviour {
    private const string isDecompressedAssets = "isDecompressedAssets";
    
    private Text progressTxt;
    private Text descTxt;

    private GameObject tipGo;
    private Text tipTxt;
    private Button cancelBtn;
    private Button sureBtn;

    private RawImage bgImage;
    private AudioSource audioSource;
    
    private void Awake() {
        progressTxt = transform.Find("Text").GetComponent<Text>();
        descTxt = transform.Find("Text1").GetComponent<Text>();

        tipGo = transform.Find("Image").gameObject;
        tipTxt = transform.Find("Image/Text").GetComponent<Text>();
        cancelBtn = transform.Find("Image/CancelBtn").GetComponent<Button>();
        sureBtn = transform.Find("Image/SureBtn").GetComponent<Button>();
        bgImage = GetComponent<RawImage>();
        audioSource = GetComponent<AudioSource>();
        
        HideTip();
        
        cancelBtn.onClick.AddListener(() => {
#if UNITY_EDITOR
            EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        });

#if UNITY_EDITOR
        if (GameManager.Instance.useAssetBundle) {
            string launcherAB = PathHelper.AssetBundleRootPath + "/launcher";
            if (Directory.Exists(launcherAB)) {
                Log.Debug("[Launcher] load from AB");
                var assetBundle = AssetBundle.LoadFromFile(launcherAB + "/background");
                bgImage.texture = assetBundle.LoadAsset<Texture>("BackGround");
                assetBundle.Unload(false);
            
                assetBundle = AssetBundle.LoadFromFile(launcherAB + "/bgm");
                audioSource.clip = assetBundle.LoadAsset<AudioClip>("BGM");
                assetBundle.Unload(false);
            }
            else {
                Log.Debug("[Launcher] load from resources");
                bgImage.texture = Resources.Load<Texture>("Launcher/BackGround");
                audioSource.clip = Resources.Load<AudioClip>("Launcher/BGM");
            }
        }
        else {
            Log.Debug("[Launcher] load from resources");
            bgImage.texture = Resources.Load<Texture>("Launcher/BackGround");
            audioSource.clip = Resources.Load<AudioClip>("Launcher/BGM");
        }
#else
        string launcherAB = PathHelper.AssetBundleRootPath + "/launcher";
        if (Directory.Exists(launcherAB)) {
            Log.Debug("[Launcher] load from AB");
            var assetBundle = AssetBundle.LoadFromFile(launcherAB + "/background");
            bgImage.texture = assetBundle.LoadAsset<Texture>("BackGround");
            assetBundle.Unload(false);
            
            assetBundle = AssetBundle.LoadFromFile(launcherAB + "/bgm");
            audioSource.clip = assetBundle.LoadAsset<AudioClip>("BGM");
            assetBundle.Unload(false);
        }
        else {
            Log.Debug("[Launcher] load from resources");
            bgImage.texture = Resources.Load<Texture>("Launcher/BackGround");
            audioSource.clip = Resources.Load<AudioClip>("Launcher/BGM");
        }
#endif

        audioSource.Play();
    }

    private void Start() {
        SetProgress(0);
        CheckAssets();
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
        progressTxt.text = progress.ToString("0.0%");
    }

    private static void OnFinished() {
        GameManager.Instance.StartGame();
    }

    private void OnDestroy() {
        Resources.UnloadAsset(audioSource.clip);
        Resources.UnloadAsset(bgImage.texture);

        Resources.UnloadUnusedAssets();
    }

//----------------------------------------------------------
    private string localVersionData;
    private string serverVersionData;

    private byte[] localMD5FileData;
    private byte[] serverMD5FileData;

    private const int maxTryCount = 3;

    private void CheckAssets() {
        StartCoroutine(CompressAssets(OnCompressEnd));
    }

    private IEnumerator CompressAssets(Callback onCompressEnd) {
        descTxt.text = "检测本地资源";
        SetProgress(0);
        
        if (!Directory.Exists(PathHelper.AssetsRootPath) || PlayerPrefs.GetString(isDecompressedAssets) != "True") {
            Log.Debug("Start Load AssetBundle Zip");
            
            var webRequest = UnityWebRequest.Get(PathHelper.AssetsZipPath);
            var operation = webRequest.SendWebRequest();
            while (!operation.isDone) {
                SetProgress(operation.progress);
                yield return null;
            }

            byte[] bytes = webRequest.downloadHandler.data;
            webRequest.Dispose();
            
            Log.Debug("Start Decompress AssetBundle Zip");

            descTxt.text = "解压本地资源";
            SetProgress(0);
            
            yield return Zip.Decompress(bytes, PathHelper.AssetsRootPath, (unzip, total, completed) => {
                if (completed) {
                    Log.Debug("Decompress AssetBundle Completed!");
                    PlayerPrefs.SetString(isDecompressedAssets, "True");
                    PlayerPrefs.Save();
                    SetProgress(1);
                }
                else {
                    float progress = (float) unzip / total;
                    SetProgress(progress);
                }
            });
        }
        
        SetProgress(1);
        onCompressEnd();
    }

    private void OnCompressEnd() {
#if UNITY_EDITOR
        if (!GameManager.Instance.checkHotUpdate) {
            StartCoroutine(FakeUpateProgress(OnFinished));
            return;
        }
#endif
        
        StartCoroutine(CheckInternet(OnCheckInternetEnd));
    }

    private IEnumerator CheckInternet(Callback onCheckInternetEnd) {
        descTxt.text = "检测网络";
        if (Application.internetReachability == NetworkReachability.NotReachable) {
            yield return new WaitForSeconds(0.5f);
            ShowTip("检测更新失败，请检测网络连接是否正常！\n是否继续？", OnCompressEnd);
        }
        else {
            onCheckInternetEnd();
        }
    }

    private void OnCheckInternetEnd() {
        StartCoroutine(DownloadAppVersion(OnDownloadVersionEnd));
    }

    private IEnumerator DownloadAppVersion(Callback onDownloadVersionEnd) {
        descTxt.text = "检查更新";
        SetProgress(0);

        var webRequest = UnityWebRequest.Get(PathHelper.AppVersionServerPath);
        webRequest.timeout = 3;
        var operation = webRequest.SendWebRequest();
        
        while (!operation.isDone) {
            SetProgress(operation.progress);
            yield return null;
        }

        serverVersionData = webRequest.downloadHandler.text;
        webRequest.Dispose();

        if (string.IsNullOrEmpty(serverVersionData)) {
            ShowTip("获取资源更新失败，请检测网络连接是否正常！\n是否重试？", OnCheckInternetEnd);
            yield break;
        }
        
        localVersionData = File.ReadAllText(PathHelper.AppVersionPath);
        
        SetProgress(1);
        onDownloadVersionEnd();
    }

    private void OnDownloadVersionEnd() {
#if UNITY_EDITOR
        if (GameManager.Instance.forceHotUpdate) {
            Log.Debug("[Launcher] Force Hot Update!");
            ShowTip("[Launcher] Force Hot Update!", () => StartCoroutine(DownloadMD5File(OnDownloadMD5FileEnd)));
            return;
        }
#endif
        int localVersion = int.Parse(localVersionData.Split(':')[1]);
        int serverVersion = int.Parse(serverVersionData.Split(':')[1]);
        
        if (localVersion != serverVersion) {
            Log.Debug("[Launcher] version不一致，更新资源!");
            StartCoroutine(DownloadMD5File(OnDownloadMD5FileEnd));
        }
        else {
            Log.Debug("[Launcher] version一致，跳过更新!");
            StartCoroutine(FakeUpateProgress(OnFinished));
        }
    }

    private IEnumerator DownloadMD5File(Callback onDownloadMD5FileEnd) {
        descTxt.text = "下载资源";
        SetProgress(0);
        
        var webRequest = UnityWebRequest.Get(PathHelper.AssetBundleMD5FileServerPath);
        var operation = webRequest.SendWebRequest();
        while (!operation.isDone) {
            SetProgress(operation.progress);
            yield return null;
        }
        
        serverMD5FileData = webRequest.downloadHandler.data;
        localMD5FileData = File.ReadAllBytes(PathHelper.AssetBundleMD5FilePath);
        
        webRequest.Dispose();
        SetProgress(1);
        
        onDownloadMD5FileEnd();
    }

    private void OnDownloadMD5FileEnd() {
        var files = CompareFiles(serverMD5FileData, localMD5FileData, out var size);
        
        if (files.Count == 0) {
            Log.Warning("没有可更新的资源");
            StartCoroutine(FakeUpateProgress(OnDownloadABFilesEnd));
        }
        else {
            float showSize = Mathf.Max(0.01f, (size / 1048576f));
            string content = "发现需要更新的资源，大小" + showSize.ToString("F") + "M\n是否更新？（请确保Wifi环境下更新！）";
            ShowTip(content, () => DownloadAssets(files, size));
        }
    }
    
    private static Queue<DownloadFileInfo> CompareFiles(byte[] serverData, byte[] localData, out int size) {
        size = 0;
        Queue<DownloadFileInfo> needDownloadFiles = new Queue<DownloadFileInfo>();
        
        Dictionary<string, DownloadFileInfo> localFiles = new Dictionary<string, DownloadFileInfo>();
        var binaryBuffer = new BinaryBuffer(localData);
        while (binaryBuffer.CanRead()) {
            var info = new DownloadFileInfo {
                name = binaryBuffer.ReadString(), md5 = binaryBuffer.ReadString(), size = binaryBuffer.ReadInt()
            };
            
            localFiles.Add(info.name, info);
        }
        
        List<DownloadFileInfo> serverFiles = new List<DownloadFileInfo>();
        binaryBuffer.Reset(serverData);
        while (binaryBuffer.CanRead()) {
            var info = new DownloadFileInfo {
                name = binaryBuffer.ReadString(), md5 = binaryBuffer.ReadString(), size = binaryBuffer.ReadInt()
            };
            
            serverFiles.Add(info);
        }
        
        foreach (var serverFile in serverFiles) {
            if (!localFiles.ContainsKey(serverFile.name) || localFiles[serverFile.name].md5 != serverFile.md5) {
                needDownloadFiles.Enqueue(serverFile);
                size += serverFile.size;
            }
        }
        
        return needDownloadFiles;
    }

    private void DownloadAssets(Queue<DownloadFileInfo> files, int size) {
        StartCoroutine(DownloadABFiles(files, size, OnDownloadABFilesEnd));
    }

    private IEnumerator DownloadABFiles(Queue<DownloadFileInfo> files, int totalSize, Callback onDownloadABFilesEnd) {
        descTxt.text = "下载资源";
        SetProgress(0);

        float downedSize = 0;
        Queue<DownloadFileInfo> errorFiles = new Queue<DownloadFileInfo>();
        while (files.Count > 0) {
            var file = files.Dequeue();
            
            if (file.downedCount >= maxTryCount) {
                file.downedCount = 0;
                errorFiles.Enqueue(file);
                continue;
            }
            
            file.downedCount++;
            string url = Path.Combine(PathHelper.AssetBundleServerPath, file.name);
            var webRequest = UnityWebRequest.Get(url);
            webRequest.timeout = 3;
            var operation = webRequest.SendWebRequest();
            
            while (!operation.isDone) {
                SetProgress((downedSize + webRequest.downloadedBytes) / totalSize);
                yield return null;
            }

            byte[] data = webRequest.downloadHandler.data;
            webRequest.Dispose();
            
            if (data == null || MD5.Value(data) != file.md5) {
                Log.Error("[Launcher] down load file failed: " + file.name);
                files.Enqueue(file);
                continue;
            }
            
            string path = Path.Combine(PathHelper.AssetBundleRootPath, file.name);
            IOHelper.WriteAllBytes(path, data);
            
            downedSize += file.size;
            SetProgress(downedSize / totalSize);
            
            Log.Debug("[Launcher] down loaded file: " + file.name);
        }

        if (errorFiles.Count > 0) {
            ShowTip("部分资源下载失败，请检查网络连接是否正常！\n是否重试？", 
                () => DownloadAssets(errorFiles, totalSize - (int)downedSize));
        }
        else {
            SetProgress(1);
            onDownloadABFilesEnd();
        }
    }

    private void OnDownloadABFilesEnd() {
        File.WriteAllText(PathHelper.AppVersionPath, serverVersionData);
        File.WriteAllBytes(PathHelper.AssetBundleMD5FilePath, serverMD5FileData);
        OnFinished();
    }

    private IEnumerator FakeUpateProgress(Callback onFakeUpdateProgressEnd) {
        Log.Warning("Fake Update Progress");

        int count = 0;
        float final = Application.targetFrameRate;
        while (count <= final) {
            SetProgress(count / final);
            count++;
            yield return null;
        }
        
        onFakeUpdateProgressEnd();
    }

    private class DownloadFileInfo {
        public string name;
        public string md5;
        public int size;
        public int downedCount;
    }
}