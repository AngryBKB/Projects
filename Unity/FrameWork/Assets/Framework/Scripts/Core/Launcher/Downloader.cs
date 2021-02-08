using System;
using System.IO;
using UnityEngine;
using System.Linq;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine.Networking;

namespace Framework.Core {
    public class Downloader : MonoBehaviour {
        private const float BYTES_2_MB = 1f / (1024 * 1024);
        
        public int maxDownloads = 3;

        private readonly List<Download> _tostart = new List<Download>();
        private readonly List<Download> _progressing = new List<Download>();
        public Action<long, long, float> onUpdate;
        public Action onFinished;

        public Func<string, bool, object[], UniTask<bool>> showTipAsync;

        private int downSize;
        private int _finishedIndex;
        private int _downloadIndex;
        private float _startTime;
        private float _lastTime;
        private long _lastSize;

        public long size { get; private set; }

        public long position { get; private set; }

        public float speed { get; private set; }

        public List<Download> downloads { get; } = new List<Download>();

        private long GetDownloadSize() {
            var len = 0L;
            var downloadSize = 0L;
            foreach (var download in downloads) {
                downloadSize += download.position;
                len += download.size;
            } 
            
            return downloadSize - (len - size);
        }

        private bool _started;
        public float sampleTime = 1f;

        public async UniTask<bool> Run() {
            var state = await CheckHotAssets();
            if (state >= 0) {
                return state == 0;
            }

            if (Application.internetReachability == NetworkReachability.ReachableViaCarrierDataNetwork &&
            !await showTipAsync("Tip_NotWiFi", false, new object[]{ $"{size / 1048576f:f1}"})) {
                return false;
            }

            StartDownload();
            await UniTask.WaitUntil(() => downloads.Count == 0);
            return true;
        }
        
        private async UniTask<int> CheckHotAssets() {
#if UNITY_EDITOR
            if (!Game.Instance.checkHotUpdate) {
                return 0;
            }
#endif
            var (data, error, code) = await SendWebRequest($"{PathUtility.ServerHotAssetBundlePath}/{PathUtility.AssetBundleMD5File}");
            if (code == 404) {
                return 0;
            }
            
            if (error) {
                return 1;
            }

            return CompareFiles(data) ? -1 : 0;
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
                var fileMD5 = serverBin.ReadString();
                var fileSize = serverBin.ReadInt();

                var path = $"{localPath}/{name}";
                if (!localFiles.Contains(path) || MD5.ValueFromFile(path) != fileMD5) {
                    var download = new Download {
                        id = downloads.Count,
                        name = fileName,
                        hash = fileMD5,
                        size = fileSize,
                        completed = OnFinished
                    };
            
                    downloads.Add(download);
                    size += fileSize;
                }
            }

            return downloads.Count > 0;
        }
        
        private static async UniTask<(byte[], bool, long)> SendWebRequest(string url) {
            var webRequest = UnityWebRequest.Get(url);
            
            try {
                await webRequest.SendWebRequest();
            }
            catch (Exception e) {
                Log.Error(e);
            }

            var data = webRequest.downloadHandler.data;
            var responseCode = webRequest.responseCode;
            var error = webRequest.isHttpError || webRequest.isNetworkError;

            webRequest.Dispose();
            return (data, error, responseCode);
        }

        public void StartDownload() {
            _lastTime = 0;
            _started = true;
            _downloadIndex = _finishedIndex;
            _startTime = Time.realtimeSinceStartup;

            var max = Math.Min(downloads.Count, maxDownloads);
            for (var i = _finishedIndex; i < max; i++) {
                _tostart.Add(downloads[i]);
                _downloadIndex++;
            }
        }
        
        public void Stop() {
            _tostart.Clear();
            foreach (var download in _progressing) {
                download.Complete(true); 
                downloads[download.id] = download.Clone() as Download;
            } 
            
            _progressing.Clear();
            _started = false;
        }

        private void OnFinished(Download download) {
            if (_downloadIndex < downloads.Count) {
                _tostart.Add(downloads[_downloadIndex]);
                _downloadIndex++;    
            }
            
            _finishedIndex++;
            Debug.Log($"OnFinished:{_finishedIndex}, {downloads.Count}");
            if (_finishedIndex != downloads.Count) {
                return;
            }

            onFinished?.Invoke();
            _started = false;
        }

