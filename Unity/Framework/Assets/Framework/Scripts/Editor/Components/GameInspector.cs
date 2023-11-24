using Framework.Core;
using UnityEditor;
using UnityEditor.AnimatedValues;
using UnityEngine;

namespace Framework.Editor
{
    [CustomEditor(typeof(Game), true)]
    public class GameInspector : UnityEditor.Editor
    {
        private SerializedProperty launcherFileProp;
        private SerializedProperty frameRateProp;
        private SerializedProperty logEnabledProp;
        private SerializedProperty logTypeProp;
        private SerializedProperty loginServerProp;

        private AnimBool showLogEnableAnim;
        
        [MenuItem("Tools/Creat Game Root")]
        private static void CreateGameRoot()
        {
            var game = new GameObject("Game").AddComponent<Game>();
            game.frameRate = 60;
            game.logEnabled = true;
            game.logType = LogType.Log;

            var transform = game.transform;
            var assets = new GameObject("Assets").AddComponent<Assets>();
            assets.SetParent(transform);
            
            var downloader = new GameObject("Downloader").AddComponent<Downloader>();
            downloader.SetParent(transform);

            var entry = new GameObject("GameEntry").AddComponent<GameEntry>();
            entry.SetParent(transform);
            entry.gameObject.SetActive(false);

            transform = entry.transform;
            var config = new GameObject("Config").AddComponent<ConfigManager>();
            config.SetParent(transform);

            var pool = new GameObject("Pool").AddComponent<PoolManager>();
            pool.SetParent(transform);

            var localization = new GameObject("Localization").AddComponent<LocalizationManager>();
            localization.SetParent(transform);

            var timer = new GameObject("Timer").AddComponent<TimerManager>();
            timer.SetParent(transform);

            var sound = new GameObject("Sound").AddComponent<SoundManager>();
            sound.SetParent(transform);

            var ui = new GameObject("UI").AddComponent<UIManager>();
            ui.SetParent(transform);

            var procedure = new GameObject("Procedure").AddComponent<ProcedureManager>();
            procedure.SetParent(transform);

            var settings = new GameObject("Settings").AddComponent<SettingsManager>();
            settings.SetParent(transform);

            var file = new GameObject("File").AddComponent<FileManager>();
            file.SetParent(transform);

            var net = new GameObject("Net").AddComponent<NetManager>();
            net.SetParent(transform);

            Selection.activeGameObject = game.gameObject;
            Undo.RegisterCreatedObjectUndo(game, $"Create {game.name}");
        }

        private void OnEnable()
        {
            launcherFileProp = serializedObject.FindProperty("launcherFile");
            frameRateProp = serializedObject.FindProperty("frameRate");
            logEnabledProp = serializedObject.FindProperty("logEnabled");
            logTypeProp = serializedObject.FindProperty("logType");
            loginServerProp = serializedObject.FindProperty("loginServer");

            showLogEnableAnim = new AnimBool(logEnabledProp.boolValue);
            showLogEnableAnim.valueChanged.AddListener(Repaint);
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            EditorGUILayout.PropertyField(launcherFileProp);
            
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

            EditorGUILayout.Space();
            EditorGUILayout.PropertyField(loginServerProp);

            serializedObject.ApplyModifiedProperties();
        }
    }
}