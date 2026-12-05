using Framework.Core.Game;
using TMPro.EditorUtilities;
using UnityEditor;

namespace Framework.Editor
{
    [CustomEditor(typeof(XLocTextMeshProUGUI), true)]
    [CanEditMultipleObjects]
    public class XLocTextMeshProUGUIInspector : TMP_EditorPanelUI
    {
        private SerializedProperty keyProp;

        protected override void OnEnable()
        {
            base.OnEnable();
            keyProp = serializedObject.FindProperty("key");
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            EditorGUILayout.PropertyField(keyProp);

            serializedObject.ApplyModifiedProperties();
            EditorGUILayout.Space();

            base.OnInspectorGUI();
        }
    }
}
