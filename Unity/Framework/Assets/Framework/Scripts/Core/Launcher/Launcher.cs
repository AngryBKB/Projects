using TMPro;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace Framework.Core
{
    public class Launcher : MonoBehaviour
    {
        private XConfirmAsync confirmAsync;
        private RawImage bg;
        private TextMeshProUGUI speed;
        private TextMeshProUGUI percent;
        private TextMeshProUGUI progress;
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
            speed = transform.Find("Download/speed").GetComponent<TextMeshProUGUI>();
            progress = transform.Find("Download/desc").GetComponent<TextMeshProUGUI>();
            percent = transform.Find("Download/percent").GetComponent<TextMeshProUGUI>();
            slider = transform.Find("Download/slider").GetComponent<Slider>();
            confirmAsync = transform.Find("Tip").GetComponent<XConfirmAsync>();
            bg = transform.Find("BG").GetComponent<RawImage>();
            
            confirmAsync.Hide();
            download.SetActive(false);
            slider.onValueChanged.AddListener(value => percent.text = value.ToString("P0"));

            var rect = GetComponent<RectTransform>();
            var offset = UIRoot.GetDefaultOffset();
            UIUtility.SetUIOffset(rect, offset);
        }

        protected virtual IEnumerator Start()
        {
            InitAssets();
            yield return AssetsCoroutine();
        }

        private void InitAssets()
        {
            var keeper = gameObject.RequireComponent<AssetsKeeper>();
            var asset = Assets.current.LoadAsset<TextAsset>("Launcher/Lang.txt");
            localizations.Parse(asset.textAsset.text);
            keeper.Add(asset);
            asset.Release();
                
            asset = Assets.current.LoadAsset<Texture>("Launcher/BG.jpg");
            bg.texture = asset.texture;
            bg.color = Color.white;
            keeper.Add(asset);
            asset.Release();
        }

        private IEnumerator AssetsCoroutine()
        {
            if (Assets.current.GetMode() == AssetsMode.Updatable)
            {
                if (Application.internetReachability == NetworkReachability.NotReachable)
                {
                    confirmAsync.Show(localizations.Get("Tip_NoInternet"), QuitGameConfirm, false);
                    yield break;
                }

                var context = Assets.current.CreateAssetOperationContext();
                var operation = Assets.current.CheckCatalogAsync(context);
                yield return operation;

                if (operation.isError)
                {
                    confirmAsync.Show(localizations.Get("Tip_DownAssetError"), QuitGameConfirm, false);
                    yield break;
                }

                operation = Assets.current.UpdateCatalogAsync(context);
                yield return operation;

                if (operation.isError)
                {
                    confirmAsync.Show(localizations.Get("Tip_DownAssetError"), QuitGameConfirm, false);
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

                    operation = Assets.current.DownloadAssetAsync(context, maxDownloadCount, maxTryCount);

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
                        confirmAsync.Show(localizations.Get("Tip_DownAssetError"), QuitGameConfirm, false);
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

                operation = Assets.current.PostDownloadAssetAsync(context);
                yield return operation;

                if (operation.isError)
                {
                    confirmAsync.Show(localizations.Get("Tip_DownAssetError"), QuitGameConfirm, false);
                    yield break;
                }

                if (context.needRestart)
                {
                    confirmAsync.Show(localizations.Get("Tip_Restart"), QuitGameConfirm, false);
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
            progress.text = StringUtility.Format("({0}/{1})", GameUtility.GetDisplaySize(downloadedBytes), GameUtility.GetDisplaySize(downloadBytes));

            if (downloadSpeed > -1)
            {
                speed.text = StringUtility.Format("{0}/s", GameUtility.GetDisplaySize(downloadSpeed, StringUtility.ToString(0)));
            }
        }

        private static void QuitGameConfirm(XConfirmState state)
        {
            QuitGame();
        }
        
        private static void QuitGame()
        {
            GameApplication.TryQuitGame();
        }

        protected virtual IEnumerator StartGame()
        {
            yield return GameApplication.Instance.StartGame();
            Close();
        }

        public virtual void Close()
        {
            Destroy(gameObject);
        }
        
        protected virtual void OnDestroy()
        {
            try
            {
                if (gameObject.TryGetComponent(out AssetsKeeper assetsKeeper))
                {
                    assetsKeeper.Release();
                }

                Assets.current.UnloadUnusedAssets();
            }
            catch
            {
                // ignored
            }
        }
    }
}