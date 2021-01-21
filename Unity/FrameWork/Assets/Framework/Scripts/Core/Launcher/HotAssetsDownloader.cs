// using System.Collections;
// using System.IO;
// using UnityEngine;
// using UnityEngine.Networking;
// using System.Collections.Generic;
//
// namespace Framework.Core {
//     public class HotAssetsDownloader : Singleton<HotAssetsDownloader> {
//         public Callback<float> onProgress;
//         
//         //private string localVersionData;
//         //private string serverVersionData;
//
//         //private byte[] localMD5FileData;
//         private bool success;
//
//         public bool Success {
//             get { return success; }
//         }
//         private int size;
//         private byte[] serverMD5FileData;
//         private readonly Queue<DownloadFileInfo> files = new Queue<DownloadFileInfo>();
//
//         private const int MaxTryCount = 3;
//         
//         private HotAssetsDownloader() {
//             
//         }
//
//         public IEnumerator Start() {
//             success = true;
//             yield return InitLocalAssets();
//             
// #if UNITY_EDITOR
//             if (!Game.Instance.checkHotUpdate) {
//                 yield break;
//             }
// #endif
//             
//             if (Application.internetReachability == NetworkReachability.NotReachable) {
//                 success = false;
//                 yield break;
//             }
//             
//             yield return DownloadMD5File();
//             if (files.Count == 0) {
//                 yield break;
//             }
//         }
//         
//         private IEnumerator InitLocalAssets() {
//             //StartCoroutine(CompressAssets(OnCompressEnd));
//
//             UnityWebRequest webRequest;
//             if (!File.Exists(PathUtility.AssetBundleRecorderFilePath)) {
//                 webRequest = UnityWebRequest.Get($"{PathUtility.LocalAssetBundlePath}/{PathUtility.AssetBundleRecorderFile}");
//                 yield return webRequest.SendWebRequest();
//                 IOUtility.WriteAllBytes(PathUtility.AssetBundleRecorderFilePath, webRequest.downloadHandler.data);
//                 webRequest.Dispose();
//             }
//             
//             if (!File.Exists(PathUtility.AssetBundleMD5FilePath)) {
//                 webRequest = UnityWebRequest.Get($"{PathUtility.LocalAssetBundlePath}/{PathUtility.AssetBundleMD5File}");
//                 yield return webRequest.SendWebRequest();
//                 IOUtility.WriteAllBytes(PathUtility.AssetBundleMD5FilePath, webRequest.downloadHandler.data);
//                 webRequest.Dispose();
//             }
//         }
//
//         private IEnumerator DownloadMD5File() {
//             var webRequest = UnityWebRequest.Get($"{PathUtility.ServerHotAssetBundlePath}/{PathUtility.AssetBundleMD5File}");
//             webRequest.timeout = 3;
//             yield return webRequest.SendWebRequest();
//             serverMD5FileData = webRequest.downloadHandler.data;
//             webRequest.Dispose();
//
//             var localData = IOUtility.ReadAllBytes(PathUtility.AssetBundleMD5FilePath);
//             CompareFiles(serverMD5FileData, localData);
//         }
//         
//         private void OnDownloadMD5FileEnd() {
//             if (Application.internetReachability == NetworkReachability.ReachableViaLocalAreaNetwork) {
//                 DownloadAssets();
//             }
//             else {
//                 float showSize = Mathf.Max(0.01f, size / 1048576f);
//                 string content = "发现需要更新的资源，大小" + showSize.ToString("F") + "M\n是否更新？（请确保Wifi环境下更新！）";
//                 //ShowTip(content, () => DownloadAssets(files, size));
//             }
//         }
//         
//         private void DownloadAssets() {
//
//         }
//         
//         private void CompareFiles(byte[] serverData, byte[] localData) {
//             var localFiles = new Dictionary<string, DownloadFileInfo>();
//             var buffer = new BinaryBuffer(localData);
//             while (buffer.CanRead()) {
//                 var info = new DownloadFileInfo {
//                     name = buffer.ReadString(), md5 = buffer.ReadString(), size = buffer.ReadInt()
//                 };
//             
//                 localFiles.Add(info.name, info);
//             }
//         
//             var serverFiles = new List<DownloadFileInfo>();
//             buffer = new BinaryBuffer(serverData);
//             while (buffer.CanRead()) {
//                 var info = new DownloadFileInfo {
//                     name = buffer.ReadString(), md5 = buffer.ReadString(), size = buffer.ReadInt()
//                 };
//             
//                 serverFiles.Add(info);
//             }
//         
//             size = 0;
//             files.Clear();
//             foreach (var serverFile in serverFiles) {
//                 if (!localFiles.ContainsKey(serverFile.name) || localFiles[serverFile.name].md5 != serverFile.md5) {
//                     files.Enqueue(serverFile);
//                     size += serverFile.size;
//                 }
//             }
//         }
//
//         // private IEnumerator FakeUpdateProgress() {
//         //     Log.Warning("Fake Update Progress");
//         //
//         //     int count = 0;
//         //     const float final = 20;
//         //     while (count <= final) {
//         //         var value = (count++ / final);
//         //         onProgress.Invoke(value);
//         //         yield return null;
//         //     }
//         // }
//     }
// }