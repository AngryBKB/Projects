#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace Framework.Core
{
    public partial class AssetDatabaseAsset : Asset
    {
        private int delayFrame;
        
        internal AssetDatabaseAsset(string name) : base(name)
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
                InternalLoad();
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
            
            InternalLoad();
            return false;
        }

        private void InternalLoad()
        {
            var path = $"{rootPath}{name}";
            var mainAsset = AssetDatabase.LoadMainAssetAtPath(path);
            if (mainAsset != null)
            {
                var assets = AssetDatabase.LoadAllAssetRepresentationsAtPath(path);
                ArrayUtility.Insert(ref assets, 0, mainAsset);
                OnAssetsLoaded(assets);
            }
            else
            {
                OnAssetsLoaded();
            }
        }
    }

    public partial class AssetDatabaseAsset
    {
        public override Sprite sprite
        {
            get
            {
                if (subAssets.Count > 0)
                {
                    return subAssets[0] as Sprite;
                }

                return null;
            }
        }
    }
}
#endif