using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

namespace Framework.Core {
    public class Launcher : MonoBehaviour, IEnumerator {
        //private const string isDecompressedAssets = "isDecompressedAssets";
        private GameObject downGo;
        private Text progressPercent;
        private Text progressDesc;
        private Slider progressSlider;

        private GameObject tipGo;
        private Text tipTxt;
        private Button cancelBtn;
        private Button sureBtn;

        private RawImage bgImage;
        private AudioSource bgAudio;

        private readonly Dictionary<string, string> langs = new Dictionary<string, string>();

        private void Awake() {
            bgImage = GetComponent<RawImage>();
            bgAudio = GetComponent<AudioSource>();
            
            downGo = transform.Find("Down").gameObject;
            progressPercent = transform.Find("Down/progressPercent").GetComponent<Text>();
            progressDesc = transform.Find("Down/progressDesc").GetComponent<Text>();
            progressSlider = transform.Find("Down/progressSlider").GetComponent<Slider>();
            downGo.SetActive(false);

            tipGo = transform.Find("Tip").gameObject;
            tipTxt = transform.Find("Tip/Text").GetComponent<Text>();
            cancelBtn = transform.Find("Tip/CancelBtn").GetComponent<Button>();
            sureBtn = transform.Find("Tip/SureBtn").GetComponent<Button>();
            cancelBtn.onClick.AddListener(QuitGame);
            tipGo.SetActive(false);
        }

        public void Run(AssetBundle assetBundle) {
            InitAssets(assetBundle);
            if (Application.internetReachability == NetworkReachability.NotReachable) {
                ShowTip("Tip_NoInternet", QuitGame, false);
            }
            else {
                StartCoroutine(CheckHotUpdate());
            }
        }

        private void InitAssets(AssetBundle assetBundle) {
            TextAsset textAsset;
            
#if UNITY_EDITOR
            if (assetBundle != null) {
                bgImage.texture = assetBundle.LoadAsset<Texture>("Assets/Resources/Launcher/BackGround.jpg");
                bgAudio.clip = assetBundle.LoadAsset<AudioClip>("Assets/Resources/Launcher/BGM.ogg");
                textAsset = assetBundle.LoadAsset<TextAsset>("Assets/Resources/Launcher/Lang.txt");
                assetBundle.Unload(false);
            }
            else {
                bgImage.texture = Resources.Load<Texture>("Launcher/BackGround");
                bgAudio.clip = Resources.Load<AudioClip>("Launcher/BGM");
                textAsset = Resources.Load<TextAsset>("Launcher/Lang");
            }
#else
            bgImage.texture = assetBundle.LoadAsset<Texture>("Assets/Resources/Launcher/BackGround.jpg");
            bgAudio.clip = assetBundle.LoadAsset<AudioClip>("Assets/Resources/Launcher/BGM.ogg");
            textAsset = assetBundle.LoadAsset<TextAsset>("Assets/Resources/Launcher/Lang.txt");
            assetBundle.Unload(false);
#endif

            bgAudio.Play();
            bgImage.color = Color.white;
            InitLangs(textAsset);
        }

        private void InitLangs(TextAsset textAsset) {
            langs.Clear();
            var langTxts = textAsset.text.Split('\n');
            foreach (var txt in langTxts) {
                var txts = txt.Trim('\r').Split('=');
                if (txts.Length > 1) {
                    langs[txts[0]] = txts[1];
                }
            }
        }

        public string GetLang(string key, params object[] args) {
            if (langs.TryGetValue(key, out var result)) {
                result = string.Format(result, args);
            }
            
            return result;
        }

        private void ShowTip(string key, Callback callback = null, bool showCancel = true, params object[] args) {
            tipGo.SetActive(true);
            tipTxt.text = GetLang(key, args);
            cancelBtn.gameObject.SetActive(showCancel);
            
            sureBtn.AddListener(() => {
                callback?.Invoke();
                tipGo.SetActive(false);
            }, true);
        }

        private static void QuitGame() {
            Game.Instance.QuitGame();
        }

        private void OnFinished() {
            Game.Instance.StartGame();
            Game.Instance.LoadScene(new TestScene());
            Destroy(gameObject);
        }

