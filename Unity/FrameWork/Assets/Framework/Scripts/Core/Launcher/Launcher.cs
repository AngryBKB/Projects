using System;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine.Networking;

namespace Framework.Core {
    public class Launcher : MonoBehaviour {
        private GameObject downGo;
        private Text progressPerTxt;
        private Text speedTxt;
        private Text progressDescTxt;
        private Slider progressSlider;

        private GameObject tipGo;
        private Text tipTxt;
        private Button cancelBtn;
        private Button sureBtn;

        private GameObject enterGo;
        private Button enterBtn;

        private RawImage bgImage;
        private AudioSource bgAudio;

        private Downloader downloader;

        private readonly Dictionary<string, string> langs = new Dictionary<string, string>();

        private void Awake() {
            bgImage = GetComponent<RawImage>();
            bgAudio = GetComponent<AudioSource>();
            
            downGo = transform.Find("Down").gameObject;
            progressPerTxt = transform.Find("Down/percent").GetComponent<Text>();
            progressDescTxt = transform.Find("Down/desc").GetComponent<Text>();
            progressSlider = transform.Find("Down/slider").GetComponent<Slider>();
            //downGo.SetActive(false);

            tipGo = transform.Find("Tip").gameObject;
            tipTxt = transform.Find("Tip/Text").GetComponent<Text>();
            cancelBtn = transform.Find("Tip/CancelBtn").GetComponent<Button>();
            sureBtn = transform.Find("Tip/SureBtn").GetComponent<Button>();
            cancelBtn.onClick.AddListener(QuitGame);
            tipGo.SetActive(false);

            enterGo = transform.Find("Enter").gameObject;
            enterBtn = transform.Find("Enter/enterBtn").GetComponent<Button>();
            enterBtn.onClick.AddListener(OnFinished);
            enterGo.SetActive(false);

            downloader = transform.Find("Down").GetComponent<Downloader>();
            downloader.showTipAsync = ShowTipAsync;
            downloader.onFinished = OnDownloaderFinished;
        }

