#if UNITY_EDITOR
using UnityEditor;
using UnityEngine.SceneManagement;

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
            
            var assetType = AssetDatabase.GetMainAssetTypeAtPath($"{rootPath}{name}");
            if (assetType != typeof(UnityEditor.SceneAsset))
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
                
                loadOperation = UnityEditor.SceneManagement.EditorSceneManager.LoadSceneAsyncInPlayMode($"{rootPath}{name}", loadSceneParameters);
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
        
        protected override void OnAssetLoadCompleted()
        {
            if (loadOperation == null || !loadOperation.isDone)
            {
                isError = true;
            }
            else
            {
                scene = SceneManager.GetSceneByPath($"{rootPath}{name}");
                isError = !scene.IsValid();
            }
            
            loadOperation = null;
        }
    }
}

#endif
