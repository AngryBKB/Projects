using System.Collections;
using System.IO;
using UnityEngine;

namespace Framework.Core
{
    public partial class AssetLoader
    {
        public class InitializeOperation : AssetOperation
        {
            internal InitializeOperation(Context context) : base(context)
            {
            }

            public override IEnumerator Run()
            {
#if UNITY_EDITOR
                var assembly = System.Reflection.Assembly.Load("Framework.Editor");
                var type = assembly.GetType("Framework.Editor.BuildSettings", false, false);
                var buildSettings = type.InvokeMember("GetDefault", System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.InvokeMethod, null, null, null);
                if (buildSettings != null)
                {
                    const System.Reflection.BindingFlags invokeAttr = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.GetField | System.Reflection.BindingFlags.GetProperty | System.Reflection.BindingFlags.InvokeMethod;
                    var settings = type.InvokeMember("GetAssetSettings", invokeAttr, null, buildSettings, null);

                    type = settings.GetType();
                    var value = type.InvokeMember("rootEntryPath", invokeAttr, null, settings, null);
                    context.loader.rootPath = value.ToString();

                    if (context.loader.loaderType == AssetLoaderType.AssetDatabase)
                    {
                        value = type.InvokeMember("GetVersion", invokeAttr, null, settings, null);
                        context.loader.assetsManifest.SetVersion(value.ToString());

                        var buildTarget = UnityEditor.EditorUserBuildSettings.activeBuildTarget;
                        var args = new object[] { buildTarget };
                        value = type.InvokeMember("GetDownloadUrl", invokeAttr, null, settings, args);
                        var downloadUrl = StringEvaluator.Evaluate(value.ToString());
                        context.loader.assetsManifest.SetDownloadUrl(downloadUrl);

                        value = type.InvokeMember("GetLoadPath", invokeAttr, null, settings, args);
                        var loadPath = StringEvaluator.Evaluate(value.ToString());
                        context.loader.assetsManifest.SetLoadPath(loadPath);

                        value = type.InvokeMember("GetDownloadPath", invokeAttr, null, settings, args);
                        var downloadPath = StringEvaluator.Evaluate(value.ToString());
                        context.loader.assetsManifest.SetDownloadPath(downloadPath);
                        
                        value = type.InvokeMember("GetDownloadTempPath", invokeAttr, null, settings, args);
                        var downloadTempPath = StringEvaluator.Evaluate(value.ToString());
                        context.loader.assetsManifest.SetDownloadTempPath(downloadTempPath);

                        OperationDone();
                        yield break;
                    }
                }
#endif

                //if (context.loader.GetMode() == AssetsMode.Updatable)
                {
                    const string key = "app_save_build_guid";
                    var buildGuid = Application.buildGUID;
                    var savedBuildGuid = PlayerPrefs.GetString(key, key);
                    if (savedBuildGuid != key && savedBuildGuid == buildGuid)
                    {
                        var assetsManifestPath = AssetsManifest.runtimeDownloadFile;
                        if (File.Exists(assetsManifestPath))
                        {
                            yield return AssetsInitializeHelper.InitAssetsManifest(context.loader.assetsManifest, PathUtility.GetFileLoadPath(assetsManifestPath));
                        }
                        else
                        {
                            yield return AssetsInitializeHelper.InitAssetsManifest(context.loader.assetsManifest, AssetsManifest.runtimeLoadFile);
                        }
                        
                        var assetsCatalogPath = context.loader.GetAssetDownloadPath(AssetsCatalog.AssetsCatalogName);
                        yield return AssetsInitializeHelper.InitAssetsCatalog(context.loader.assetsManifest, PathUtility.GetFileLoadPath(assetsCatalogPath));
                    }
                    else
                    {
                        var loadPath = context.loader.GetAssetDownloadPath();
                        IOUtility.DeleteFile(PathUtility.Combine(loadPath, AssetsManifest.AssetsManifestName));
                        IOUtility.DeleteFile(PathUtility.Combine(loadPath, AssetsCatalog.AssetsCatalogName));
                
                        PlayerPrefs.SetString(key, buildGuid);
                        PlayerPrefs.Save();
                        
                        yield return AssetsInitializeHelper.InitAssetsManifest(context.loader.assetsManifest, AssetsManifest.runtimeLoadFile);
                    }
                }
                // else
                // {
                //     yield return AssetsInitializeHelper.InitAssetsManifest(context.loader.assetsManifest, AssetsManifest.runtimeLoadFile);
                // }

                OperationDone();
            }

            protected override void OperationDone(bool error = false)
            {
                base.OperationDone(error);
                if (!error)
                {
                    context.loader.OnInitialized();
                }
            }

            public override void Dispose()
            {
                AssetsInitializeHelper.Dispose();
                base.Dispose();
            }
        }
    }
}