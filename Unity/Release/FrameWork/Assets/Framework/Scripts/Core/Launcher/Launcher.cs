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

        private GameObject enterGo;
        private Button enterBtn;

        private RawImage bgImage;
        private AudioSource bgAudio;

        private Downloader downloader;

        private readonly Dictionary<string, string> langs = new Dictionary<string, string>();

        private void Awake()
        {
            bgAudio = GetComponent<AudioSource>();
            bgImage = transform.Find("BG").GetComponent<RawImage>();

            tipGo = transform.Find("Tip").gameObject;
            tipTxt = transform.Find("Tip/text").GetComponent<Text>();
            cancelBtn = transform.Find("Tip/cancelBtn").GetComponent<Button>();
            sureBtn = transform.Find("Tip/sureBtn").GetComponent<Button>();
            cancelBtn.onClick.AddListener(QuitGame);
            tipGo.SetActive(false);

            enterGo = transform.Find("Enter").gameObject;
            enterBtn = transform.Find("Enter/enterBtn").GetComponent<Button>();
            enterBtn.onClick.AddListener(StartGame);
            enterGo.SetActive(false);

            downloader = transform.GetComponent<Downloader>();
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
            if (!System.IO.File.Exists(PathUtility.AssetBundleRecorderFilePath) || 
                Application.version != PlayerPrefs.GetString("AppVersion", ""))
#endif
            {
                PlayerPrefs.SetString("AppVersion", Application.version);
                using (var webRequest = UnityWebRequest.Get($"{PathUtility.LocalAssetBundlePath}/{PathUtility.AssetBundleRecorderFile}"))
                {
                    await webRequest.SendWebRequest();
                    IOUtility.WriteAllBytes(PathUtility.AssetBundleRecorderFilePath, webRequest.downloadHandler.data);
                    PlayerPrefs.Save();
                }
            }
        }

        private void InitAssets(AssetBundle assetBundle)
        {
            TextAsset textAsset;

#if UNITY_EDITOR
            if (assetBundle != null)
            {
                textAsset = assetBundle.LoadAsset<TextAsset>("Assets/Resources/Launcher/Lang.txt");
                bgAudio.clip = assetBundle.LoadAsset<AudioClip>("Assets/Resources/Launcher/BGM.ogg");
                bgImage.texture = assetBundle.LoadAsset<Texture>("Assets/Resources/Launcher/BackGround.jpg");
                assetBundle.Unload(false);
            }
            else
            {
                textAsset = Resources.Load<TextAsset>("Launcher/Lang");
                bgAudio.clip = Resources.Load<AudioClip>("Launcher/BGM");
                bgImage.texture = Resources.Load<Texture>("Launcher/BackGround");
            }
#else
            textAsset = assetBundle.LoadAsset<TextAsset>("Assets/Resources/Launcher/Lang.txt");
            bgAudio.clip = assetBundle.LoadAsset<AudioClip>("Assets/Resources/Launcher/BGM.ogg");
            bgImage.texture = assetBundle.LoadAsset<Texture>("Assets/Resources/Launcher/BackGround.jpg");
            assetBundle.Unload(false);
#endif

            bgAudio.Play();
            bgImage.color = Color.white;
            InitLangs(textAsset);
        }

        private void InitLangs(TextAsset textAsset)
        {
            langs.Clear();
            var langTxts = textAsset.text.Split('\n');
            foreach (var txt in langTxts)
            {
                var txts = txt.Trim('\r').Split('=');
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
                enterGo.SetActive(true);
            }
            else
            {
                ShowTip("Tip_DownAssetError", QuitGame, false);
            }
        }

        protected virtual void StartGame()
        {
            Game.Instance.StartGame();
            Destroy(gameObject);
        }

        private void OnDestroy()
        {
            Resources.UnloadAsset(bgAudio.clip);
            Resources.UnloadAsset(bgImage.texture);

            bgAudio.clip = null;
            bgImage.texture = null;
        }
    }
}