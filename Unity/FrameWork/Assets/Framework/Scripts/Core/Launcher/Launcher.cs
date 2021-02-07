using System;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine.Networking;

namespace Framework.Core {
    public class Launcher : MonoBehaviour {
        //private const string isDecompressedAssets = "isDecompressedAssets";
        private GameObject downGo;
        private Text progressPercent;
        private Text progressDesc;
        private Slider progressSlider;

        private GameObject tipGo;
        private Text tipTxt;
        private Button cancelBtn;
        private Button sureBtn;

        private GameObject enterGO;
        private Button enterBtn;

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

            enterGO = transform.Find("Enter").gameObject;
            enterBtn = transform.Find("Enter/enterBtn").GetComponent<Button>();
            enterBtn.onClick.AddListener(OnFinished);
            enterGO.SetActive(false);
        }

        public async void Run(AssetBundle assetBundle) {
            InitAssets(assetBundle);
            if (Application.internetReachability == NetworkReachability.NotReachable) {
                ShowTip("Tip_NoInternet", QuitGame, false);
            }
            else
            {
                var (success, _) = await CheckHotUpdate().WithCancellation(this.GetCancellationTokenOnDestroy()).SuppressCancellationThrow();
                if (success) {
                    enterGO.SetActive(true);
                }
                else {
                    ShowTip("Tip_DownAssetError", QuitGame, false);
                }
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

        private void OnDestroy() {
            Resources.UnloadAsset(bgAudio.clip);
            Resources.UnloadAsset(bgImage.texture);

            bgAudio.clip = null;
            bgImage.texture = null;
        }

//----------------------------------------------------------
        private int downSize;
        private float downedSize;
        private Queue<DownloadFileInfo> downFiles;

        private async UniTask<bool> CheckHotUpdate() {
            await CheckLocalAssets();
            return await DownloadMD5File();
        }

        private static async UniTask<bool> CheckLocalAssets() {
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
            
// #if !UNITY_EDITOR
//             if (!File.Exists(PathUtility.AssetBundleMD5FilePath)) 
// #endif
//             {
//                 var (data, _, _) = SendWebRequest($"{PathUtility.LocalAssetBundlePath}/{PathUtility.AssetBundleMD5File}");
//                 IOUtility.WriteAllBytes(PathUtility.AssetBundleMD5FilePath, webRequest.downloadHandler.data);
//             }

            return true;
        }

        private async UniTask<bool> DownloadMD5File() {
#if UNITY_EDITOR
            if (!Game.Instance.checkHotUpdate) {
                return true;
            }
#endif
            
            var (data, error, code) = await SendWebRequest($"{PathUtility.ServerHotAssetBundlePath}/{PathUtility.AssetBundleMD5File}");
            if (code == 404) {
                return true;
            }
            
            if (error) {
                return false;
            }

            if (!CompareFiles(data) || downFiles.Count == 0) {
                return true;
            }
            
            if (Application.internetReachability == NetworkReachability.ReachableViaLocalAreaNetwork) {
                ShowTip("Tip_NotWiFi", args: (downSize / 1048576f).ToString("F1"));
                if (await sureBtn.OnClickAsync().SuppressCancellationThrow()) {
                    return false;
                }
            }                
            
            return await DownloadABFiles();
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

        private async UniTask<bool> DownloadABFiles() {
            SetDownProgress();
            downGo.SetActive(true);
            await UniTask.NextFrame();
            
            while (downFiles.Count > 0) {
                var file = downFiles.Dequeue();
                if (!await DownloadABFile(file)) {
                    return false;
                }
            }

            await UniTask.NextFrame();
            downGo.SetActive(false);
            return true;
        }

        private async UniTask<bool> DownloadABFile(DownloadFileInfo file) {
            var (data, error, _) = await SendWebRequest($"{PathUtility.ServerHotAssetBundlePath}/{file.name}").WithCancellation(this.GetCancellationTokenOnDestroy());
            if (error || MD5.Value(data) != file.md5) {
                Log.Error($"[Launcher] download file failed: {file.name}");
                return false;
            }
                
            IOUtility.WriteAllBytes($"{PathUtility.HotAssetBundlePath}/{file.name}", data);
            
            downedSize += file.size;
            SetDownProgress();
            
            Log.Error($"[Launcher] download file: {file.name}");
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
            var error = webRequest.isHttpError || webRequest.isNetworkError;

            if (error) {
                Log.Error(webRequest.error);
            }
            
            webRequest.Dispose();
            return (data, error, responseCode);
        }

        private void SetDownProgress() {
            var progress = downedSize / downSize;
            progressSlider.value = progress;
            progressDesc.text = GetLang("Style_Progress", (int)downedSize / 1048576, downSize / 1048576);
            progressPercent.text = progress.ToString("P0");
        }
    }
}