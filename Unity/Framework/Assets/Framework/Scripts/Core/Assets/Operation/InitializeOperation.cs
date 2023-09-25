using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.Networking;

namespace Framework.Core
{
    public partial class AssetLoader
    {
        public class InitializeOperation : AssetOperation
        {
            private UnityWebRequest webRequest;

            internal InitializeOperation(AssetLoader assetLoader, Context context) : base(assetLoader, context)
            {
            }

            public override IEnumerator Run()
            {
#if UNITY_EDITOR
                var assembly = System.Reflection.Assembly.Load("Framework.Editor");
                var type = assembly.GetType("Framework.Editor.AssetSettings", false, false);
                var settings = type.InvokeMember("GetDefault", System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.InvokeMethod, null, null, null);
                if (settings != null)
                {
                    const System.Reflection.BindingFlags invokeAttr = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.GetField | System.Reflection.BindingFlags.GetProperty;
                    var value = type.InvokeMember("rootEntryPath", invokeAttr, null, settings, null);
                    assetLoader.rootPath = value.ToString();

                    if (assetLoader.loaderType == AssetLoaderType.AssetDatabase)
                    {
                        value = type.InvokeMember("version", invokeAttr, null, settings, null);
                        assetLoader.assetsManifest.SetVersion(value.ToString());

                        value = type.InvokeMember("evaluatedDownloadUrl", invokeAttr, null, settings, null);
                        var downloadUrl = StringEvaluator.Evaluate(value.ToString());
                        assetLoader.assetsManifest.SetDownloadUrl(downloadUrl);

                        value = type.InvokeMember("evaluatedLoadPath", invokeAttr, null, settings, null);
                        var loadPath = StringEvaluator.Evaluate(value.ToString());
                        assetLoader.assetsManifest.SetLoadPath(loadPath);

                        value = type.InvokeMember("evaluatedDownloadPath", invokeAttr, null, settings, null);
                        var downloadPath = StringEvaluator.Evaluate(value.ToString());
                        assetLoader.assetsManifest.SetDownloadPath(downloadPath);

                        OperationDone();
                        yield break;
                    }
                }
#endif

                if (assetLoader.GetMode() == AssetsMode.Updatable)
                {
                    const string key = "app_save_build_guid";
                    var buildGuid = Application.buildGUID;
                    var savedBuildGuid = PlayerPrefs.GetString(key, key);
                    if (savedBuildGuid != key && savedBuildGuid == buildGuid)
                    {
                        var assetsManifestPath = AssetsManifest.runtimeDownloadFile;
                        if (File.Exists(assetsManifestPath))
                        {
                            yield return InitAssetsManifest($"file://{assetsManifestPath}");
                            
                            var assetsCatalogPath = assetLoader.GetAssetDownloadPath(AssetsCatalog.AssetsCatalogName);
                            webRequest = UnityWebRequest.Get($"file://{assetsCatalogPath}");
                            yield return webRequest.SendWebRequest();
                            if (webRequest.IsError())
                            {
                                Debug.LogError(webRequest.error);
                            }
                            else
                            {
                                var data = webRequest.downloadHandler.data;
                                if (data != null)
                                {
                                    var buffer = new BinaryBuffer(data);
                                    assetLoader.assetsManifest.UpdateAssetsCatalog(buffer);
                                }
                            }
                        }
                        else
                        {
                            yield return InitAssetsManifest(AssetsManifest.runtimeLoadFile);
                        }
                    }
                    else
                    {
                        var loadPath = assetLoader.GetAssetDownloadPath();
                        IOUtility.DeleteFile(IOUtility.Combine(loadPath, AssetsManifest.AssetsManifestName));
                        IOUtility.DeleteFile(IOUtility.Combine(loadPath, AssetsCatalog.AssetsCatalogName));
                
                        PlayerPrefs.SetString(key, buildGuid);
                        PlayerPrefs.Save();
                        
                        yield return InitAssetsManifest(AssetsManifest.runtimeLoadFile);
                    }
                }
                else
                {
                    yield return InitAssetsManifest(AssetsManifest.runtimeLoadFile);
                }

                OperationDone();
            }

            private IEnumerator InitAssetsManifest(string path)
            {
                webRequest = UnityWebRequest.Get(path);
                yield return webRequest.SendWebRequest();

                var buffer = new BinaryBuffer(webRequest.downloadHandler.data);
                webRequest.Dispose();

                assetLoader.assetsManifest.OnDeserialize(buffer);
            }
            
            public override void Dispose()
            {
                if (webRequest != null)
                {
                    webRequest.Dispose();
                    webRequest = null;
                }
                
                base.Dispose();
            }
        }
    }
}