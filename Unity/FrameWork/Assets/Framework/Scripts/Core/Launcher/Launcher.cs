using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

namespace Framework.Core {
    public class Launcher : MonoBehaviour {
        //private const string isDecompressedAssets = "isDecompressedAssets";
    
        private Text progressTxt;
        private Text descTxt;

        private GameObject tipGo;
        private Text tipTxt;
        private Button cancelBtn;
        private Button sureBtn;

        private RawImage bgImage;
        private AudioSource bgAudio;
    
        private void Awake() {
            progressTxt = transform.Find("Text").GetComponent<Text>();
            descTxt = transform.Find("Text1").GetComponent<Text>();

            tipGo = transform.Find("Image").gameObject;
            tipTxt = transform.Find("Image/Text").GetComponent<Text>();
            cancelBtn = transform.Find("Image/CancelBtn").GetComponent<Button>();
            sureBtn = transform.Find("Image/SureBtn").GetComponent<Button>();
            bgImage = GetComponent<RawImage>();
            bgAudio = GetComponent<AudioSource>();
        
            HideTip();
        
            cancelBtn.onClick.AddListener(() => {
#if UNITY_EDITOR
            EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
            });

#if UNITY_EDITOR
            
            AssetBundle.SetAssetBundleDecryptKey("0123456789abcdef");
            if (Game.Instance.useAssetBundle) {
                string temp = string.IsNullOrEmpty(PathUtility.AssetBundleVariant) ? "launcher" : $"launcher.{PathUtility.AssetBundleVariant}";
                var launcherAssetBundle = AssetBundleLoader.GetAssetBundlePath(temp);
                if (File.Exists(launcherAssetBundle)) {
                    Log.Debug("[Launcher] Load From AssetBundle");
                
                    var assetBundle = AssetBundle.LoadFromFile(launcherAssetBundle);
                    bgImage.texture = assetBundle.LoadAsset<Texture>("Assets/Resources/Launcher/BackGround.jpg");
                    bgAudio.clip = assetBundle.LoadAsset<AudioClip>("Assets/Resources/Launcher/BGM.ogg");
                
                    assetBundle.Unload(false);
                }
            }
            else {
                Log.Debug("[Launcher] Load From Resources");
            
                bgImage.texture = Resources.Load<Texture>("Launcher/BackGround");
                bgAudio.clip = Resources.Load<AudioClip>("Launcher/BGM");
            }
#else
            // string launcherAssetBundle = PathUtility.HotAssetBundleRootPath + "/launcher.unity3d";
            // if (!File.Exists(launcherAssetBundle)) {
            //     launcherAssetBundle = PathUtility.LocalAssetBundleRootPath + "/launcher.unity3d";
            // }

            string temp = string.IsNullOrEmpty(PathUtility.AssetBundleVariant) ? "launcher" : $"launcher.{PathUtility.AssetBundleVariant}";
            var launcherAssetBundle = AssetBundleLoader.GetAssetBundlePath(temp);
            //if (File.Exists(launcherAssetBundle)) {
                //Log.Debug("[Launcher] Load From AssetBundle");

                var assetBundle = AssetBundle.LoadFromFile(launcherAssetBundle);
                bgImage.texture = assetBundle.LoadAsset<Texture>("Assets/Resources/Launcher/BackGround.jpg");
                bgAudio.clip = assetBundle.LoadAsset<AudioClip>("Assets/Resources/Launcher/BGM.ogg");

                assetBundle.Unload(false);
            //}
            // else {
            //     Log.Debug("[Launcher] Load From Resources");
            //
            //     bgImage.texture = Resources.Load<Texture>("Launcher/BackGround");
            //     bgAudio.clip = Resources.Load<AudioClip>("Launcher/BGM");
            // }
#endif

            bgImage.color = Color.white;
            bgAudio.Play();
        }

        private void Start() {
            StartCoroutine(CheckAssets());
        }
    
        private void ShowTip(string content, Callback callback) {
            tipTxt.text = content;
            tipGo.SetActive(true);
        
            sureBtn.onClick.AddListener(() => {
                HideTip();
                callback();
            });
        }

        private void HideTip() {
            sureBtn.onClick.RemoveAllListeners();
            tipGo.SetActive(false);
        }

        private void SetProgress(float progress) {
            progressTxt.text = progress.ToString("0.0%");
        }

        private static void OnFinished() {
            Game.Instance.StartGame();
        }

        private void OnDestroy() {
            Resources.UnloadAsset(bgAudio.clip);
            Resources.UnloadAsset(bgImage.texture);

            bgAudio.clip = null;
            bgImage.texture = null;
            Resources.UnloadUnusedAssets();
        }

//----------------------------------------------------------
        //private string localVersionData;
        //private string serverVersionData;

