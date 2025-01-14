#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEditor;
using Object = UnityEngine.Object;

namespace Framework.Core
{
    public partial class AssetDatabaseSubAsset : Asset
    {
        private int delayFrame;
        private static readonly List<Object> objectsCache = new List<Object>(16);
        
        internal AssetDatabaseSubAsset(string name, string key, Type type) : base(name, key, type)
        {
            delayFrame = 2;
        }

        internal override void Load(bool async)
        {
            if (isDone)
            {
                return;
            }

            if (!async)
            {
                LoadInternal();
            }
        }

        internal override bool Update()
        {
            if (isDone)
            {
                return false;
            }

            if (delayFrame > 0)
            {
                delayFrame -= 1;
                return true;
            }
            
            LoadInternal();
            return false;
        }

        private void LoadInternal()
        {
            var path = $"{rootPath}{name}";
            
            var assetList = objectsCache;
            assetList.Clear();
            
            var mainAsset = AssetDatabase.LoadMainAssetAtPath(path);
            if (mainAsset != null && type.IsInstanceOfType(mainAsset))
            {
                assetList.Add(mainAsset);
            }
            
            var assets = AssetDatabase.LoadAllAssetRepresentationsAtPath(path);
            foreach (var a in assets)
            {
                if (type.IsInstanceOfType(a))
                {
                    assetList.Add(a);
                }
            }
            
            if (assetList.Count > 0)
            {
                asset = assetList[0];
                allAssets = assetList.ToArray();
            }
            
            AssetLoadCompleted();
        }
    }
}
#endif