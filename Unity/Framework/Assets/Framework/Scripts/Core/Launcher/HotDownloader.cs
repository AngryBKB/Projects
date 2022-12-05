// using System;
// using System.Collections;
// using UnityEngine;
// using System.Linq;
// using UnityEngine.UI;
// using UnityEngine.Networking;
// //using Cysharp.Threading.Tasks;
// using System.Collections.Generic;
//
// namespace Framework.Core
// {
//     public class HotDownloader : MonoBehaviour
//     {
//         private Text speed;
//         private Text percent;
//         private Text progress;
//         private Slider slider;
//         private GameObject go;
//
//         public int maxDownloads = 3;
//         public float sampleTime = 1;
//
//         public Action<bool> onFinished;
//         public Action<string, Callback, bool, object[]> showTip;
//         //public Func<string, bool, object[], UniTask<bool>> showTipAsync;
//
//         private readonly List<DownloadAgent> downloading = new List<DownloadAgent>();
//         private readonly List<DownloadAgent> allDownloads = new List<DownloadAgent>();
//
//         private int index;
//         private long remoteSize;
//         private bool started;
//         private long lastSize;
//         private float lastTime;
//         private NetworkReachability reachability;
//
//         private int downloadSize
//         {
//             get
//             {
//                 var result = 0;
//                 for (var i = 0; i < index; i++)
//                 {
//                     result += (int) allDownloads[i].downloadSize;
//                 }
//
//                 return result;
//             }
//         }
//
//         private void Awake()
//         {
//             go = transform.Find("Download").gameObject;
//             speed = transform.Find("Download/speed").GetComponent<Text>();
//             progress = transform.Find("Download/desc").GetComponent<Text>();
//             percent = transform.Find("Download/percent").GetComponent<Text>();
//             slider = transform.Find("Download/slider").GetComponent<Slider>();
//             slider.onValueChanged.AddListener(value => percent.text = $"{value:p0}");
//             go.SetActive(false);
//         }
//
//         private int checkState;
//         public IEnumerator Run()
//         {
//             yield return CheckHotAssets();
//             if (checkState >= 0)
//             {
//                 OnFinish(checkState == 0);
//                 yield break;
//             }
//
//             if (Application.internetReachability == NetworkReachability.ReachableViaCarrierDataNetwork)
//             {
//                 showTip("Tip_NotWiFi", StartDownload, true, new object[] { $"{remoteSize / 1048576f:f1}" });
//             }
//             else
//             {
//                 StartDownload();
//             }
//         }
//
//         private IEnumerator CheckHotAssets()
//         {
// #if UNITY_EDITOR
//             if (!GameEntry.assets.checkUpdateAssets)
//             {
//                 yield break;
//             }
// #endif
//
//             using (var webRequest = UnityWebRequest.Get(GameEntry.assets.GetAssetDownloadUrl(AssetsCatalog.AssetsCatalogName)))
//             {
//                 webRequest.timeout = 5;
//                 yield return webRequest.SendWebRequest();
//                 if (webRequest.responseCode == 404)
//                 {
//                     Log.Error(webRequest.error);
//                     yield break;
//                 }
//
//                 if (webRequest.IsError())
//                 {
//                     Log.Error(webRequest.error);
//                     checkState = 1;
//                     yield break;
//                 }
//
//                 checkState = CompareFiles(webRequest.downloadHandler.data) ? -1 : 0;
//             }
//         }
//
//         private bool CompareFiles(byte[] bytes)
//         {
//             if (bytes.Length == 0)
//             {
//                 return false;
//             }
//
//             var localPath = GameEntry.assets.GetAssetDownloadPath();
//             var localFiles = IOUtility.GetFiles(localPath, selector: file => file.AltDirStyle());
//
//             var serverBin = new BinaryBuffer(bytes);
//             while (serverBin.CanRead())
//             {
//                 var fileName = serverBin.ReadString();
//                 var fileMd5 = serverBin.ReadString();
//                 var fileSize = serverBin.ReadInt();
//
//                 var path = $"{localPath}/{fileName}";
//                 if (localFiles.Contains(path) && MD5.ValueFromFile(path) == fileMd5)
//                 {
//                     continue;
//                 }
//
//                 var download = new DownloadAgent($"{GameEntry.assets.GetAssetDownloadUrl()}/{fileName}", path, fileMd5, fileSize);
//                 allDownloads.Add(download);
//                 remoteSize += fileSize;
//             }
//
//             return allDownloads.Count > 0;
//         }
//
//         private void StartDownload()
//         {
//             started = true;
//             go.SetActive(true);
//             reachability = Application.internetReachability;
//         }
//
//         private static string GetDisplaySize(float value)
//         {
//             return value >= 1024 ? $"{value / 1024:f1}KB" : $"{value:f1}B";
//         }
//
//         private static string GetDisplaySize2(float value)
//         {
//             return value >= 1048576 ? $"{value / 1048576:f1}MB" : GetDisplaySize(value);
//         }
//
//         private void Update()
//         {
//             if (!started)
//             {
//                 return;
//             }
//
//             if (Application.internetReachability != reachability)
//             {
//                 OnNetworkReachabilityChanged();
//                 return;
//             }
//
//             if (downloading.Count < maxDownloads && index < allDownloads.Count)
//             {
//                 var download = allDownloads[index++];
//                 downloading.Add(download);
//                 download.Download();
//             }
//
//             for (var i = 0; i < downloading.Count; i++)
//             {
//                 var download = downloading[i];
//                 if (download.Update())
//                 {
//                     continue;
//                 }
//
//                 downloading.RemoveAt(i--);
//                 lastTime = 0;
//                 if (!download.isError)
//                 {
//                     continue;
//                 }
//
//                 OnFinish(false);
//                 return;
//             }
//
//             var currTime = Time.realtimeSinceStartup;
//             var deltaTime = currTime - lastTime;
//             if (deltaTime < sampleTime)
//             {
//                 return;
//             }
//
//             var position = downloadSize;
//             slider.value = (float) position / remoteSize;
//             speed.text = $"{GetDisplaySize(Mathf.Max(position - lastSize, 0) / deltaTime)}/s";
//             progress.text = $"({GetDisplaySize2(position)}/{GetDisplaySize2(remoteSize)})";
//
//             lastTime = currTime;
//             lastSize = position;
//
//             if (downloading.Count == 0 && index == allDownloads.Count)
//             {
//                 OnFinish(true);
//             }
//         }
//
//         private void OnNetworkReachabilityChanged()
//         {
//             var curReachability = Application.internetReachability;
//             switch (curReachability)
//             {
//                 case NetworkReachability.NotReachable:
//                 {
//                     OnFinish(false, false);
//                     showTip("Tip_InternetDisconnect", null, false, null);
//                 }
//                     break;
//                 case NetworkReachability.ReachableViaCarrierDataNetwork:
//                 {
//                     started = false;
//                     foreach (var download in downloading)
//                     {
//                         download.Restart();
//                     }
//
//                     showTip("Tip_InternetChanged", () =>
//                     {
//                         for (var i = 0; i < downloading.Count; i++)
//                         {
//                             downloading[i].Download();
//                         }
//
//                         StartDownload();
//                     }, true, new object[] { $"{(remoteSize - downloadSize) / 1048576f:f1}" });
//                 }
//                     break;
//                 case NetworkReachability.ReachableViaLocalAreaNetwork:
//                     reachability = curReachability;
//                     break;
//                 default:
//                     throw new ArgumentOutOfRangeException();
//             }
//         }
//
//         private void OnFinish(bool success, bool invokeFinished = true)
//         {
//             started = false;
//             ClearDownloading();
//             go.SetActive(false);
//
//             if (invokeFinished)
//             {
//                 onFinished(success);
//             }
//         }
//
//         private void ClearDownloading()
//         {
//             foreach (var download in downloading)
//             {
//                 download.Dispose();
//             }
//
//             downloading.Clear();
//         }
//
//         private void OnDestroy()
//         {
//             ClearDownloading();
//         }
//     }
// }