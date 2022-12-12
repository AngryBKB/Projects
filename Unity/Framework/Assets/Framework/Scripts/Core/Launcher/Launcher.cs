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
            
            confirmAsync.Hide();
            download.SetActive(false);

            var rect = GetComponent<RectTransform>();
            var offset = UIRoot.GetDefaultOffset();
            rect.offsetMin = new Vector2(offset.x, offset.z);
            rect.offsetMax = new Vector2(-offset.y, -offset.w);
        }

        public void Run(AssetBundle assetBundle)
        {
            StartCoroutine(RunCoroutine(assetBundle));
        }

        private IEnumerator RunCoroutine(AssetBundle assetBundle)
        {
            InitAssets(assetBundle);
            
            if (GameEntry.assets.GetMode() == AssetsMode.Updatable)
            {
                if (Application.internetReachability == NetworkReachability.NotReachable)
                {
                    confirmAsync.ShowTip(localizations.Get("Tip_NoInternet"), _ => QuitGame(), false);
                    yield break;
                }

                var operation = GameEntry.assets.CheckCatalogAsync();
                yield return operation;

                if (operation.isError)
                {
                    confirmAsync.ShowTip(localizations.Get("Tip_DownAssetError"), _ => QuitGame(), false);
                    yield break;
                }

                operation = GameEntry.assets.UpdateCatalogAsync(operation);
                yield return operation;

                if (operation.isError)
                {
                    confirmAsync.ShowTip(localizations.Get("Tip_DownAssetError"), _ => QuitGame(), false);
                    yield break;
                }

                var updateCatalogAsync = operation as AssetLoader.UpdateCatalogOperation;
                var size = updateCatalogAsync.downloadSize;
                if (size > 0)
                {
                    if (Application.internetReachability == NetworkReachability.ReachableViaCarrierDataNetwork)
                    {
                        var confirm = confirmAsync.ShowTipAsync(localizations.Get("Tip_NotWiFi", GetDisplaySize(size)));
                        yield return confirm;
                        if (confirm.state == XConfirmState.Cancel)
                        {
                            QuitGame();
                            yield break;
                        }
                    }

                    var downloadAsync = GameEntry.assets.DownloadAssetAsync(updateCatalogAsync, maxDownloadCount, maxTryCount) as AssetLoader.DownloadOperation;

                    download.SetActive(true);

                    var waitTime = 0.1f;
                    long lastDownloadedSize = 0;
                    while (!downloadAsync.isDone)
                    {
                        var downloadedSize = downloadAsync.downloadedBytes;
                        waitTime -= Time.deltaTime;
                        if (waitTime <= 0)
                        {
                            var downloadSpeed = (downloadedSize - lastDownloadedSize) / sampleTime;
                            ShowDownloadTip(downloadedSize, size, downloadSpeed);
                            lastDownloadedSize = downloadedSize;
                            waitTime = sampleTime;
                        }
                        else
                        {
                            ShowDownloadTip(downloadedSize, size);
                        }

                        yield return null;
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
                    //yield return GameEntry.assets.SaveCatalogAsync(updateCatalogAsync);
                }

                yield return GameEntry.assets.PostDownloadAssetAsync(updateCatalogAsync);
            }
            
            yield return StartGame();
        }

        private void ShowDownloadTip(long downloadedBytes, long downloadBytes, float downloadSpeed = -1)
        {
            var p = (float)downloadedBytes / downloadBytes;
            slider.value = p;
            percent.text = $"{p:p0}";
            progress.text = $"({GetDisplaySize(downloadedBytes)}/{GetDisplaySize(downloadBytes)})";

            if (downloadSpeed > -1)
            {
                speed.text = $"{GetDisplaySize(downloadSpeed)}/s";
            }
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

        private void InitAssets(AssetBundle assetBundle)
        {
#if UNITY_EDITOR
            TextAsset textAsset;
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
            var textAsset = assetBundle.LoadAsset<TextAsset>(GameEntry.assets.GetAssetLoadName("Launcher/Lang.txt"));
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