using System.IO;
using UnityEngine;
using UnityEngine.Networking;

namespace Framework.Core
{
    public enum DownloadState
    {
        Waiting,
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
        private ulong size;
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
                if (size == 0)
                {
                    if (isDone && !isError)
                    {
                        return 1;
                    }
                    
                    return 0;
                }

                return (float)downloadedBytes / size;
            }
        }
        
        public DownloadRequest(string url, string savePath, ulong size = 0, string crc = null)
        {
            this.url = url;
            this.savePath = savePath;
            this.size = size;
            this.crc = crc;
            tempPath = savePath + Temp;
            
            var info = new FileInfo(savePath);
            if (info.Exists && (string.IsNullOrEmpty(crc) || HashUtility.CRC32Value(info) == crc) && size != 0 && size == (ulong)info.Length)
            {
                downloadedBytes = size;
                state = DownloadState.Completed;

                if (File.Exists(tempPath))
                {
                    File.Delete(tempPath);
                }
            }
            else
            {
                state = DownloadState.Waiting;
                HandleDownloadedTempBytes();
            }
        }

        public void Start()
        {
            if (state >= DownloadState.Downloading)
            {
                return;
            }

            state = DownloadState.Downloading;
            if (size == 0)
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
                    var success = ulong.TryParse(value, out size);
                    DisposeRequest();

                    if (success)
                    {
                        HandleDownloadedTempBytes();
                        if (state == DownloadState.Downloading)
                        {
                            CreateDownloadContentRequest();
                        }
                        else
                        {
                            DownloadComplete();
                        }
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
                DisposeRequest();
                state = DownloadState.Paused;
                step = DownloadStep.None;
                HandleDownloadedTempBytes();
            }
        }

        public void UnPause()
        {
            if (state == DownloadState.Paused)
            {
                HandleDownloadedTempBytes();
                Start();
            }
        }

        public void Restart()
        {
            if (state == DownloadState.Disposed)
            {
                return;
            }
            
            DisposeRequest();
            
            isError = false;
            timeoutTimer = 0;
            size = 0;
            downloadedBytes = 0;
            downloadedTempBytes = 0;
            lastDownloadedBytes = 0;
            state = DownloadState.Waiting;
            step = DownloadStep.None;

            if (File.Exists(tempPath))
            {
                File.Delete(tempPath);
            }

            Start();
        }

        private void HandleDownloadedTempBytes()
        {
            var info = new FileInfo(tempPath);
            if (info.Exists)
            {
                var length = (ulong)info.Length;
                if (size > 0)
                {
                    if (length < size)
                    {
                        downloadedTempBytes = length;
                        downloadedBytes = length;
                    }
                    else if (length == size)
                    {
                        if (string.IsNullOrEmpty(crc) || HashUtility.CRC32Value(info) == crc)
                        {
                            state = DownloadState.Completed;
                            File.Move(tempPath, savePath);
                            state = DownloadState.Completed;
                        }
                        else
                        {
                            downloadedTempBytes = 0;
                            downloadedBytes = 0;
                        }
                    }
                    else
                    {
                        downloadedTempBytes = 0;
                        downloadedBytes = 0;
                    }    
                }
                else
                {
                    downloadedTempBytes = length;
                    downloadedBytes = length;
                }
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
                request.Abort();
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
            else if (timeoutTimer > 0 && nowTime - timeoutTimer >= timeout)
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
            return size;
        }

        public override void Dispose()
        {
            DisposeRequest();
            isError = false;
            url = null;
            savePath = null;
            tempPath = null;
            crc = null;
            timeout = 0;
            timeoutTimer = 0;
            size = 0;
            downloadedBytes = 0;
            downloadedTempBytes = 0;
            lastDownloadedBytes = 0;
            state = DownloadState.Disposed;
            step = DownloadStep.None;
            
            base.Dispose();
        }
    }
}