        public static string GetDisplaySpeed(float downloadSpeed)
        {
            if (downloadSpeed >= 1024 * 1024)
            {
                return string.Format("{0:f2}MB/s", downloadSpeed * BYTES_2_MB);
            }
            if (downloadSpeed >= 1024)
            {
                return string.Format("{0:f2}KB/s", downloadSpeed / 1024);
            }
            return string.Format("{0:f2}B/s", downloadSpeed);
        }

        public static string GetDisplaySize(long downloadSize)
        {
            if (downloadSize >= 1024 * 1024)
            {
                return string.Format("{0:f2}MB", downloadSize * BYTES_2_MB);
            }
            if (downloadSize >= 1024)
            {
                return string.Format("{0:f2}KB", downloadSize / 1024);
            }
            return string.Format("{0:f2}B", downloadSize);
        }


        private void Update()
        {
            if (!_started) {
                return;
            }
            
            for (var i = 0; i < Math.Min(maxDownloads, _tostart.Count); i++) {
                var item = _tostart[i];
                item.Start();
                _tostart.RemoveAt(i);
                _progressing.Add(item);
                i--;
            }

            for (var index = 0; index < _progressing.Count; index++) {
                var download = _progressing[index];
                if (!download.finished) {
                    continue;
                }
                
                _progressing.RemoveAt(index);
                index--;
            }

            position = GetDownloadSize(); 
            
            var elapsed = Time.realtimeSinceStartup - _startTime;
            if (elapsed - _lastTime < sampleTime) {
                return;
            }
            
            var deltaTime = elapsed - _lastTime; 
            speed = (position - _lastSize) / deltaTime;
            onUpdate?.Invoke(position, size, speed);

            _lastTime = elapsed;  
            _lastSize = position;
        }
    }
    
    public class Download : DownloadHandlerScript, ICloneable
    {
        #region ICloneable implementation

        public object Clone() {
            return new Download() {
                id = id,
                hash = hash,
                size = size,
                completed = completed,
                name = name
            };
        }

        #endregion

        public int id { get; set; }

        public string error { get; private set; }

        public long size { get; set; }

        public string hash { get; set; }

        public string url {
            get { return $"{PathUtility.ServerHotAssetBundlePath}/{name}"; }
        }

        public long position { get; private set; }

        public string name { get; set; }

        public string savePath {
            get { return $"{PathUtility.HotAssetBundlePath}/{name}"; }
        }

        public Action<Download> completed { get; set; }
        private UnityWebRequest _request;
        private FileStream _stream;
        public bool finished { get; private set; }

        protected override float GetProgress() {
            return position * 1f / size;
        }

        protected override byte[] GetData() {
            return null;
        }

        protected override void ReceiveContentLength(int contentLength) {
            
        }

        protected override bool ReceiveData(byte[] buffer, int dataLength) {
            if (!string.IsNullOrEmpty(_request.error)) {
                error = _request.error;
                Complete();
                return false;
            }

            _stream.Write(buffer, 0, dataLength);
            position += dataLength;
            return !finished;
        }

        protected override void CompleteContent() {
            Complete();
        }

        public override string ToString() {
            return $"{url}, size:{size}, md5:{hash}";
        }

        public void Start()
        {
            error = null;
            finished = false;

            _stream = new FileStream(savePath, FileMode.Create, FileAccess.ReadWrite);
            _request = UnityWebRequest.Get(url);
            _request.SetRequestHeader("Range", "bytes=" + position + "-");
            _request.downloadHandler = this;
            _request.SendWebRequest();
        }

        public new void Dispose() {
            if (_stream != null) {
                _stream.Dispose();
                _stream = null;
            } 
            
            if (_request != null) {
                _request.Dispose();
                _request = null;
            }
            
            finished = true;
            base.Dispose();
        }

        public void Complete(bool stop = false) {
            Dispose(); 
            if (stop) {
                return;   
            } 
            
            CheckError();
        }

        private void CheckError() {
            if (!string.IsNullOrEmpty(error)) {
                return;
            }

            if (MD5.ValueFromFile(savePath) != hash) {
                error = "下载文件哈希异常:" + hash;
            }

            Log.Error($"[Launcher] download file success: {name}");

            if (completed != null) {
                completed(this);
                completed = null;
            }
        }
    }
}