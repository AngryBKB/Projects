using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace Framework.Core
{
    public class Launcher : MonoBehaviour
    {
        private XConfirmAsync confirmAsync;
        private RawImage bgImage;
        
        private Text speed;
        private Text percent;
        private Text progress;
        private Slider slider;
        private GameObject download;
        
        [Range(1, 10)]
        public int maxTryCount = 3;
        [Range(1, 10)]
        public int maxDownloadCount = 3;
        [Range(0.001f, 10)]
        public float sampleTime = 1;

        private readonly Localizations localizations = new Localizations();

        private void Awake()
        {
            download = transform.Find("Download").gameObject;
            speed = transform.Find("Download/speed").GetComponent<Text>();
            progress = transform.Find("Download/desc").GetComponent<Text>();
            percent = transform.Find("Download/percent").GetComponent<Text>();
            slider = transform.Find("Download/slider").GetComponent<Slider>();
            slider.onValueChanged.AddListener(value => percent.text = $"{value:p0}");
            
            confirmAsync = transform.Find("Tip").GetComponent<XConfirmAsync>();
            bgImage = transform.Find("BG").GetComponent<RawImage>();
            
            confirmAsync.Init();
            confirmAsync.Hide();
            download.SetActive(false);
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
                confirmAsync.ShowTip(localizations.Get("Tip_NoInternet"), _ => QuitGame(), false);
                yield break;
            }
            
            var catalogAsync = GameEntry.assets.CheckCatalogUpdateAsync() as AssetLoader.CheckCatalogOperation;
            yield return catalogAsync;

            if (catalogAsync.isError)
            {
                confirmAsync.ShowTip(localizations.Get("Tip_DownAssetError"), _ => QuitGame(), false);
                yield break;
            }

            var size = catalogAsync.downloadSize;
            if (size > 0)
            {
                if (Application.internetReachability == NetworkReachability.ReachableViaCarrierDataNetwork)
                {
                    var operation = confirmAsync.ShowTipAsync(localizations.Get("Tip_NotWiFi", GetDisplaySize(size)));
                    yield return operation;
                    if (operation.state == XConfirmState.Cancel)
                    {
                        QuitGame();
                        yield break;
                    }
                }
                
                var downloadAsync = GameEntry.assets.DownloadAssetAsync(catalogAsync) as AssetLoader.DownloadOperation;
                downloadAsync.maxTryCount = maxTryCount;
                downloadAsync.maxDownloadCount = maxDownloadCount;

                download.SetActive(true);
                var waitSample = new WaitForSeconds(sampleTime);

                long lastDownloadedSize = 0;
                while (!downloadAsync.isDone)
                {
                    var downloadedSize = downloadAsync.downloadedBytes;
                    var downloadSpeed = (downloadedSize - lastDownloadedSize) / sampleTime;
                    ShowDownloadTip(downloadedSize, size, downloadSpeed);
                    lastDownloadedSize = downloadedSize;
                    yield return waitSample;
                } 
                
                if (downloadAsync.isError)
                {
                    confirmAsync.ShowTip(localizations.Get("Tip_DownAssetError"), _ => QuitGame(), false);
                    yield break;
                }

                {
                    var downloadedSize = downloadAsync.downloadedBytes;
                    var downloadSpeed = (downloadedSize - lastDownloadedSize) / sampleTime;
                    ShowDownloadTip(downloadedSize, size, downloadSpeed);
                }

                yield return new WaitForSeconds(sampleTime / 2);
                download.SetActive(false);
                yield return GameEntry.assets.SaveCatalogAsync(catalogAsync);
            }
            
            yield return StartGame();
        }

        private void ShowDownloadTip(long downloadedBytes, long downloadBytes, float downloadSpeed)
        {
            slider.value = (float) downloadedBytes / downloadBytes;
            speed.text = $"{GetDisplaySize(downloadSpeed)}/s";
            progress.text = $"({GetDisplaySize(downloadedBytes)}/{GetDisplaySize(downloadBytes)})";
        }

        private static string GetDisplaySize(float value)
        {
            if (value > 1048576)
            {
                return $"{value / 1048576:f1}MB";
            }

            if (value > 1024)
            {
                return $"{value / 1024:f1}KB";
            }
            
            return $"{value:f1}B";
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

        private static void QuitGame()
        {
            Game.Instance.QuitGame();
        }

        private void OnDownloaderFinished(bool success)
        {
            if (success)
            {
                StartCoroutine(StartGame());
            }
            else
            {
                confirmAsync.ShowTip(localizations.Get("Tip_DownAssetError"), _ => QuitGame(), false);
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