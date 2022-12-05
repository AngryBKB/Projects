// using System.IO;
// using UnityEngine.Networking;
//
// namespace Framework.Core
// {
//     public class DownloadAgent : Operation
//     {
//         public string md5 { get; }
//         public int remoteSize { get; }
//
//         public ulong downloadSize { get; private set; }
//
//         public float downloadProgress { get { return (float)downloadSize / remoteSize; } }
//
//         private string remotePath { get; }
//         private string localPath { get; }
//         
//         private UnityWebRequest request;
//         private FileStream stream;
//
//         public DownloadAgent(string remotePath, string localPath, string md5, int remoteSize)
//         {
//             this.remotePath = remotePath;
//             this.localPath = localPath;
//             this.md5 = md5;
//             this.remoteSize = remoteSize;
//         }
//
//         public void Download()
//         {
//             stream = IOUtility.FileStream(localPath, FileMode.Create, FileAccess.ReadWrite);
//             request = UnityWebRequest.Get(remotePath);
//             request.downloadHandler = new DownloadHandlerAgent(stream);
//             request.SendWebRequest();
//         }
//
//         public bool Update()
//         {
//             if (isDone)
//             {
//                 return false;
//             }
//             
//             if (request == null)
//             {
//                 return true;
//             }
//
//             downloadSize = request.downloadedBytes;
//             if (!request.isDone)
//             {
//                 return true;
//             }
//
//             if (request.IsError())
//             {
//                 Log.Error(request.error);
//                 isError = true;
//             }
//             else if (!string.IsNullOrEmpty(md5))
//             {
//                 stream.Seek(0, SeekOrigin.Begin);
//                 isError = MD5.Value(stream) != md5;
//             }
//
//             Log.Error($"download \"{remotePath}\" complete (isError:{isError})");
//
//             stream.Close();
//             request.Dispose();
//             request = null;
//             stream = null;
//             isDone = true;
//             InvokeComplete();
//             return false;
//         }
//
//         public void Restart()
//         {
//             Dispose();
//             Download();
//         }
//
//         public void Dispose()
//         {
//             if (stream != null)
//             {
//                 stream.Close();
//                 stream = null;
//             }
//             
//             if (request != null)
//             { 
//                 request.Abort();
//                 request.Dispose();
//                 request = null;
//             }
//
//             downloadSize = 0;
//             isError = false;
//             isDone = false;
//         }
//     }
// }