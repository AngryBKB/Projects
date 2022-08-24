#if UNITY_EDITOR
using System.IO;
using UnityEditor;

namespace Framework.Core
{
    public class AssetDatabaseAsset : Asset
    {
        internal AssetDatabaseAsset(string name) : base(name)
        {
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
            
            InternalLoad();
            return false;
        }

        private void InternalLoad()
        {
            var path = Path.Combine(PathUtility.EditorContentPath, name);
            var mainAsset = AssetDatabase.LoadMainAssetAtPath(path);//AssetDatabase.LoadAllAssetsAtPath(Path.Combine(PathUtility.EditorContentPath, name));//Resources.LoadAll(name);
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
}
#endif