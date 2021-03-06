using System.IO;
using Framework.Core;
using IFix.Core;
using UnityEngine;

namespace IFix
{
    public class IFixHelper
    {
        public static void Init()
        {
            VirtualMachine.Info = Debug.Log;
            var patchesPath = $"{PathUtility.HotAssetBundlePath}/{PathUtility.AssetBundlePatchesFile}";
            if (!File.Exists(patchesPath))
            {
                return;
            }
            
            var assetBundle = AssetBundle.LoadFromFile(patchesPath);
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