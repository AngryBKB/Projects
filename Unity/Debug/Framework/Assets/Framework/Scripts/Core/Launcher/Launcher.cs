using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine.Networking;

namespace Framework.Core
{
    public class Launcher : MonoBehaviour
    {
        private GameObject tipGo;
        private Text tipTxt;
        private Button cancelBtn;
        private Button sureBtn;
        private RawImage bgImage;
        
        private Downloader downloader;

        private readonly Dictionary<string, string> langs = new Dictionary<string, string>();

        private void Awake()
        {
            bgImage = transform.Find("BG").GetComponent<RawImage>();

            tipGo = transform.Find("Tip").gameObject;
            tipTxt = transform.Find("Tip/text").GetComponent<Text>();
            cancelBtn = transform.Find("Tip/cancelBtn").GetComponent<Button>();
            sureBtn = transform.Find("Tip/sureBtn").GetComponent<Button>();
            cancelBtn.onClick.AddListener(QuitGame);
            tipGo.SetActive(false);

            downloader = GetComponent<Downloader>();
            downloader.showTip = ShowTip;
            downloader.showTipAsync = ShowTipAsync;
            downloader.onFinished = OnDownloaderFinished;
        }

        public async UniTaskVoid Run(AssetBundle assetBundle)
        {
            InitAssets(assetBundle);
            if (Application.internetReachability == NetworkReachability.NotReachable)
            {
                ShowTip("Tip_NoInternet", QuitGame, false);
            }
            else
            {
                await CheckLocalAssets();
                downloader.Run().Forget();
            }
        }

        private static async UniTask CheckLocalAssets()
        {
#if !UNITY_EDITOR
            var lastVersion = PlayerPrefs.GetString("AppVersion", "");
            if (Application.version != lastVersion)
            {
                Log.Error($"clear last version({lastVersion}) assets");
                IOUtility.ClearDirectory(PathUtility.HotAssetBundlePath);
                PlayerPrefs.SetString("AppVersion", Application.version);
                PlayerPrefs.Save();
            }

            if (!System.IO.File.Exists($"{PathUtility.HotAssetBundlePath}/{PathUtility.AssetBundleRecorderName}"))
#endif
            {
                using (var webRequest = UnityWebRequest.Get($"{PathUtility.LocalAssetBundlePath}/{PathUtility.AssetBundleRecorderName}"))
                {
                    await webRequest.SendWebRequest();
                    IOUtility.WriteAllBytes($"{PathUtility.HotAssetBundlePath}/{PathUtility.AssetBundleRecorderName}", webRequest.downloadHandler.data);
                }
            }
        }

        private void InitAssets(AssetBundle assetBundle)
        {
            TextAsset textAsset;

#if UNITY_EDITOR
            if (assetBundle != null)
            {
                textAsset = assetBundle.LoadAsset<TextAsset>(PathUtility.EditorContentPath + "/Launcher/Lang.txt");
                bgImage.texture = assetBundle.LoadAsset<Texture>(PathUtility.EditorContentPath + "/Launcher/BG.jpg");
                assetBundle.Unload(false);
            }
            else
            {
                
                textAsset = UnityEditor.AssetDatabase.LoadAssetAtPath<TextAsset>(PathUtility.EditorContentPath + "/Launcher/Lang.txt");
                bgImage.texture = UnityEditor.AssetDatabase.LoadAssetAtPath<Texture>(PathUtility.EditorContentPath + "/Launcher/BG.jpg");
            }
#else
            textAsset = assetBundle.LoadAsset<TextAsset>("Assets/Contents/Launcher/Lang.txt");
            bgImage.texture = assetBundle.LoadAsset<Texture>("Assets/Contents/Launcher/BG.jpg");
            assetBundle.Unload(false);
#endif

            bgImage.color = Color.white;
            InitLangs(textAsset);
        }

        private void InitLangs(TextAsset textAsset)
        {
            langs.Clear();
            var langTxts = textAsset.text.Split('\n');
            foreach (var txt in langTxts)
            {
                if (txt.StartsWith("//"))
                {
                    continue;
                }
                
                var txts = txt.Trim().Split('=');
                if (txts.Length > 1)
                {
                    langs[txts[0]] = txts[1];
                }
            }
        }

        private void ShowTip(string key, Callback callback = null, bool showCancel = true, params object[] args)
        {
            tipGo.SetActive(true);
            cancelBtn.gameObject.SetActive(showCancel);
            tipTxt.text = string.Format(langs[key], args);

            sureBtn.AddListener(() =>
            {
                callback?.Invoke();
                tipGo.SetActive(false);
            }, true);
        }

        private async UniTask<bool> ShowTipAsync(string key, bool showCancel = true, params object[] args)
        {
            tipGo.SetActive(true);
            cancelBtn.gameObject.SetActive(showCancel);
            tipTxt.text = string.Format(langs[key], args);

            sureBtn.AddListener(() => tipGo.SetActive(false), true);
            return !await sureBtn.OnClickAsync().SuppressCancellationThrow();
        }

        private static void QuitGame()
        {
            Game.Instance.QuitGame();
        }

        private void OnDownloaderFinished(bool success)
        {
            if (success)
            {
                StartGame().Forget();
            }
            else
            {
                ShowTip("Tip_DownAssetError", QuitGame, false);
            }
        }

        protected virtual async UniTaskVoid StartGame()
        {
            await Game.Instance.StartGame();
            await UniTask.NextFrame();
            Destroy(gameObject);
        }

        private void OnDestroy()
        {
            Resources.UnloadAsset(bgImage.texture);
            bgImage.texture = null;
        }
    }
}