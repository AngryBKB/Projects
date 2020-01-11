using Framework.Core;
using UnityEditor;

namespace Framework.Editor {
    public class UICreatorEditor {
        [MenuItem("Tools/Creat UI Root")]
        private static void CreateUIRoot() {
            UIRootCreator.CreateUIRoot();
        }
    }
}