using Framework.Core;
using UnityEditor;
using UnityEditor.AnimatedValues;
using UnityEngine;

namespace Framework.Editor
{
    [CustomEditor(typeof(Game), true)]
    public class GameEditor : UnityEditor.Editor
    {
        private SerializedProperty clearHotAssetsProp;
        private SerializedProperty enablePatchesProp;
        private SerializedProperty useAssetBundleProp;
        private SerializedProperty checkHotUpdateProp;
        private SerializedProperty frameRateProp;
        private SerializedProperty logEnabledProp;
        private SerializedProperty logTypeProp;

        private AnimBool showLogEnableAnim;

        private GUIStyle m_PreviewLabelStyle;
        protected GUIStyle previewLabelStyle
        {
            get
            {
                if (m_PreviewLabelStyle == null)
                {
                    m_PreviewLabelStyle = new GUIStyle("PreOverlayLabel")
                    {
                        richText = true,
                        alignment = TextAnchor.UpperLeft,
                        fontStyle = FontStyle.Normal
                    };
                }

                return m_PreviewLabelStyle;
            }
        }

        private void OnEnable()
        {
            clearHotAssetsProp = serializedObject.FindProperty("clearHotAssets");
            enablePatchesProp = serializedObject.FindProperty("enablePatches");
            useAssetBundleProp = serializedObject.FindProperty("useAssetBundle");
            checkHotUpdateProp = serializedObject.FindProperty("checkHotUpdate");
            frameRateProp = serializedObject.FindProperty("frameRate");
            logEnabledProp = serializedObject.FindProperty("logEnabled");
            logTypeProp = serializedObject.FindProperty("logType");
            
            showLogEnableAnim = new AnimBool(logEnabledProp.boolValue);
            showLogEnableAnim.valueChanged.AddListener(Repaint);
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            EditorGUILayout.PropertyField(clearHotAssetsProp);
            EditorGUILayout.PropertyField(enablePatchesProp);
            EditorGUILayout.PropertyField(useAssetBundleProp);
            EditorGUILayout.PropertyField(checkHotUpdateProp);
            
            EditorGUILayout.Space();
            EditorGUILayout.PropertyField(frameRateProp);
            EditorGUILayout.PropertyField(logEnabledProp);

            showLogEnableAnim.target = logEnabledProp.boolValue;
            if (EditorGUILayout.BeginFadeGroup(showLogEnableAnim.faded))
            {
                ++EditorGUI.indentLevel;
                {
                    EditorGUILayout.PropertyField(logTypeProp);
                }
                --EditorGUI.indentLevel;
            }
            
            EditorGUILayout.EndFadeGroup();

            serializedObject.ApplyModifiedProperties();
        }

        public override bool HasPreviewGUI()
        {
            return Application.isPlaying;
        }

        public override bool RequiresConstantRepaint()
        {
            return Application.isPlaying;
        }

        public override void OnPreviewGUI(Rect r, GUIStyle background)
        {
            var game = target as Game;
            if (game == null || !game.running)
            {
                return;
            }

            string text = Assets.ToString();
            text += $"\n\n\n{UIManager.Instance}";
            text += $"\n\n\n{PoolManager.Instance}";
            text += $"\n\n\n{ConfigManager.Instance}";
            text += $"\n\n\n{AudioManager.Instance}";
            text += $"\n\n\n{TimerManager.Instance}";

            GUI.Label(r, text, previewLabelStyle);
        }
    }
}