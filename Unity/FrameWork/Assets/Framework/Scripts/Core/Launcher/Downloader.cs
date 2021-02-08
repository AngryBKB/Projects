using System;
using System.IO;
using UnityEngine;
using System.Linq;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine.Networking;
using UnityEngine.UI;

namespace Framework.Core {
    public class Downloader : MonoBehaviour {
        public int maxDownloads = 3;
        public float sampleTime = 1;
        
        private readonly List<Download> progressing = new List<Download>();
        public Func<string, bool, object[], UniTask<bool>> showTipAsync;
        public Action<bool> onFinished;
        
        public int downloadIndex;
        public float lastTime;
        public long lastSize;
        public bool started;

        private Text percent;
        private Text speed;
        private Text progress;
        private Slider slider;
        
        private long size { get; set; }
        private long position { get; set; }

        private List<Download> downloads { get; } = new List<Download>();
        
        private long downloadSize {
            get {
                var result = 0L;
                for (var i = 0; i < downloadIndex; i++) {
                    result += downloads[i].position;
                }

                return result;
            }
        }

        private void Awake() {
            speed = transform.Find("speed").GetComponent<Text>();
            percent = transform.Find("percent").GetComponent<Text>();
            progress = transform.Find("desc").GetComponent<Text>();
            slider = transform.Find("slider").GetComponent<Slider>();
            gameObject.SetActive(false);
        }

        public async UniTaskVoid Run() {
            var state = await CheckHotAssets();
            if (state >= 0) {
                OnFinish(state == 0);
                return;
            }

            if (Application.internetReachability == NetworkReachability.ReachableViaLocalAreaNetwork &&
            !await showTipAsync("Tip_NotWiFi", true, new object[]{ $"{size / 1048576f:f1}"})) {
                Log.Error("Tip_NotWiFi showTipAsync: " + false);
                return;
            }

            StartDownload();
        }
        
        private async UniTask<int> CheckHotAssets() {
#if UNITY_EDITOR
            if (!Game.Instance.checkHotUpdate) {
                return 0;
            }
#endif

            using var webRequest = UnityWebRequest.Get($"{PathUtility.ServerHotAssetBundlePath}/{PathUtility.AssetBundleMD5File}");
            await webRequest.SendWebRequest();
            if (webRequest.responseCode == 404) {
                return 0;
            }

            if (webRequest.result > UnityWebRequest.Result.Success) {
                return 1;
            }
                
            return CompareFiles(webRequest.downloadHandler.data) ? -1 : 0;
        }
        
        private bool CompareFiles(byte[] bytes) {
            if (bytes.Length == 0) {
                return false;
            }
            
            var localPath = PathUtility.HotAssetBundlePath;
            var localFiles = IOUtility.GetFiles(localPath, selector: file => file.AltDirStyle());

            var serverBin = new BinaryBuffer(bytes);
            while (serverBin.CanRead()) {
                var fileName = serverBin.ReadString();
                var fileMd5 = serverBin.ReadString();
                var fileSize = serverBin.ReadInt();

                var path = $"{localPath}/{fileName}";
                if (localFiles.Contains(path) && MD5.ValueFromFile(path) == fileMd5) {
                    continue;
                }
                
                var download = new Download(downloads.Count, fileName, fileMd5, fileSize);
                downloads.Add(download);
                size += fileSize;
            }

            return downloads.Count > 0;
        }

        private void StartDownload() {
            started = true;
            gameObject.SetActive(true);
            Log.Error("StartDownload: " + started);
        }

        private static string GetDisplaySpeed(float value) {
            if (value >= 1048576) {
                return $"{value / 1048576f:f1}MB/s";
            }
            
            if (value >= 1024) {
                return $"{value / 1024:f1}KB/s";
            }
            
            return $"{value:f1}B/s";
        }

        private static string GetDisplaySize(long value) {
            if (value >= 1048576) {
                return $"{value / 1048576f:f1}MB";
            }
            
            if (value >= 1024) {
                return $"{value / 1024:f1}KB";
            }
            
            return $"{value:f1}B";
        }

        private void Update() {
            if (!started) {
                return;
            }

            if (progressing.Count < maxDownloads && downloadIndex < downloads.Count) {
                var item = downloads[downloadIndex++];
                progressing.Add(item);
                item.Start();
            }

            for (var i = 0; i < progressing.Count; i++) {
                var item = progressing[i];
                if (!item.finished) {
                    continue;
                }

                progressing.RemoveAt(i--);
                if (!item.isError) {
                    continue;
                }
                
                OnFinish(false);
                return;
            }

            var currTime = Time.realtimeSinceStartup;
            var deltaTime = currTime - lastTime;
            if (deltaTime < sampleTime) {
                return;
            }

            position = downloadSize;
            var value = (float) position / size;
            slider.value = value;
            speed.text = GetDisplaySpeed((position - lastSize) / deltaTime);
            percent.text = value.ToString("P0");
            progress.text = $"({GetDisplaySize(position)}/{GetDisplaySize(size)})";

            lastTime = currTime;
            lastSize = position;
            
            if (progressing.Count == 0 && downloadIndex >= downloads.Count) {
                OnFinish(true);
            }
        }

        private void OnFinish(bool success) {
            Log.Error("OnDownloaderFinished: " + success);
            foreach (var download in progressing) {
                download.Clear();
            }
            
            started = false;
            gameObject.SetActive(false);
            onFinished(success);
        }

        private void OnDestroy() {
            foreach (var download in progressing) {
                download.Clear();
            }
        }
    }
    
    public class Download : DownloadHandlerScript {
        public int id { get; }

        public string name { get; }

        public int size { get; }

        public string md5 { get; }
        
        public bool isError { get; private set; }
        
        public bool finished { get; private set; }
        
        public long position { get; private set; }

        private string url => $"{PathUtility.ServerHotAssetBundlePath}/{name}";

        private string savePath => $"{PathUtility.HotAssetBundlePath}/{name}";
        
        private UnityWebRequest request;
        private FileStream stream;

        public Download(int id, string name, string md5, int size) {
            this.id = id;
            this.name = name;
            this.md5 = md5;
            this.size = size;
        }

        protected override bool ReceiveData(byte[] buffer, int length) {
            stream.Write(buffer, 0, length);
            position += length;
            return !finished;
        }

        protected override void CompleteContent() {
            Log.Error($"[Downloader] download file: {name}");

            stream.Seek(0, SeekOrigin.Begin);
            isError = request.result > UnityWebRequest.Result.Success || MD5.Value(stream) != md5;
            
            Clear();
        }
        
        public void Start() {
            stream = IOUtility.FileStream(savePath, FileMode.Create, FileAccess.ReadWrite);
            request = UnityWebRequest.Get(url);
            request.downloadHandler = this;
            request.SendWebRequest();
        }

        public void Clear() {
            finished = true;
            stream.Dispose();
            request.Dispose();
            stream = null;
            request = null;
            Dispose();
        }
    }
}