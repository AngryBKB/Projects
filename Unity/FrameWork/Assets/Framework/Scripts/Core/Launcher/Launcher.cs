using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

namespace Framework.Core {
    public class Launcher : MonoBehaviour {
        //private const string isDecompressedAssets = "isDecompressedAssets";

        private GameObject downGo;
        private Text progressPercent;
        private Text progressDesc;
        private Slider progressSlidre;

        private GameObject tipGo;
        private Text tipTxt;
        private Button cancelBtn;
        private Button sureBtn;

        private RawImage bgImage;
        private AudioSource bgAudio;
    
        private void Awake() {
            bgImage = GetComponent<RawImage>();
            bgAudio = GetComponent<AudioSource>();
            
            downGo = transform.Find("Down").gameObject;
            progressPercent = transform.Find("Down/progressPercent").GetComponent<Text>();
            progressDesc = transform.Find("Down/progressDesc").GetComponent<Text>();
            progressSlidre = transform.Find("Down/progressSlider").GetComponent<Slider>();
            downGo.SetActive(false);

            tipGo = transform.Find("Tip").gameObject;
            tipTxt = transform.Find("Tip/Text").GetComponent<Text>();
            cancelBtn = transform.Find("Tip/CancelBtn").GetComponent<Button>();
            sureBtn = transform.Find("Tip/SureBtn").GetComponent<Button>();
            cancelBtn.onClick.AddListener(QuitGame);
            HideTip();

            if (Application.internetReachability == NetworkReachability.NotReachable) {
                ShowTip("无网络连接，请退出游戏并检查网络。", QuitGame, false);
            }
            else {
                InitAssets(); 
                StartCoroutine(CheckAssets());
            }
        }

