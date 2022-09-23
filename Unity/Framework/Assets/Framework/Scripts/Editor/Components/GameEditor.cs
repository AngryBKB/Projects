using Framework.Core;
using UnityEditor;
using UnityEditor.AnimatedValues;
using UnityEngine;

namespace Framework.Editor
{
    [CustomEditor(typeof(Game), true)]
    public class GameEditor : UnityEditor.Editor
    {
        private SerializedProperty enablePatchesProp;
        private SerializedProperty useAssetBundleProp;
        private SerializedProperty clearHotAssetsProp;
        private SerializedProperty checkHotUpdateProp;
        private SerializedProperty frameRateProp;
        private SerializedProperty logEnabledProp;
        private SerializedProperty logTypeProp;

        private AnimBool showLogEnableAnim;
        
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

            var localization = new GameObject("Localization").AddComponent<LocalizationManager>();
            localization.SetParent(entry.transform);

            var timer = new GameObject("Timer").AddComponent<TimerManager>();
            timer.SetParent(entry.transform);

            var sound = new GameObject("Sound").AddComponent<SoundManager>();
            sound.SetParent(entry.transform);

            var ui = new GameObject("UI").AddComponent<UIManager>();
            ui.SetParent(entry.transform);

            var procedure = new GameObject("Scene").AddComponent<ProcedureManager>();
            procedure.SetParent(entry.transform);

            var settings = new GameObject("Settings").AddComponent<SettingsManager>();
            settings.SetParent(entry.transform);

            var file = new GameObject("File").AddComponent<FileManager>();
            file.SetParent(entry.transform);

            Selection.activeGameObject = game.gameObject;
            Undo.RegisterCreatedObjectUndo(game, $"Create {game.name}");
        }

        private void OnEnable()
        {
            enablePatchesProp = serializedObject.FindProperty("enablePatches");
            useAssetBundleProp = serializedObject.FindProperty("useAssetBundle");
            clearHotAssetsProp = serializedObject.FindProperty("clearHotAssets");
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

            EditorGUILayout.PropertyField(enablePatchesProp);
            EditorGUILayout.Space();

            EditorGUILayout.PropertyField(useAssetBundleProp);
            EditorGUILayout.PropertyField(clearHotAssetsProp);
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
    }
}