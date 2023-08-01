using System.IO;
using IFix.Core;
using UnityEngine;

namespace Framework.Core
{
    public static class IFixHelper
    {
        public static void Init()
        {
            VirtualMachine.Info = Log.Error;
            var patchesFile = GameEntry.assets.GetAssetDownloadPath("patches");
            if (!File.Exists(patchesFile))
            {
                return;
            }
            
            var assetBundle = AssetBundle.LoadFromFile(patchesFile);
            var assets = assetBundle.LoadAllAssets<TextAsset>();
            foreach (var asset in assets)
            {
                PatchManager.Load(new MemoryStream(asset.bytes));
            }

            assetBundle.Unload(true);
        }

        public static void Dispose()
        {
            VirtualMachine.Info = null;
        }
    }
}