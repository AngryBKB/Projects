using System.Collections;
using UnityEngine;
using UnityEngine.UI;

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

        private readonly Localizations localizations = new Localizations();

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
                //yield return CheckLocalAssets();
                //yield return downloader.Run();
                var catalogAsync = GameEntry.assets.CheckCatalogUpdateAsync() as AssetLoader.CatalogOperation;
                yield return catalogAsync;

                var size = GameEntry.assets.GetDownloadAssetSize(catalogAsync);
                if (size > 0)
                {
                    var downloadAsync = GameEntry.assets.DownloadAssetAsync(catalogAsync);
                    yield return downloadAsync;
                }
            }
        }

        private static IEnumerator CheckLocalAssets()
        {
// #if !UNITY_EDITOR
//             var lastVersion = PlayerPrefs.GetString("AppVersion", "");
//             if (Application.version != lastVersion)
//             {
//                 Log.Error($"clear last version({lastVersion}) assets");
//                 IOUtility.ClearDirectory(PathUtility.HotAssetBundlePath);
//                 PlayerPrefs.SetString("AppVersion", Application.version);
//                 PlayerPrefs.Save();
//             }
//
//             if (!System.IO.File.Exists($"{PathUtility.HotAssetBundlePath}/{AssetsManifest.AssetsManifestName}"))
// #endif
//             {
//                 using (var webRequest = UnityWebRequest.Get($"{PathUtility.LocalAssetBundlePath}/{AssetsManifest.AssetsManifestName}"))
//                 {
//                     yield return webRequest.SendWebRequest();
//                     if (webRequest.downloadHandler.data != null)
//                     {
//                         IOUtility.WriteAllBytes($"{PathUtility.HotAssetBundlePath}/{AssetsManifest.AssetsManifestName}", webRequest.downloadHandler.data);
//                     }
//                 }
//             }
            yield break;
        }

        private void InitAssets(AssetBundle assetBundle)
        {
            TextAsset textAsset;

#if UNITY_EDITOR
            if (assetBundle != null)
            {
                textAsset = assetBundle.LoadAsset<TextAsset>(GameEntry.assets.GetAssetLoadName("Launcher/Lang.txt"));
                bgImage.texture = assetBundle.LoadAsset<Texture>(GameEntry.assets.GetAssetLoadName("Launcher/BG.jpg"));
                assetBundle.Unload(false);
            }
            else
            {
                textAsset = UnityEditor.AssetDatabase.LoadAssetAtPath<TextAsset>(GameEntry.assets.GetAssetLoadName("Launcher/Lang.txt"));
                bgImage.texture = UnityEditor.AssetDatabase.LoadAssetAtPath<Texture>(GameEntry.assets.GetAssetLoadName("Launcher/BG.jpg"));
            }
#else
            textAsset = assetBundle.LoadAsset<TextAsset>(GameEntry.assets.GetAssetLoadName("Launcher/Lang.txt"));
            bgImage.texture = assetBundle.LoadAsset<Texture>(GameEntry.assets.GetAssetLoadName("Launcher/BG.jpg"));
            assetBundle.Unload(false);
#endif

            bgImage.color = Color.white;
            localizations.Parse(textAsset.text);
        }

        private void ShowTip(string key, Callback callback = null, bool showCancel = true, params object[] args)
        {
            tipGo.SetActive(true);
            cancelBtn.gameObject.SetActive(showCancel);
            tipTxt.text = localizations.Get(key, args);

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