        //private byte[] localMD5FileData;
        private byte[] serverMD5FileData;

        private const int MaxTryCount = 3;

        private IEnumerator CheckAssets() {
            //StartCoroutine(CompressAssets(OnCompressEnd));

            UnityWebRequest webRequest = null;
            if (!File.Exists(PathUtility.AssetBundleManifestFilePath)) {
                webRequest = UnityWebRequest.Get($"{PathUtility.LocalAssetBundlePath}/{PathUtility.AssetBundleManifestFile}");
                yield return webRequest.SendWebRequest();
                IOUtility.WriteAllBytes(PathUtility.AssetBundleManifestFilePath, webRequest.downloadHandler.data);
                webRequest.Dispose();
            }
            
            if (!File.Exists(PathUtility.AssetBundleRecorderFilePath)) {
                webRequest = UnityWebRequest.Get($"{PathUtility.LocalAssetBundlePath}/{PathUtility.AssetBundleRecorderFile}");
                yield return webRequest.SendWebRequest();
                IOUtility.WriteAllBytes(PathUtility.AssetBundleRecorderFilePath, webRequest.downloadHandler.data);
                webRequest.Dispose();
            }
            
            if (!File.Exists(PathUtility.AssetBundleMD5FilePath)) {
                webRequest = UnityWebRequest.Get($"{PathUtility.LocalAssetBundlePath}/{PathUtility.AssetBundleMD5File}");
                yield return webRequest.SendWebRequest();
                IOUtility.WriteAllBytes(PathUtility.AssetBundleMD5FilePath, webRequest.downloadHandler.data);
                webRequest.Dispose();
            }
            
            OnCompressEnd();
        }

        // private IEnumerator CompressAssets(Callback onCompressEnd) {
        //     descTxt.text = "检测本地资源";
        //     SetProgress(0);
        //
        //     if (!Directory.Exists(PathUtility.AssetsRootPath) || PlayerPrefs.GetString(isDecompressedAssets) != "True") {
        //         Log.Debug("Start Load Assets Zip");
        //     
        //         var webRequest = UnityWebRequest.Get(PathUtility.AssetsZipPath);
        //         webRequest.timeout = 3;
        //         var operation = webRequest.SendWebRequest();
        //         while (!operation.isDone) {
        //             SetProgress(operation.progress);
        //             yield return null;
        //         }
        //
        //         byte[] bytes = webRequest.downloadHandler.data;
        //         webRequest.Dispose();
        //     
        //         Log.Debug("Start Decompress Assets Zip");
        //
        //         descTxt.text = "解压本地资源";
        //         SetProgress(0);
        //     
        //         IOUtility.ClearDirectory(PathUtility.AssetsRootPath);
        //         yield return Zip.Decompress(bytes, PathUtility.AssetsRootPath, (unzip, total, completed) => {
        //             if (completed) {
        //                 Log.Debug("Decompress Assets Completed!");
        //                 PlayerPrefs.SetString(isDecompressedAssets, "True");
        //                 PlayerPrefs.Save();
        //                 SetProgress(1);
        //             }
        //             else {
        //                 float progress = (float) unzip / total;
        //                 SetProgress(progress);
        //             }
        //         });
        //     }
        //
        //     SetProgress(1);
        //     onCompressEnd();
        // }

