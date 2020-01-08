using UnityEditor;

public class UICreatorEditor {
    [MenuItem("Tools/Creat UI Root")]
    private static void CreateUIRoot() {
        UIRootCreator.CreateUIRoot();
    }
}