        private void InitAssets() {
            //AssetBundle.SetAssetBundleDecryptKey("0123456789abcdef");
            var bundleName = PathUtility.GetAssetBundleName("Launcher", withVariant: true);

#if UNITY_EDITOR
            if (Game.Instance.useAssetBundle) {
                var launcherAssetBundle = AssetBundleLoader.GetAssetBundlePath(bundleName);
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

            var launcherAssetBundle = AssetBundleLoader.GetAssetBundlePath(bundleName);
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

        private void ShowTip(string content, Callback callback, bool showCancel = true) {
            tipTxt.text = content;
            tipGo.SetActive(true);
            cancelBtn.gameObject.SetActive(showCancel);
        
            sureBtn.onClick.AddListener(() => {
                HideTip();
                callback();
            });
        }

        private void HideTip() {
            sureBtn.onClick.RemoveAllListeners();
            tipGo.SetActive(false);
        }

        private static void QuitGame() {
            Game.Instance.QuitGame();
        }

        private static void OnFinished() {
            Game.Instance.StartGame();
        }

        private bool CheckWebError(UnityWebRequest webRequest) {
            var error = webRequest.error;
            if (string.IsNullOrEmpty(error)) {
                return false;
            }
            
            OnWebError();
            Log.Error(error);
            return true;

        }

        private void OnWebError() {
            ShowTip("下载游戏资源出错，请退出后重启游戏。", QuitGame, false);
        }

        private void OnDestroy() {
            Resources.UnloadAsset(bgAudio.clip);
            Resources.UnloadAsset(bgImage.texture);

            bgAudio.clip = null;
            bgImage.texture = null;
        }

//----------------------------------------------------------
        private int downSize;
        private float downedSize;
        private BinaryBuffer localBin;
        private BinaryBuffer serverBin;
        private Queue<DownloadFileInfo> downFiles;

        private IEnumerator CheckAssets() {
#if !UNITY_EDITOR
            if (!File.Exists(PathUtility.AssetBundleRecorderFilePath))
#endif
            {
                var webRequest = UnityWebRequest.Get($"{PathUtility.LocalAssetBundlePath}/{PathUtility.AssetBundleRecorderFile}");
                yield return webRequest.SendWebRequest();
                IOUtility.WriteAllBytes(PathUtility.AssetBundleRecorderFilePath, webRequest.downloadHandler.data);
                webRequest.Dispose();
            }
            
// #if !UNITY_EDITOR
//             if (!File.Exists(PathUtility.AssetBundleMD5FilePath)) 
// #endif
//             {
//                 var webRequest = UnityWebRequest.Get($"{PathUtility.LocalAssetBundlePath}/{PathUtility.AssetBundleMD5File}");
//                 yield return webRequest.SendWebRequest();
//                 IOUtility.WriteAllBytes(PathUtility.AssetBundleMD5FilePath, webRequest.downloadHandler.data);
//                 webRequest.Dispose();
//             }
            

#if UNITY_EDITOR
            if (!Game.Instance.checkHotUpdate) {
                OnFinished();
                yield break;
            }
#endif
            
            localBin = PathUtility.ComputeMD5File(PathUtility.HotAssetBundlePath);
            yield return DownloadMD5File();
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

        private IEnumerator DownloadMD5File() {
            var webRequest = UnityWebRequest.Get($"{PathUtility.ServerHotAssetBundlePath}/{PathUtility.AssetBundleMD5File}");
            
            webRequest.timeout = 3;
            yield return webRequest.SendWebRequest();
            if (CheckWebError(webRequest)) {
                yield break;
            }
            
            serverBin = new BinaryBuffer(webRequest.downloadHandler.data);
            webRequest.Dispose();
            
            CompareFiles();
            if (downFiles.Count == 0) {
                OnFinished();
            }
            else {
                if (Application.internetReachability != NetworkReachability.ReachableViaLocalAreaNetwork) {
                    StartCoroutine(DownloadABFiles());
                }
                else {
                    var content = $"当前非WiFi环境，是否更新{downSize / 1048576f:F1}m";
                    ShowTip(content, () => StartCoroutine(DownloadABFiles()));
                }
            }
        }
    
        private void CompareFiles() {
            var localFiles = new Dictionary<string, DownloadFileInfo>();
            while (localBin.CanRead()) {
                var info = new DownloadFileInfo {
                    name = localBin.ReadString(), md5 = localBin.ReadString(), size = localBin.ReadInt()
                };
            
                localFiles.Add(info.name, info);
            }
        
            var serverFiles = new List<DownloadFileInfo>();
            while (serverBin.CanRead()) {
                var info = new DownloadFileInfo {
                    name = serverBin.ReadString(), md5 = serverBin.ReadString(), size = serverBin.ReadInt()
                };
            
                serverFiles.Add(info);
            }
            
            downFiles = new Queue<DownloadFileInfo>();
            foreach (var serverFile in serverFiles.Where(serverFile => !localFiles.ContainsKey(serverFile.name) || localFiles[serverFile.name].md5 != serverFile.md5)) {
                downFiles.Enqueue(serverFile);
                downSize += serverFile.size;
            }
        }

        private IEnumerator DownloadABFiles() {
            downGo.SetActive(true);
            SetDownProgress();
            
            while (downFiles.Count > 0) {
                var file = downFiles.Dequeue();
                var webRequest = UnityWebRequest.Get($"{PathUtility.ServerHotAssetBundlePath}/{file.name}");
                
                webRequest.timeout = 3;
                yield return webRequest.SendWebRequest();
                if (CheckWebError(webRequest)) {
                    yield break;
                }

                var data = webRequest.downloadHandler.data;
                webRequest.Dispose();
            
                if (data == null || MD5.Value(data) != file.md5) {
                    Log.Error("[Launcher] download file failed: " + file.name);
                    OnWebError();
                    yield break;
                }
                
                IOUtility.WriteAllBytes($"{PathUtility.HotAssetBundlePath}/{file.name}", data);
            
                downedSize += file.size;
                SetDownProgress();
            
#if UNITY_EDITOR
                Log.Debug("[Launcher] download file: " + file.name);
#endif
            }

            downedSize = downSize;
            SetDownProgress();
            
            OnFinished();
        }
        
        private void SetDownProgress() {
            var progress = downedSize / downSize;
            progressSlidre.value = progress;
            progressDesc.text = $"{downedSize / 1048576f:F0}m/{downSize / 1048576f:F0}m";
            progressPercent.text = progress.ToString("P0");
        }
    }
}