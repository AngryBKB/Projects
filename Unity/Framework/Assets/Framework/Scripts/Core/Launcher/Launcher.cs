using System.Collections;
using System.Collections.Generic;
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
            confirmAsync = transform.Find("Tip").GetComponent<XConfirmAsync>();
            bgImage = transform.Find("BG").GetComponent<RawImage>();
            
            confirmAsync.Hide();
            download.SetActive(false);
            slider.onValueChanged.AddListener(value => percent.text = $"{value:p0}");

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
#if UNITY_EDITOR
            TextAsset textAsset;
            if (GameEntry.assets.loaderType == AssetLoaderType.AssetBundle)
            {
                var keeper = gameObject.RequireComponent<AssetsKeeper>();
                var asset = GameEntry.assets.LoadAsset("Launcher/Lang.txt", typeof(TextAsset), false);
                textAsset = asset.textAsset;
                keeper.Add(asset);
                
                asset = GameEntry.assets.LoadAsset("Launcher/BG.jpg", typeof(Texture), false);
                bgImage.texture = asset.texture;
                keeper.Add(asset);
            }
            else
            {
                textAsset = UnityEditor.AssetDatabase.LoadAssetAtPath<TextAsset>(GameEntry.assets.GetAssetLoadName("Launcher/Lang.txt"));
                bgImage.texture = UnityEditor.AssetDatabase.LoadAssetAtPath<Texture>(GameEntry.assets.GetAssetLoadName("Launcher/BG.jpg"));
            }
#else
            var keeper = gameObject.RequireComponent<AssetsKeeper>();
            var asset = GameEntry.assets.LoadAsset("Launcher/Lang.txt", typeof(TextAsset), false);
            textAsset = asset.textAsset;
            keeper.Add(asset);

            asset = GameEntry.assets.LoadAsset("Launcher/BG.jpg", typeof(Texture), false);
            bgImage.texture = asset.texture;
            keeper.Add(asset);
#endif

            bgImage.color = Color.white;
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

                var context = Assets.CreateAssetOperationConext();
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
                        var confirm = confirmAsync.ShowAsync(localizations.Get("Tip_NotWiFi", GameUtility.GetDisplayFileSize(size)));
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

                yield return GameEntry.assets.SaveCatalogAsync(context);
                yield return GameEntry.assets.PostDownloadAssetAsync(context);
            }
            
            yield return StartGame();
        }

        private void ShowDownloadTip(long downloadedBytes, long downloadBytes, float downloadSpeed = -1)
        {
            var p = (float)downloadedBytes / downloadBytes;
            slider.value = p;
            percent.text = $"{p:p0}";
            progress.text = $"({GameUtility.GetDisplayFileSize(downloadedBytes)}/{GameUtility.GetDisplayFileSize(downloadBytes)})";

            if (downloadSpeed > -1)
            {
                speed.text = $"{GameUtility.GetDisplayFileSize(downloadSpeed)}/s";
            }
        }

        private static void QuitGame()
        {
            Game.Instance.QuitGame();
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