        private bool CheckWebError(UnityWebRequest webRequest) {
            var error = webRequest.error;
            if (string.IsNullOrEmpty(error)) {
                return false;
            }

            Log.Error(error);
            OnWebError();
            return true;
        }

        private void OnWebError() {
            ShowTip("Tip_DownAssetError", QuitGame, false);
        }

        private void OnDestroy() {
            StopAllCoroutines();

            Resources.UnloadAsset(bgAudio.clip);
            Resources.UnloadAsset(bgImage.texture);

            bgAudio.clip = null;
            bgImage.texture = null;
        }

//----------------------------------------------------------
        private int downSize;
        private float downedSize;
        private Queue<DownloadFileInfo> downFiles;

        private IEnumerator CheckHotUpdate() {
#if !UNITY_EDITOR
            if (!System.IO.File.Exists(PathUtility.AssetBundleRecorderFilePath) || 
                Application.version != PlayerPrefs.GetString("AppVersion", ""))
#endif
            {
                PlayerPrefs.SetString("AppVersion", Application.version);
                var webRequest = UnityWebRequest.Get($"{PathUtility.LocalAssetBundlePath}/{PathUtility.AssetBundleRecorderFile}");
                yield return webRequest.SendWebRequest();
                IOUtility.WriteAllBytes(PathUtility.AssetBundleRecorderFilePath, webRequest.downloadHandler.data);
                webRequest.Dispose();
                PlayerPrefs.Save();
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
#if UNITY_EDITOR
            if (!Game.Instance.checkHotUpdate) {
                Log.Error(1);
                OnFinished();
                yield break;
            }
#endif
            Log.Error(2);
            var webRequest = UnityWebRequest.Get($"{PathUtility.ServerHotAssetBundlePath}/{PathUtility.AssetBundleMD5File}");
            yield return webRequest.SendWebRequest();
            if (webRequest.responseCode == 404) {
                OnFinished();
                yield break;
            }
            
            if (CheckWebError(webRequest)) {
                yield break;
            }
            
            var bytes = webRequest.downloadHandler.data;
            webRequest.Dispose();

            if (!CompareFiles(bytes) || downFiles.Count == 0) {
                OnFinished();
                yield break;
            }
            
            if (Application.internetReachability == NetworkReachability.ReachableViaCarrierDataNetwork) {
                ShowTip("Tip_NotWiFi", args: (downSize / 1048576f).ToString("F1"));
                yield return this;
            }                
            
            yield return DownloadABFiles();
        }
    
        private bool CompareFiles(byte[] bytes) {
            if (bytes.Length == 0) {
                return false;
            }

            var serverBin = new BinaryBuffer(bytes);
            var serverFiles = new List<DownloadFileInfo>();
            while (serverBin.CanRead()) {
                var info = new DownloadFileInfo {
                    name = serverBin.ReadString(), md5 = serverBin.ReadString(), size = serverBin.ReadInt()
                };
            
                serverFiles.Add(info);
            }

            var localPath = PathUtility.HotAssetBundlePath;
            var localFiles = IOUtility.GetFiles(localPath, selector: file => file.AltDirStyle());
            
            downFiles = new Queue<DownloadFileInfo>();
            foreach (var serverFile in serverFiles) {
                var path = $"{localPath}/{serverFile.name}";
                if (!localFiles.Contains(path) || MD5.ValueFromFile(path) != serverFile.md5) {
                    downFiles.Enqueue(serverFile);
                    downSize += serverFile.size;
                }
            }

            return true;
        }

        private IEnumerator DownloadABFiles() {
            downGo.SetActive(true);
            SetDownProgress();

            yield return null;
            while (downFiles.Count > 0) {
                var file = downFiles.Dequeue();
                var webRequest = UnityWebRequest.Get($"{PathUtility.ServerHotAssetBundlePath}/{file.name}");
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

            yield return null;
            downGo.SetActive(false);
            OnFinished();
        }
        
        private void SetDownProgress() {
            var progress = downedSize / downSize;
            progressSlider.value = progress;
            progressDesc.text = GetLang("Style_Progress", (int)downedSize / 1048576, downSize / 1048576);
            progressPercent.text = progress.ToString("P0");
        }

        public bool MoveNext() {
            return tipGo.activeSelf;
        }

        public void Reset() {
            
        }

        public object Current => null;
    }
}