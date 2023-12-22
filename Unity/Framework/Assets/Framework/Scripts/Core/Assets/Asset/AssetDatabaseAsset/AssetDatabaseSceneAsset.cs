#if UNITY_EDITOR
using UnityEditor;
using UnityEngine.SceneManagement;

namespace Framework.Core
{
    public class AssetDatabaseSceneAsset : SceneAsset
    {
        protected override string scenePath
        {
            get
            {
                return $"{rootPath}{name}";
            }
        }
        
        internal AssetDatabaseSceneAsset(string name) : base(name)
        {
        }

        internal override void Load(bool async)
        {
            base.Load(async);
            
            var scenePath = AssetDatabase.GetMainAssetTypeAtPath($"{rootPath}{name}");
            if (scenePath != typeof(UnityEditor.SceneAsset))
            {
                AssetLoadCompleted();
            }
        }

        internal override bool Update()
        {
            if (isDone)
            {
                return false;
            }

            if (unloadOperation != null)
            {
                if (!unloadOperation.isDone)
                {
                    return true;
                }

                unloadOperation = null;
            }

            if (loadOperation == null)
            {
                var loadSceneParameters = new LoadSceneParameters
                {
                    loadSceneMode = mode
                };
                
                loadOperation = UnityEditor.SceneManagement.EditorSceneManager.LoadSceneAsyncInPlayMode(scenePath, loadSceneParameters);
                if (loadOperation == null)
                {
                    AssetLoadCompleted();
                    return false;
                }
            }

            if (!loadOperation.isDone)
            {
                progress = loadOperation.progress;
                return true;
            }

            AssetLoadCompleted();
            return false;
        }
    }
}

#endif
