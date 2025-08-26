#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using Framework.Core;
using UnityEngine;

namespace Examples
{
    [ExecuteInEditMode]
    public class WorldSplitterHide : MonoBehaviour
    {
        public string scenePath;
        public List<WorldTileCollection> tileCollections = new List<WorldTileCollection>();

        private void Awake()
        {
            if (scenePath == null)
            {
                ResetScenePath();
            }
        }

        public string GetPath(string path)
        {
            return Path.Combine(scenePath, path);
        }
        
        private void ResetScenePath()
        {
            scenePath = Path.GetDirectoryName(gameObject.scene.path).AltDirStyle();
        }
    }
}
#endif