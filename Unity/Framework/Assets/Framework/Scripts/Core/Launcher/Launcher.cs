using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace Framework.Core
{
    public class Launcher : MonoBehaviour
    {
        private XConfirmAsync confirmAsync;
        private RawImage bg;
        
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

        protected virtual void Awake()
        {
            download = transform.Find("Download").gameObject;
            speed = transform.Find("Download/speed").GetComponent<Text>();
            progress = transform.Find("Download/desc").GetComponent<Text>();
            percent = transform.Find("Download/percent").GetComponent<Text>();
            slider = transform.Find("Download/slider").GetComponent<Slider>();
            confirmAsync = transform.Find("Tip").GetComponent<XConfirmAsync>();
            bg = transform.Find("BG").GetComponent<RawImage>();
            
            confirmAsync.Hide();
            download.SetActive(false);
            slider.onValueChanged.AddListener(value => percent.text = value.ToString("P0"));

            var rect = GetComponent<RectTransform>();
            var offset = UIRoot.GetDefaultOffset();
            rect.offsetMin = new Vector2(offset.x, offset.z);
            rect.offsetMax = new Vector2(-offset.y, -offset.w);
        }

        public void Run()
        {
            InitAssets();
            StartCoroutine(AssetsCoroutine());
        }

        private void InitAssets()
        {
            var keeper = gameObject.RequireComponent<AssetsKeeper>();
            var asset = GameEntry.assets.LoadAsset("Launcher/Lang.txt", typeof(TextAsset), false);
            var textAsset = asset.textAsset;
            keeper.Add(asset);
            asset.Release();
                
            asset = GameEntry.assets.LoadAsset("Launcher/BG.jpg", typeof(Texture), false);
            bg.texture = asset.texture;
            keeper.Add(asset);
            asset.Release();

            bg.color = Color.white;
            localizations.Parse(textAsset.text);
        }

        private IEnumerator AssetsCoroutine()
        {
            if (GameEntry.assets.GetMode() == AssetsMode.Updatable)
            {
                if (Application.internetReachability == NetworkReachability.NotReachable)
                {
                    confirmAsync.Show(localizations.Get("Tip_NoInternet"), _ => QuitGame(), false);
                    yield break;
                }

                var context = GameEntry.assets.CreateAssetOperationConext();
                var operation = GameEntry.assets.CheckCatalogAsync(context);
                yield return operation;

                if (operation.isError)
                {
                    confirmAsync.Show(localizations.Get("Tip_DownAssetError"), _ => QuitGame(), false);
                    yield break;
                }

                operation = GameEntry.assets.UpdateCatalogAsync(context);
                yield return operation;

                if (operation.isError)
                {
                    confirmAsync.Show(localizations.Get("Tip_DownAssetError"), _ => QuitGame(), false);
                    yield break;
                }

                var size = context.downloadSize;
                if (size > 0)
                {
                    if (Application.internetReachability == NetworkReachability.ReachableViaCarrierDataNetwork)
                    {
                        var confirm = confirmAsync.ShowAsync(localizations.Get("Tip_NotWiFi", GameUtility.GetDisplaySize(size)));
                        yield return confirm;
                        if (confirm.state == XConfirmState.Cancel)
                        {
                            QuitGame();
                            yield break;
                        }
                    }

                    operation = GameEntry.assets.DownloadAssetAsync(context, maxDownloadCount, maxTryCount);

                    download.SetActive(true);

                    var waitTime = 0.1f;
                    var lastDownloadedSize = 0;
                    while (!operation.isDone)
                    {
                        var downloadedSize = context.downloadedBytes;
                        var downloadSpeed = -1f;
                        waitTime -= Time.deltaTime;
                        if (waitTime <= 0)
                        {
                            downloadSpeed = (downloadedSize - lastDownloadedSize) / sampleTime;
                            lastDownloadedSize = downloadedSize;
                            waitTime = sampleTime;
                        }

                        ShowDownloadTip(downloadedSize, size, downloadSpeed);
                        yield return null;
                    }

                    if (operation.isError)
                    {
                        confirmAsync.Show(localizations.Get("Tip_DownAssetError"), _ => QuitGame(), false);
                        yield break;
                    }

                    {
                        var downloadedSize = context.downloadedBytes;
                        var downloadSpeed = (downloadedSize - lastDownloadedSize) / sampleTime;
                        ShowDownloadTip(downloadedSize, size, downloadSpeed);
                    }

                    yield return new WaitForSeconds(sampleTime / 2);
                    download.SetActive(false);
                }

                yield return GameEntry.assets.PostDownloadAssetAsync(context);

                if (context.needRestart)
                {
                    confirmAsync.Show(localizations.Get("Tip_Restart"), _ => QuitGame(), false);
                    yield break;
                }
            }
            
            yield return StartGame();
        }

        private void ShowDownloadTip(long downloadedBytes, long downloadBytes, float downloadSpeed = -1)
        {
            var p = (float)downloadedBytes / downloadBytes;
            slider.value = p;
            percent.text = p.ToString("P0");
            progress.text = $"({GameUtility.GetDisplaySize(downloadedBytes)}/{GameUtility.GetDisplaySize(downloadBytes)})";

            if (downloadSpeed > -1)
            {
                speed.text = $"{GameUtility.GetDisplaySize(downloadSpeed, StringUtility.ToString(0))}/s";
            }
        }

        private static void QuitGame()
        {
            if (Game.Instance)
            {
                Game.Instance.QuitGame();
            }
        }

        protected virtual IEnumerator StartGame()
        {
            yield return Game.Instance.StartGame();
            Destroy(gameObject);
        }

        protected virtual void OnDestroy()
        {
            GameEntry.assets.UnloadUnusedAssets();
        }
    }
}