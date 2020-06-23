using System.IO;
using Framework.Core;
using UnityEditor;

namespace Framework.Editor {
    public class UIRootCreateEditor {
        [MenuItem("Tools/Creat UI Root")]
        private static void CreateUIRoot() {
            UIRoot.CreateUIRoot();
        }
    }
}