        public async void Run(AssetBundle assetBundle) {
            InitAssets(assetBundle);
            if (Application.internetReachability == NetworkReachability.NotReachable) {
                ShowTip("Tip_NoInternet", QuitGame, false);
            }
            else {
                await CheckLocalAssets();
                downloader.Run().Forget();
//                var (_, success) = await CheckHotUpdate().WithCancellation(this.GetCancellationTokenOnDestroy()).SuppressCancellationThrow();
//                if (success) {
//                    enterGo.SetActive(true);
//                }
//                else {
//                    ShowTip("Tip_DownAssetError", QuitGame, false);
//                }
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

        private string GetLang(string key, params object[] args) {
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
        
        private async UniTask<bool> ShowTipAsync(string key, bool showCancel = true, params object[] args) {
            tipGo.SetActive(true);
            tipTxt.text = GetLang(key, args);
            cancelBtn.gameObject.SetActive(showCancel);
            
            sureBtn.AddListener(() => tipGo.SetActive(false), true);
            return !await sureBtn.OnClickAsync().SuppressCancellationThrow();
        }

        private static void QuitGame() {
            Game.Instance.QuitGame();
        }

        private void OnDownloaderFinished(bool success) {
            if (success) {
                enterGo.SetActive(true);
            }
            else {
                ShowTip("Tip_DownAssetError", QuitGame, false);
            }
        }

        private void OnFinished() {
            Game.Instance.StartGame();
            Game.Instance.LoadScene(new TestScene());
            Destroy(gameObject);
        }

        private void OnDestroy() {
            Resources.UnloadAsset(bgAudio.clip);
            Resources.UnloadAsset(bgImage.texture);

            bgAudio.clip = null;
            bgImage.texture = null;
        }

//----------------------------------------------------------
        private int downSize;
        private int downedSize;
        private Queue<DownloadFileInfo> downFiles;

        public int maxDownloads = 3;

        private async UniTask<bool> CheckHotUpdate() {
            CheckLocalAssets().Forget();
            return await CheckHotAssets();
        }

        private static async UniTask CheckLocalAssets() {
#if !UNITY_EDITOR
            if (!System.IO.File.Exists(PathUtility.AssetBundleRecorderFilePath) || 
                Application.version != PlayerPrefs.GetString("AppVersion", ""))
#endif
            {
                PlayerPrefs.SetString("AppVersion", Application.version);
                var (data, _, _) = await SendWebRequest($"{PathUtility.LocalAssetBundlePath}/{PathUtility.AssetBundleRecorderFile}");
                IOUtility.WriteAllBytes(PathUtility.AssetBundleRecorderFilePath, data);
                PlayerPrefs.Save();
            }
        }

        private async UniTask<bool> CheckHotAssets() {
#if UNITY_EDITOR
            if (!Game.Instance.checkHotUpdate) {
                return true;
            }
#endif
            var state = await DownloadMD5File();
            if (state > 0) {
                return state == 1;
            }

            if (Application.internetReachability == NetworkReachability.ReachableViaCarrierDataNetwork) {
                ShowTip("Tip_NotWiFi", args: (downSize / 1048576f).ToString("F1"));
                if (await sureBtn.OnClickAsync().SuppressCancellationThrow()) {
                    return false;
                }
            }                
            
            return await DownloadABFiles();
        }

        private async UniTask<int> DownloadMD5File()
        {
            var (data, error, code) = await SendWebRequest($"{PathUtility.ServerHotAssetBundlePath}/{PathUtility.AssetBundleMD5File}");
            if (code == 404) {
                return 1;
            }
            
            if (error) {
                return 2;
            }

            return CompareFiles(data) ? 0 : 1;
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

            return downFiles.Count > 0;
        }

        private async UniTask<bool> DownloadABFiles() {
            //SetDownProgress();
            downGo.SetActive(true);
            await UniTask.NextFrame();
            
            InvokeRepeating(nameof(UpdateDownSpeed), 1, 1);

            int curDownloads = 0;
            while (downFiles.Count > 0) {
                for (int i = curDownloads; i < maxDownloads; i++) {
                    if (downFiles.Count == 0) {
                        continue;
                    }

                    curDownloads++;
                    var file = downFiles.Dequeue();
                    if (!await DownloadABFile(file)) {
                        return false;
                    }

                    curDownloads--;
                }
            }
            
            CancelInvoke(nameof(UpdateDownSpeed));

            await UniTask.NextFrame();
            downGo.SetActive(false);
            return true;
        }

        private async UniTask<bool> DownloadABFile(DownloadFileInfo file) {
            var webRequest = UnityWebRequest.Get($"{PathUtility.ServerHotAssetBundlePath}/{file.name}");
            
            var lastSize = 0;
            var operation = webRequest.SendWebRequest();
            while (!operation.isDone) {
                var curSize = (int)webRequest.downloadedBytes;
                UpdateDownProgress(curSize - lastSize);
                lastSize = curSize;
                await UniTask.NextFrame();
            }
            
            UpdateDownProgress((int)webRequest.downloadedBytes - lastSize);

            var data = webRequest.downloadHandler.data;
            if (webRequest.result > UnityWebRequest.Result.Success || MD5.Value(data) != file.md5) {
                Log.Error($"[Launcher] download file failed: {file.name}");
                return false;
            }
            
            webRequest.Dispose();
                
            IOUtility.WriteAllBytes($"{PathUtility.HotAssetBundlePath}/{file.name}", data);
            Log.Error($"[Launcher] download file success: {file.name}");
            return true;
        }

        private static async UniTask<(byte[], bool, long)> SendWebRequest(string url) {
            var webRequest = UnityWebRequest.Get(url);
            
            try {
                await webRequest.SendWebRequest();
            }
            catch (Exception e) {
                Log.Error(e);
            }

            var data = webRequest.downloadHandler.data;
            var responseCode = webRequest.responseCode;
            var error = webRequest.result > UnityWebRequest.Result.Success;

            webRequest.Dispose();
            return (data, error, responseCode);
        }

        private void UpdateDownProgress(int size) {
            downedSize += size;
            var progress = (float)downedSize / downSize;
            progressSlider.value = progress;
            progressDescTxt.text = GetLang("Format_Progress", downedSize / 1048576, downSize / 1048576);
            progressPerTxt.text = progress.ToString("P0");
        }
        
        private static void UpdateDownSpeed()
        {
            
        }
        
        private static string GetDownSpeed(float downloadSpeed) {
            if (downloadSpeed >= 1024) {
                return $"{downloadSpeed / 1024:f2}KB/s";
            }

            return $"{downloadSpeed:f2}B/s";
        }
    }
}