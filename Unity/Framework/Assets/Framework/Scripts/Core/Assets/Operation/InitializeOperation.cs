using UnityEngine.Networking;

namespace Framework.Core
{
    public class InitializeOperation : AssetOperation
    {
        private State state;
        private UnityWebRequest webRequest;

        public InitializeOperation(AssetLoader assetLoader) : base(assetLoader)
        {
            state = State.Wait;
            LoadAssetsManifest();
        }

        private bool Version()
        {
#if !UNITY_EDITOR
                var lastVersion = UnityEngine.PlayerPrefs.GetString("AppVersion", "");
                if (UnityEngine.Application.version != lastVersion)
                {
                    Log.Error($"clear last version({lastVersion}) assets");
                    IOUtility.ClearDirectory(PathUtility.HotAssetBundlePath);
                    UnityEngine.PlayerPrefs.SetString("AppVersion", UnityEngine.Application.version);
                    UnityEngine.PlayerPrefs.Save();
                }
#endif

            return false;
        }

        private bool LoadAssetsManifest()
        {
#if UNITY_EDITOR
            if (assetLoader.loaderType == AssetLoaderType.AssetDatabase && state == State.Wait)
            {
                var assembly = System.Reflection.Assembly.Load("Framework.Editor");
                var type = assembly.GetType("Framework.Editor.AssetSettings", false, false);
                var settings = type.InvokeMember("GetDefault", System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.InvokeMethod, null, null, null);
                if (settings != null)
                {
                    const System.Reflection.BindingFlags invokeAttr = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.GetField;
                    var value = type.InvokeMember("rootPath", invokeAttr, null, settings, null);
                    assetLoader.rootPath = value.ToString();

                    value = type.InvokeMember("downloadUrl", invokeAttr, null, settings, null);
                    var downloadUrl = StringEvaluator.Evaluate(value.ToString(), '[', ']');
                    downloadUrl = StringEvaluator.Evaluate(downloadUrl);
                    assetLoader.assetsManifest.SetDownloadUrl(downloadUrl);

                    value = type.InvokeMember("loadPath", invokeAttr, null, settings, null);
                    var loadPath = StringEvaluator.Evaluate(value.ToString(), '[', ']');
                    loadPath = StringEvaluator.Evaluate(loadPath);
                    assetLoader.assetsManifest.SetLoadPath(loadPath);

                    value = type.InvokeMember("downloadPath", invokeAttr, null, settings, null);
                    var downloadPath = StringEvaluator.Evaluate(value.ToString(), '[', ']');
                    downloadPath = StringEvaluator.Evaluate(downloadPath);
                    assetLoader.assetsManifest.SetDownloadPath(downloadPath);
                }

                state = State.End;
                return false;
            }
#endif

            if (state == State.Wait)
            {
                var path = AssetsManifest.runtimeDownloadFile;
                if (!System.IO.File.Exists(path))
                {
                    path = AssetsManifest.runtimeLoadFile;
                }

                webRequest = UnityWebRequest.Get(path);
                webRequest.SendWebRequest();
                state = State.AssetsManifest;
                return true;
            }

            if (state == State.AssetsManifest)
            {
                if (!webRequest.isDone)
                {
                    return true;
                }

                var buffer = new BinaryBuffer(webRequest.downloadHandler.data);
                assetLoader.assetsManifest.OnDeserialize(buffer);
                webRequest.Dispose();
                webRequest = null;
            }

            state = State.End;
            return false;
        }

        public override bool MoveNext()
        {
            if (isDone)
            {
                return false;
            }

            var result = LoadAssetsManifest();
            if (result)
            {
                return true;
            }

            isDone = state == State.End;
            if (isDone)
            {
                InvokeComplete();
            }

            return !isDone;
        }

        private enum State
        {
            Wait,
            Version,
            AssetsManifest,
            End,
        }
    }
}