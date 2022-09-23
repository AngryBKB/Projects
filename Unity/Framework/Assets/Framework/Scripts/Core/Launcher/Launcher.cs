using System.Collections;
using UnityEngine;
using UnityEngine.UI;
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
        
        private HotDownloader downloader;

        private readonly LocalizationHelper localization = new LocalizationHelper();

        private void Awake()
        {
            bgImage = transform.Find("BG").GetComponent<RawImage>();

            tipGo = transform.Find("Tip").gameObject;
            tipTxt = transform.Find("Tip/text").GetComponent<Text>();
            cancelBtn = transform.Find("Tip/cancelBtn").GetComponent<Button>();
            sureBtn = transform.Find("Tip/sureBtn").GetComponent<Button>();
            cancelBtn.onClick.AddListener(QuitGame);
            tipGo.SetActive(false);

            downloader = GetComponent<HotDownloader>();
            downloader.showTip = ShowTip;
            //downloader.showTipAsync = ShowTipAsync;
            downloader.onFinished = OnDownloaderFinished;
        }

        public void Run(AssetBundle assetBundle)
        {
            StartCoroutine(RunCoroutine(assetBundle));
        }

        private IEnumerator RunCoroutine(AssetBundle assetBundle)
        {
            InitAssets(assetBundle);
            if (Application.internetReachability == NetworkReachability.NotReachable)
            {
                ShowTip("Tip_NoInternet", QuitGame, false);
            }
            else
            {
                yield return CheckLocalAssets();
                yield return downloader.Run();
            }
        }

        private static IEnumerator CheckLocalAssets()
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
                    yield return webRequest.SendWebRequest();
                    if (webRequest.downloadHandler.data != null)
                    {
                        IOUtility.WriteAllBytes($"{PathUtility.HotAssetBundlePath}/{PathUtility.AssetBundleRecorderName}", webRequest.downloadHandler.data);
                    }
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
            localization.ParseLanguage(textAsset.text);
        }

        private void ShowTip(string key, Callback callback = null, bool showCancel = true, params object[] args)
        {
            tipGo.SetActive(true);
            cancelBtn.gameObject.SetActive(showCancel);
            tipTxt.text = localization.Get(key, args);

            sureBtn.AddListener(() =>
            {
                callback?.Invoke();
                tipGo.SetActive(false);
            }, true);
        }

        // private async UniTask<bool> ShowTipAsync(string key, bool showCancel = true, params object[] args)
        // {
        //     tipGo.SetActive(true);
        //     cancelBtn.gameObject.SetActive(showCancel);
        //     tipTxt.text = localization.Get(key, args);
        //
        //     sureBtn.AddListener(() => tipGo.SetActive(false), true);
        //     return !await sureBtn.OnClickAsync().SuppressCancellationThrow();
        // }

        private static void QuitGame()
        {
            Game.Instance.QuitGame();
        }

        private void OnDownloaderFinished(bool success)
        {
            if (success)
            {
                //StartGame().Forget();
                StartCoroutine(StartGame());
            }
            else
            {
                ShowTip("Tip_DownAssetError", QuitGame, false);
            }
        }

        protected virtual IEnumerator StartGame()
        {
            yield return Game.Instance.StartGame();
            yield return null;
            Destroy(gameObject);
        }

        private void OnDestroy()
        {
            Resources.UnloadAsset(bgImage.texture);
            bgImage.texture = null;
        }
    }
}