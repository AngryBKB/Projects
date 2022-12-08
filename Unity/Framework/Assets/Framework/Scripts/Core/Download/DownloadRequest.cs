using System.IO;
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
        public string crc { get; }

        public DownloadState state { get; private set; }
        
        public ulong downloadSize { get; private set; }

        public ulong downloadedBytes { get; private set; }
        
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

        public string url { get; }

        public string savePath { get; }

        public string tempPath { get; }

        private UnityWebRequest request;
        private ulong downloadedTempBytes;
        private DownloadStep step;

        private const string Temp = ".tmp";
        private static readonly DownloadCertificateHandler DefaultDownloadCertificateHandler = new DownloadCertificateHandler();

        public override bool isDone
        {
            get { return state >= DownloadState.Completed; }
        }

        public DownloadRequest(string url, string savePath, ulong size = 0, string crc = "")
        {
            this.url = url;
            this.savePath = savePath;
            downloadSize = size;
            this.crc = crc;
            tempPath = savePath + Temp;
            
            var info = new FileInfo(savePath);
            if (info.Exists)
            {
                if (string.IsNullOrEmpty(crc) || CRC32.Value(info) == crc)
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
                
                info.Delete();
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
                    return;
                }

                if (request.IsError())
                {
                    Log.Error(request.error);
                    isError = true;
                }
                else if (!string.IsNullOrEmpty(crc))
                {
                    var info = new FileInfo(tempPath);
                    isError = (ulong)info.Length == downloadSize && CRC32.Value(info) != crc;
                }

                if (!isError)
                {
                    File.Move(tempPath, savePath);
                }

                DisposeRequest();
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

        public void Restart(bool deleteDownloadedFile = true)
        {
            if (request != null)
            {
                request.Abort();
                request.Dispose();
                request = null;
            }

            if (deleteDownloadedFile)
            {
                if (File.Exists(tempPath))
                {
                    File.Delete(tempPath);
                }

                if (File.Exists(savePath))
                {
                    File.Delete(savePath);
                }
            }
            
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
            request.certificateHandler = DefaultDownloadCertificateHandler;
            request.SendWebRequest();
        }

        private void CreateDownloadContentRequest()
        {
            step = DownloadStep.Content;
            request = UnityWebRequest.Get(url);
            request.downloadHandler = new DownloadHandlerFile(tempPath, true);
            request.certificateHandler = DefaultDownloadCertificateHandler;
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

        public void Dispose()
        {
            DisposeRequest();
            isError = false;
            downloadSize = 0;
            downloadedBytes = 0;
            downloadedTempBytes = 0;
            state = DownloadState.Disposed;
            step = DownloadStep.None;
        }
    }
}