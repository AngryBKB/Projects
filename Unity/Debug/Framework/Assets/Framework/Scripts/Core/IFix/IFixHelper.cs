using System.IO;
using IFix.Core;
using UnityEngine;

namespace Framework.Core
{
    public static class IFixHelper
    {
        public static void Init()
        {
            VirtualMachine.Info = Debug.LogError;
            var patchesFile = $"{PathUtility.HotAssetBundlePath}/{PathUtility.AssetBundlePatchesName}";
            if (!File.Exists(patchesFile))
            {
                return;
            }
            
            var assetBundle = AssetBundle.LoadFromFile(patchesFile);
            var assets = assetBundle.LoadAllAssets();
            foreach (var asset in assets)
            {
                if (asset is TextAsset textAsset)
                {
                    PatchManager.Load(new MemoryStream(textAsset.bytes));
                }
            }

            assetBundle.Unload(true);
        }

        public static void Dispose()
        {
            VirtualMachine.Info = null;
        }
    }
}