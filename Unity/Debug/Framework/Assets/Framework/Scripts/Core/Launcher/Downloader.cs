using System;
using System.IO;
using UnityEngine;
using System.Linq;
using UnityEngine.UI;
using UnityEngine.Networking;
using Cysharp.Threading.Tasks;
using System.Collections.Generic;

namespace Framework.Core
{
    public class Downloader : MonoBehaviour
    {
        private Text speed;
        private Text percent;
        private Text progress;
        private Slider slider;
        private GameObject go;

        public int maxDownloads = 3;
        public float sampleTime = 1;

        public Action<bool> onFinished;
        public Action<string, Callback, bool, object[]> showTip;
        public Func<string, bool, object[], UniTask<bool>> showTipAsync;

        private readonly List<Download> downloading = new List<Download>();
        private readonly List<Download> allDownloads = new List<Download>();

        private int index;
        private long size;
        private bool started;
        private long lastSize;
        private float lastTime;
        private NetworkReachability reachability;

        private long downloadSize
        {
            get
            {
                var result = 0L;
                for (var i = 0; i < index; i++)
                {
                    result += allDownloads[i].position;
                }

                return result;
            }
        }

        private void Awake()
        {
            go = transform.Find("Down").gameObject;
            speed = transform.Find("Down/speed").GetComponent<Text>();
            progress = transform.Find("Down/desc").GetComponent<Text>();
            percent = transform.Find("Down/percent").GetComponent<Text>();
            slider = transform.Find("Down/slider").GetComponent<Slider>();
            slider.onValueChanged.AddListener(value => percent.text = $"{value:p0}");
            go.SetActive(false);
        }

        public async UniTaskVoid Run()
        {
            var state = await CheckHotAssets();
            if (state >= 0)
            {
                OnFinish(state == 0);
                return;
            }

            if (Application.internetReachability == NetworkReachability.ReachableViaCarrierDataNetwork &&
                !await showTipAsync("Tip_NotWiFi", true, new object[] {$"{size / 1048576f:f1}"}))
            {
                return;
            }

            StartDownload();
        }

        private async UniTask<int> CheckHotAssets()
        {
#if UNITY_EDITOR
            if (!Game.Instance.checkHotUpdate)
            {
                return 0;
            }
#endif

            using (var webRequest = UnityWebRequest.Get($"{PathUtility.ServerHotAssetBundlePath}/{PathUtility.AssetBundleMD5Name}"))
            {
                try
                {
                    await webRequest.SendWebRequest();
                }
                catch (Exception e)
                {
                    Debug.LogException(e);
                }

                if (webRequest.responseCode == 404)
                {
                    return 0;
                }

                if (webRequest.IsError())
                {
                    return 1;
                }

                return CompareFiles(webRequest.downloadHandler.data) ? -1 : 0;
            }
        }

        private bool CompareFiles(byte[] bytes)
        {
            if (bytes.Length == 0)
            {
                return false;
            }

            var localPath = PathUtility.HotAssetBundlePath;
            var localFiles = IOUtility.GetFiles(localPath, selector: file => file.AltDirStyle());

            var serverBin = new BinaryBuffer(bytes);
            while (serverBin.CanRead())
            {
                var fileName = serverBin.ReadString();
                var fileMd5 = serverBin.ReadString();
                var fileSize = serverBin.ReadInt();

                var path = $"{localPath}/{fileName}";
                if (localFiles.Contains(path) && MD5.ValueFromFile(path) == fileMd5)
                {
                    continue;
                }

                var download = new Download(allDownloads.Count, fileName, fileMd5, fileSize);
                allDownloads.Add(download);
                size += fileSize;
            }

            return allDownloads.Count > 0;
        }

        private void StartDownload()
        {
            started = true;
            go.SetActive(true);
            reachability = Application.internetReachability;
        }

        private static string GetDisplaySize(float value)
        {
            return value >= 1024 ? $"{value / 1024:f1}KB" : $"{value:f1}B";
        }

        private static string GetDisplaySize2(float value)
        {
            return value >= 1048576 ? $"{value / 1048576:f1}MB" : GetDisplaySize(value);
        }

