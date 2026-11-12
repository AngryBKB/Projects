using UnityEditor;
using UnityEngine;

namespace Framework.Editor
{
    [CustomEditor(typeof(AssetImporterProcessor), true)]
    public class AssetImporterProcessorEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();

            GUILayout.Space(20);
            if (GUILayout.Button("Reimport All"))
            {
                if (target is AssetImporterProcessor processor)
                {
                    EditorUtility.SetDirty(target);
                    AssetDatabase.SaveAssetIfDirty(target);
                    processor.ReimportAll();
                }
            }
        }
    }
}