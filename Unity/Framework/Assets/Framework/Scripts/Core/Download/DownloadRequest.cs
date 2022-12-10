using System.IO;
using UnityEngine;
using UnityEngine.Networking;

namespace Framework.Core
{
    public enum DownloadState
    {
        Waitting,
        Paused,
        Downloading,
        Completed,
        Disposed,
    }

    public enum DownloadStep
    {
        None,
        Header,
        Content,
    }
    
    public class DownloadRequest : Operation
    {
        private string url;
        private string savePath;
        private ulong downloadSize;
        private string crc;
        private float timeout;
        
        private UnityWebRequest request;
        private DownloadState state;
        private DownloadStep step;
        private string tempPath;
        private ulong downloadedBytes;
        private ulong downloadedTempBytes;
        private ulong lastDownloadedBytes;
        private float timeoutTimer;

        private const string Temp = ".tmp";
        private static readonly DownloadCertificateHandler defaultDownloadCertificateHandler = new DownloadCertificateHandler();

        public override bool isDone
        {
            get { return state >= DownloadState.Completed; }
        }
        
        public float downloadProgress
        {
            get
            {
                if (downloadSize == 0)
                {
                    if (isDone && !isError)
                    {
                        return 1;
                    }
                    
                    return 0;
                }

                return (float)downloadedBytes / downloadSize;
            }
        }
        
        public DownloadRequest(string url, string savePath, ulong size = 0, string crc = null)
        {
            this.url = url;
            this.savePath = savePath;
            downloadSize = size;
            this.crc = crc;
            tempPath = savePath + Temp;
            
            var info = new FileInfo(savePath);
            if (info.Exists && (string.IsNullOrEmpty(crc) || HashUtility.CRC32Value(info) == crc))
            {
                downloadedTempBytes = (ulong)info.Length;
                downloadedBytes = downloadedTempBytes;
                downloadSize = downloadedTempBytes;
                state = DownloadState.Completed;

                if (File.Exists(tempPath))
                {
                    File.Delete(tempPath);
                }

                return;
            }
    
            state = DownloadState.Waitting;
            HandleDownloadedTempBytes();
        }

        public void Start()
        {
            if (state >= DownloadState.Downloading)
            {
                return;
            }

            state = DownloadState.Downloading;
            if (downloadSize == 0)
            {
                CreateDownloadHeaderRequest();
            }
            else
            {
                CreateDownloadContentRequest();
            }
        }

        public void Update()
        {
            if (state != DownloadState.Downloading)
            {
                return;
            }

            if (step == DownloadStep.Header)
            {
                if (!request.isDone)
                {
                    CheckTimeout();
                    return;
                }
                
                if (request.IsError())
                {
                    Log.Error(request.error);
                    isError = true;
                    DisposeRequest();
                    DownloadComplete();
                }
                else
                {
                    var value = request.GetResponseHeader("Content-Length");
                    var success = ulong.TryParse(value, out var size);
                    downloadSize = size;
                    DisposeRequest();

                    if (success)
                    {
                        CreateDownloadContentRequest();
                    }
                    else
                    {
                        isError = true;
                        DownloadComplete();
                    }
                }
            }
            else if (step == DownloadStep.Content)
            {
                downloadedBytes = downloadedTempBytes + request.downloadedBytes;
                if (!request.isDone)
                {
                    CheckTimeout();
                    return;
                }

                if (request.IsError())
                {
                    Log.Error(request.error);
                    isError = true;
                }
                
                DisposeRequest();
                
                isError |= !string.IsNullOrEmpty(crc) && HashUtility.CRC32Value(new FileInfo(tempPath)) != crc;
                if (!isError)
                {
                    if (File.Exists(savePath))
                    {
                        File.Delete(savePath);
                    }
                    
                    File.Move(tempPath, savePath);
                }
                
                DownloadComplete();
            }
        }

        public void Pause()
        {
            if (state == DownloadState.Downloading)
            {
                if (request != null)
                {
                    request.Abort();
                    request.Dispose();
                    request = null;
                }
            
                state = DownloadState.Paused;
                step = DownloadStep.None;
                HandleDownloadedTempBytes();
            }
        }

        public void UnPause()
        {
            if (state == DownloadState.Paused)
            {
                Start();
            }
        }

        public void Restart()
        {
            if (state == DownloadState.Disposed)
            {
                return;
            }
            
            if (request != null)
            {
                request.Abort();
                request.Dispose();
                request = null;
            }

            if (File.Exists(tempPath))
            {
                File.Delete(tempPath);
            }

            state = DownloadState.Waitting;
            Start();
        }

        private void HandleDownloadedTempBytes()
        {
            var info = new FileInfo(tempPath);
            if (info.Exists)
            {
                downloadedTempBytes = (ulong)info.Length;
                downloadedBytes = downloadedTempBytes;
            }
            else
            {
                downloadedTempBytes = 0;
                downloadedBytes = 0;
            }
        }

        private void CreateDownloadHeaderRequest()
        {
            step = DownloadStep.Header;
            request = UnityWebRequest.Head(url);
            request.certificateHandler = defaultDownloadCertificateHandler;
            request.SendWebRequest();
        }

        private void CreateDownloadContentRequest()
        {
            step = DownloadStep.Content;
            request = UnityWebRequest.Get(url);
            request.downloadHandler = new DownloadHandlerFile(tempPath, true);
            request.certificateHandler = defaultDownloadCertificateHandler;
            if (downloadedTempBytes > 0)
            {
                request.SetRequestHeader("Range", $"bytes={downloadedTempBytes}-");
            }
            
            request.SendWebRequest();
        }

        private void DownloadComplete()
        {
            var str = isError ? "failed" : "success";
            Log.Error($"download \"{url}\" {str}");
            state = DownloadState.Completed;
            InvokeComplete();
        }

        private void DisposeRequest()
        {
            if (request != null)
            {
                request.Dispose();
                request = null;
            } 
        }

        private void CheckTimeout()
        {
            if (timeout <= 0)
            {
                return;
            }

            var nowTime = Time.realtimeSinceStartup;
            if (downloadedBytes != lastDownloadedBytes)
            {
                timeoutTimer = nowTime;
                lastDownloadedBytes = downloadedBytes;
            }
            else if (nowTime - timeoutTimer >= timeout)
            {
                isError = true;
                DownloadComplete();
            }
        }

        public string GetUrl()
        {
            return url;
        }

        public DownloadState GetState()
        {
            return state;
        }

        public void SetTimeout(float newTimeout)
        {
            timeout = newTimeout;
        }

        public float GetTimeout()
        {
            return timeout;
        }

        public ulong GetDownloadedBytes()
        {
            return downloadedBytes;
        }

        public ulong GetDownloadSize()
        {
            return downloadSize;
        }

        public void Dispose()
        {
            DisposeRequest();
            isError = false;
            url = null;
            savePath = null;
            tempPath = null;
            crc = null;
            timeout = 0;
            timeoutTimer = 0;
            downloadSize = 0;
            downloadedBytes = 0;
            downloadedTempBytes = 0;
            lastDownloadedBytes = 0;
            state = DownloadState.Disposed;
            step = DownloadStep.None;
        }
    }
}