        private void Update()
        {
            if (!started)
            {
                return;
            }

            if (Application.internetReachability != reachability)
            {
                OnNetworkReachabilityChanged().Forget();
                return;
            }

            if (downloading.Count < maxDownloads && index < allDownloads.Count)
            {
                var download = allDownloads[index++];
                downloading.Add(download);
                download.Start();
            }

            for (var i = 0; i < downloading.Count; i++)
            {
                var download = downloading[i];
                if (!download.finished)
                {
                    continue;
                }

                downloading.RemoveAt(i--);
                if (!download.isError)
                {
                    continue;
                }

                OnFinish(false);
                return;
            }

            var currTime = Time.realtimeSinceStartup;
            var deltaTime = currTime - lastTime;
            if (deltaTime < sampleTime)
            {
                return;
            }

            var position = downloadSize;
            slider.value = (float) position / size;
            speed.text = $"{GetDisplaySize(Mathf.Max(position - lastSize, 0) / deltaTime)}/s";
            progress.text = $"({GetDisplaySize2(position)}/{GetDisplaySize2(size)})";

            lastTime = currTime;
            lastSize = position;

            if (downloading.Count == 0 && index == allDownloads.Count)
            {
                OnFinish(true);
            }
        }

        private async UniTaskVoid OnNetworkReachabilityChanged()
        {
            var curReachability = Application.internetReachability;
            switch (curReachability)
            {
                case NetworkReachability.NotReachable:
                {
                    OnFinish(false, false);
                    showTip("Tip_InternetDisconnect", null, false, null);
                }
                    break;
                case NetworkReachability.ReachableViaCarrierDataNetwork:
                {
                    started = false;
                    foreach (var download in downloading)
                    {
                        download.Clear();
                    }

                    if (await showTipAsync("Tip_InternetChanged", true, new object[] {$"{(size - downloadSize) / 1048576f:f1}"}))
                    {
                        for (var i = 0; i < downloading.Count; i++)
                        {
                            var download = downloading[i];
                            var temp = (Download) download.Clone();
                            downloading[i] = temp;
                            allDownloads[temp.id] = temp;
                            temp.Start();
                        }

                        StartDownload();
                    }
                }
                    break;
                case NetworkReachability.ReachableViaLocalAreaNetwork:
                    reachability = curReachability;
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        private void OnFinish(bool success, bool invokeFinished = true)
        {
            started = false;
            ClearDownloading();
            go.SetActive(false);

            if (invokeFinished)
            {
                onFinished(success);
            }
        }

        private void ClearDownloading()
        {
            foreach (var download in downloading)
            {
                download.Clear();
            }

            downloading.Clear();
        }

        private void OnDestroy()
        {
            ClearDownloading();
        }
    }

    public class Download : DownloadHandlerScript, ICloneable
    {
        public int id { get; }

        public int size { get; }

        public string md5 { get; }

        public string name { get; }

        public bool isError { get; private set; }

        public int position { get; private set; }

        public bool finished { get; private set; }

        private string url => $"{PathUtility.ServerHotAssetBundlePath}/{name}";

        private string savePath => $"{PathUtility.HotAssetBundlePath}/{name}";

        private FileStream stream;
        private UnityWebRequest request;

        public Download(int id, string name, string md5, int size)
        {
            this.id = id;
            this.name = name;
            this.md5 = md5;
            this.size = size;
        }

        public void Start()
        {
            stream = IOUtility.FileStream(savePath, FileMode.Create, FileAccess.ReadWrite);
            request = UnityWebRequest.Get(url);
            request.downloadHandler = this;
            request.SendWebRequest();
        }

        protected override bool ReceiveData(byte[] buffer, int length)
        {
            if (finished)
            {
                return false;
            }

            stream.Write(buffer, 0, length);
            position += length;
            return true;
        }

        protected override void CompleteContent()
        {
            stream.Seek(0, SeekOrigin.Begin);
            isError = request.IsError() || MD5.Value(stream) != md5;
            Debug.LogError($"[Downloader] download file(isError:{isError}):{name}");

            Clear();
        }

        public void Clear()
        {
            finished = true;
            stream?.Dispose();
            request?.Dispose();
            stream = null;
            request = null;
            Dispose();
        }

        public object Clone()
        {
            return new Download(id, name, md5, size);
        }
    }
}