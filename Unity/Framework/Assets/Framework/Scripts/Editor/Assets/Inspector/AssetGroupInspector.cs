using UnityEditor;

namespace Framework.Editor
{
    [CustomEditor(typeof(AssetGroup))]
    public class AssetGroupInspector : UnityEditor.Editor
    {
        private SerializedProperty enableProp;
        private SerializedProperty packMethodProp;
        private SerializedProperty customNameProp;
        private SerializedProperty customPackMethodProp;
        private SerializedProperty filterProp;
        private SerializedProperty entriesProp;
        
        private void OnEnable()
        {
            enableProp = serializedObject.FindProperty("enable");
            packMethodProp = serializedObject.FindProperty("packMethod");
            customNameProp = serializedObject.FindProperty("customName");
            customPackMethodProp = serializedObject.FindProperty("customPackMethod");
            filterProp = serializedObject.FindProperty("filter");
            entriesProp = serializedObject.FindProperty("entries");
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            
            EditorGUILayout.PropertyField(enableProp);
            EditorGUILayout.PropertyField(packMethodProp);

            var packMethod = (AssetPackMethod)packMethodProp.intValue;
            if (packMethod == AssetPackMethod.CustomName)
            {
                EditorGUI.BeginChangeCheck();
                EditorGUILayout.PropertyField(customNameProp);
                if (EditorGUI.EndChangeCheck())
                {
                    var customName = customNameProp.stringValue;
                    if (string.IsNullOrWhiteSpace(customName) || customName.Length == 0)
                    {
                        customNameProp.stringValue = AssetGroup.DefaultCustomName;
                    }
                }
            }
            else if (packMethod == AssetPackMethod.CustomMethod)
            {
                EditorGUILayout.PropertyField(customPackMethodProp);
            }

            EditorGUILayout.PropertyField(filterProp);
            EditorGUILayout.PropertyField(entriesProp);

            serializedObject.ApplyModifiedProperties();
        }
    }
}