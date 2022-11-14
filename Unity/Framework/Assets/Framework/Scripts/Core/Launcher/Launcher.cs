using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace Framework.Core
{
    public class Launcher : MonoBehaviour
    {
        private XComfirmAsync comfirmAsync;
        private RawImage bgImage;
        private HotDownloader downloader;

        private readonly Localizations localizations = new Localizations();

        private void Awake()
        {
            bgImage = transform.Find("BG").GetComponent<RawImage>();
            comfirmAsync = transform.Find("Tip").GetComponent<XComfirmAsync>();
            comfirmAsync.Init();
            comfirmAsync.Hide();

            downloader = GetComponent<HotDownloader>();
            //downloader.showTip = ShowTip;
            //downloader.showTipAsync = ShowTipAsync;
            //downloader.onFinished = OnDownloaderFinished;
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
                comfirmAsync.ShowTip(localizations.Get("Tip_NoInternet"), _ => QuitGame(), false);
                yield break;
            }

            //yield return CheckLocalAssets();
            //yield return downloader.Run();
            var catalogAsync = GameEntry.assets.CheckCatalogUpdateAsync();
            yield return catalogAsync;

            if (catalogAsync.isError)
            {
                comfirmAsync.ShowTip(localizations.Get("Tip_DownAssetError"), _ => QuitGame(), false);
                yield break;
            }

            var size = GameEntry.assets.GetDownloadAssetSize(catalogAsync);
            if (size > 0)
            {
                if (Application.internetReachability == NetworkReachability.ReachableViaCarrierDataNetwork)
                {
                    var operation = comfirmAsync.ShowTipAsync(localizations.Get("Tip_NotWiFi", $"{size / 1048576f:f1}"));
                    yield return operation;
                    if (operation.state == XConfirmState.Cancel)
                    {
                        QuitGame();
                        yield break;
                    }
                }
                    
                var downloadAsync = GameEntry.assets.DownloadAssetAsync(catalogAsync) as AssetLoader.DownloadOperation;
                while (!downloadAsync.isDone)
                {
                    Debug.LogError(downloadAsync.downloadedBytes);
                    yield return null;
                }
            }
                
            yield return StartGame();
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
                comfirmAsync.ShowTip(localizations.Get("Tip_DownAssetError"), _ => QuitGame(), false);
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