using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using Object = UnityEngine.Object;

namespace Framework.Editor
{
    public class AssetBuildsFilter
    {
        private static readonly List<string> filter1 = new List<string>
        {
            ".cs",
            ".lua",
            ".dll",
            ".meta",
            ".tpsheet",
        };

        private static readonly List<Type> filter2 = new List<Type>
        {
            typeof(LightingDataAsset)
        };

        public static bool Valid(string name)
        {
            var extension = Path.GetExtension(name);
            return !filter1.Contains(extension);
        }

        public static bool Valid(Object obj)
        {
            return obj != null && !filter2.Contains(obj.GetType());
        }
    }
}