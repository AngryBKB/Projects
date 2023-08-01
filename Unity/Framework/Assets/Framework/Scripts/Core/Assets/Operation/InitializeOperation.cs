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

                var path = AssetsManifest.runtimeDownloadFile;
                if (File.Exists(path))
                {
                    path = $"file://{path}";
                }
                else
                {
                    path = AssetsManifest.runtimeLoadFile;
                }

                webRequest = UnityWebRequest.Get(path);
                yield return webRequest.SendWebRequest();

                var buffer = new BinaryBuffer(webRequest.downloadHandler.data);
                webRequest.Dispose();

                assetLoader.assetsManifest.OnDeserialize(buffer);

                //clear download assets
                const string key = "app_save_build_guid";
                var buildGuid = Application.buildGUID;
                var savedBuildGuid = PlayerPrefs.GetString(key, key);
                if (savedBuildGuid != key)
                {
                    if (savedBuildGuid != buildGuid)
                    {
                        assetLoader.DeleteDownloadAssets();
                        PlayerPrefs.SetString(key, buildGuid);
                        PlayerPrefs.Save();
                    }
                }
                else
                {
                    PlayerPrefs.SetString(key, buildGuid);
                    PlayerPrefs.Save();
                }
                
                OperationDone();
            }
        }
    }
}