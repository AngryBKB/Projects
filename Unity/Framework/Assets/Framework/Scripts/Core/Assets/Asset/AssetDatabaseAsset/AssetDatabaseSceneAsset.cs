#if UNITY_EDITOR
namespace Framework.Core
{
    public class AssetDatabaseSceneAsset : SceneAsset
    {
        internal AssetDatabaseSceneAsset(string name) : base(name)
        {
        }

        internal override void Load(bool async)
        {
            base.Load(async);
            
            var scenePath = UnityEditor.AssetDatabase.GetMainAssetTypeAtPath($"{rootPath}{name}");
            if (scenePath != typeof(UnityEditor.SceneAsset))
            {
                AssetLoadCompleted();
            }
        }
    }
}

#endif