        private void OnCompressEnd() {
            // StartCoroutine(FakeUpdateProgress(OnFinished));
            // return;
#if UNITY_EDITOR
            if (!Game.Instance.checkHotUpdate) {
                StartCoroutine(FakeUpdateProgress(OnFinished));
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
            //StartCoroutine(DownloadAppVersion(OnDownloadVersionEnd));
            StartCoroutine(DownloadMD5File(OnDownloadMD5FileEnd));
        }

        // private IEnumerator DownloadAppVersion(Callback onDownloadVersionEnd) {
        //     descTxt.text = "检查更新";
        //     SetProgress(0);
        //
        //     var webRequest = UnityWebRequest.Get(PathUtility.AppVersionServerPath);
        //     webRequest.timeout = 3;
        //     var operation = webRequest.SendWebRequest();
        //
        //     while (!operation.isDone) {
        //         SetProgress(operation.progress);
        //         yield return null;
        //     }
        //
        //     serverVersionData = webRequest.downloadHandler.text;
        //     webRequest.Dispose();
        //
        //     if (string.IsNullOrEmpty(serverVersionData)) {
        //         ShowTip("获取资源更新失败，请检测网络连接是否正常！\n是否重试？", OnCheckInternetEnd);
        //         yield break;
        //     }
        //
        //     localVersionData = File.ReadAllText(PathUtility.AppVersionPath);
        //
        //     //SetProgress(1);
        //     onDownloadVersionEnd();
        // }

//         private void OnDownloadVersionEnd() {
// #if UNITY_EDITOR
//             if (Game.Instance.forceHotUpdate) {
//                 Log.Debug("[Launcher] Force Hot Update!");
//                 ShowTip("[Launcher] Force Hot Update!", () => StartCoroutine(DownloadMD5File(OnDownloadMD5FileEnd)));
//                 return;
//             }
// #endif
//             int localVersion = int.Parse(localVersionData.Split(':')[1]);
//             int serverVersion = int.Parse(serverVersionData.Split(':')[1]);
//         
//             if (localVersion != serverVersion) {
//                 Log.Debug("[Launcher] version不一致，更新资源!");
//                 StartCoroutine(DownloadMD5File(OnDownloadMD5FileEnd));
//             }
//             else {
//                 Log.Debug("[Launcher] version一致，跳过更新!");
//                 StartCoroutine(FakeUpdateProgress(OnFinished));
//             }
//         }

        private IEnumerator DownloadMD5File(Callback onDownloadMD5FileEnd) {
            var webRequest = UnityWebRequest.Get($"{PathUtility.ServerHotAssetBundlePath}/{PathUtility.AssetBundleMD5File}");
            webRequest.timeout = 3;
            var operation = webRequest.SendWebRequest();
            while (!operation.isDone) {
                yield return null;
            }
        
            serverMD5FileData = webRequest.downloadHandler.data;
            webRequest.Dispose();

            onDownloadMD5FileEnd();
        }

        private void OnDownloadMD5FileEnd() {
            var localMD5FileData = IOUtility.ReadAllBytes(PathUtility.AssetBundleMD5FilePath);
            var files = CompareFiles(serverMD5FileData, localMD5FileData, out var size);
        
            if (files.Count == 0) {
                Log.Warning("没有可更新的资源");
                StartCoroutine(FakeUpdateProgress(OnDownloadABFilesEnd));
            }
            else {
                if (Application.internetReachability == NetworkReachability.ReachableViaLocalAreaNetwork) {
                    DownloadAssets(files, size);
                }
                else {
                    float showSize = Mathf.Max(0.01f, size / 1048576f);
                    string content = "发现需要更新的资源，大小" + showSize.ToString("F") + "M\n是否更新？（请确保Wifi环境下更新！）";
                    ShowTip(content, () => DownloadAssets(files, size));
                }
            }
        }
    
        private static Queue<DownloadFileInfo> CompareFiles(byte[] serverData, byte[] localData, out int size) {
            var localFiles = new Dictionary<string, DownloadFileInfo>();
            var buffer = new BinaryBuffer(localData);
            while (buffer.CanRead()) {
                var info = new DownloadFileInfo {
                    name = buffer.ReadString(), md5 = buffer.ReadString(), size = buffer.ReadInt()
                };
            
                localFiles.Add(info.name, info);
            }
        
            var serverFiles = new List<DownloadFileInfo>();
            buffer = new BinaryBuffer(serverData);
            while (buffer.CanRead()) {
                var info = new DownloadFileInfo {
                    name = buffer.ReadString(), md5 = buffer.ReadString(), size = buffer.ReadInt()
                };
            
                serverFiles.Add(info);
            }
        
            size = 0;
            var needDownloadFiles = new Queue<DownloadFileInfo>();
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
            var errorFiles = new Queue<DownloadFileInfo>();
            while (files.Count > 0) {
                var file = files.Dequeue();
            
                if (file.downedCount >= MaxTryCount) {
                    file.downedCount = 0;
                    errorFiles.Enqueue(file);
                    continue;
                }
            
                file.downedCount++;
                string url = $"{PathUtility.ServerHotAssetBundlePath}/{file.name}";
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
            
                string path = $"{PathUtility.HotAssetBundlePath}/{file.name}";
                IOUtility.WriteAllBytes(path, data);
            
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
            //File.WriteAllText(PathUtility.AppVersionPath, serverVersionData);
            File.WriteAllBytes(PathUtility.AssetBundleMD5FilePath, serverMD5FileData);
            OnFinished();
        }

        private IEnumerator FakeUpdateProgress(Callback onFakeUpdateProgressEnd) {
            Log.Warning("Fake Update Progress");

            int count = 0;
            const float final = 45;
            while (count <= final) {
                SetProgress(count++ / final);
                yield return null;
            }
        
            onFakeUpdateProgressEnd();
        }
    }
}