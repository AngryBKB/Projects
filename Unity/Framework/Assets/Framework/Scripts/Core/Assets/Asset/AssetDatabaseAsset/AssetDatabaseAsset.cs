#if UNITY_EDITOR
using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Framework.Core
{
    public partial class AssetDatabaseAsset : Asset
    {
        private int delayFrame;
        
        internal AssetDatabaseAsset(string name, string key, Type type) : base(name, key, type)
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
            var mainAsset = AssetDatabase.LoadMainAssetAtPath(path);
            if (mainAsset != null)
            {
                if (type.IsInstanceOfType(mainAsset))
                {
                    asset = mainAsset;
                }
                else if (mainAsset is Texture && type == typeof(Sprite))
                {
                    var n = Path.GetFileNameWithoutExtension(name);
                    var assets = AssetDatabase.LoadAllAssetRepresentationsAtPath(path);
                    if (assets.Length == 1)
                    {
                        var a = assets[0];
                        if (a.name == n && type.IsInstanceOfType(a))
                        {
                            asset = a;
                        }                    
                    }
                }
            }

            AssetLoadCompleted();
        }
        
        protected override void OnAssetLoadCompleted()
        {
            if (asset == null)
            {
                isError = true;
            }
        }
    }
}
#endif