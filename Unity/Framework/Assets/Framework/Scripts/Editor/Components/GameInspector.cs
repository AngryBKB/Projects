using Framework.Core;
using UnityEditor;
using UnityEditor.AnimatedValues;
using UnityEngine;

namespace Framework.Editor
{
    //[CustomEditor(typeof(Game), true)]
    public class GameInspector : UnityEditor.Editor
    {
        // private SerializedProperty launcherFileProp;
        // private SerializedProperty entryFileProp;
        // private SerializedProperty frameRateProp;
        // private SerializedProperty logEnabledProp;
        // private SerializedProperty logTypeProp;
        // private SerializedProperty loginServerProp;
        //
        // private AnimBool showLogEnableAnim;
        
        [MenuItem("Tools/Creat Game Root")]
        private static void CreateGameRoot()
        {
            var gameObject = new GameObject(nameof(GameApplication));
            var game = gameObject.AddComponent<GameApplication>();

            var transform = game.transform;
            var assets = new GameObject(nameof(Assets)).AddComponent<Assets>();
            assets.SetParent(transform);
            
            var downloader = new GameObject(nameof(Downloader)).AddComponent<Downloader>();
            downloader.SetParent(transform);

            var logFile = new GameObject(nameof(LogFile)).AddComponent<LogFile>();
            logFile.SetParent(transform);

            Selection.activeGameObject = gameObject;
            Undo.RegisterCreatedObjectUndo(gameObject, $"Create {gameObject.name}");
        }

        // private void OnEnable()
        // {
        //     launcherFileProp = serializedObject.FindProperty("launcherFile");
        //     entryFileProp = serializedObject.FindProperty("entryFile");
        //     frameRateProp = serializedObject.FindProperty("frameRate");
        //     logEnabledProp = serializedObject.FindProperty("logEnabled");
        //     logTypeProp = serializedObject.FindProperty("logType");
        //     loginServerProp = serializedObject.FindProperty("loginServer");
        //
        //     showLogEnableAnim = new AnimBool(logEnabledProp.boolValue);
        //     showLogEnableAnim.valueChanged.AddListener(Repaint);
        // }

        // public override void OnInspectorGUI()
        // {
        //     serializedObject.Update();
        //
        //     EditorGUILayout.PropertyField(launcherFileProp);
        //     EditorGUILayout.PropertyField(entryFileProp);
        //     
        //     EditorGUILayout.Space();
        //     EditorGUILayout.PropertyField(frameRateProp);
        //     EditorGUILayout.PropertyField(logEnabledProp);
        //
        //     showLogEnableAnim.target = logEnabledProp.boolValue;
        //     if (EditorGUILayout.BeginFadeGroup(showLogEnableAnim.faded))
        //     {
        //         ++EditorGUI.indentLevel;
        //         {
        //             EditorGUILayout.PropertyField(logTypeProp);
        //         }
        //         --EditorGUI.indentLevel;
        //     }
        //     
        //     EditorGUILayout.EndFadeGroup();
        //
        //     EditorGUILayout.Space();
        //     EditorGUILayout.PropertyField(loginServerProp);
        //
        //     serializedObject.ApplyModifiedProperties();
        // }
    }
}