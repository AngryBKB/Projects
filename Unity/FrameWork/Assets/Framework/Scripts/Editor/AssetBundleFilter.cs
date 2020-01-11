using System.Collections.Generic;
using System.IO;

namespace Framework.Editor {
    public class AssetBundleFilter {
        private static readonly HashSet<string> filter = new HashSet<string> {
            ".cs",
            ".lua",
            ".tpsheet",
        };

        public static bool ValidAssetBundle(string name) {
            string extension = Path.GetExtension(name);
            return !filter.Contains(extension);
        }
    }
}