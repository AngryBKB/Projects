using UnityEditor;
using UnityEngine;

namespace Platformer.Common.Editor
{
    [CustomEditor(typeof(CharacterBase), true)]
    public class CharacterBaseInspector : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            if (Application.isPlaying)
            {
                var characterBase = (CharacterBase)target;
                EditorGUILayout.LabelField("State", characterBase.State.ToString());
                EditorGUILayout.Space();
            }
            
            base.OnInspectorGUI();
        }
    }
}