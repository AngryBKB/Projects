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
        
        [MenuItem("Tools/Creat Game Root")]
        private static void CreateGameRoot()
        {
            var game = new GameObject("Game").AddComponent<Game>();
            game.frameRate = 60;
            game.logEnabled = true;
            game.logType = LogType.Log;

            var entry = new GameObject("GameEntry").AddComponent<GameEntry>();
            entry.SetParent(game.transform);
            entry.gameObject.SetActive(false);

            var config = new GameObject("Config").AddComponent<ConfigManager>();
            config.SetParent(entry.transform);

            var resource = new GameObject("Resource").AddComponent<ResourceManager>();
            resource.SetParent(entry.transform);

            var pool = new GameObject("Pool").AddComponent<PoolManager>();
            pool.SetParent(entry.transform);

            var localization = new GameObject("Localization").AddComponent<Localization>();
            localization.SetParent(entry.transform);

            var timer = new GameObject("Timer").AddComponent<TimerManager>();
            timer.SetParent(entry.transform);

            var sound = new GameObject("Sound").AddComponent<SoundManager>();
            sound.SetParent(entry.transform);

            var ui = new GameObject("UI").AddComponent<UIManager>();
            ui.SetParent(entry.transform);

            var scene = new GameObject("Scene").AddComponent<SceneManager>();
            scene.SetParent(entry.transform);

            Selection.activeGameObject = game.gameObject;
            Undo.RegisterCreatedObjectUndo(game, $"Create {game.name}");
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
            if (!EditorApplication.isPlaying)
            {
                return;
            }
            
            var game = target as Game;
            if (game == null || !game.isStarted)
            {
                return;
            }

            string text = Assets.ToString();
            text += $"\n\n\n{GameEntry.ui}";
            text += $"\n\n\n{GameEntry.pool}";
            text += $"\n\n\n{GameEntry.config}";
            text += $"\n\n\n{GameEntry.sound}";
            text += $"\n\n\n{GameEntry.timer}";

            GUI.Label(r, text, previewLabelStyle);
        }
    }
}