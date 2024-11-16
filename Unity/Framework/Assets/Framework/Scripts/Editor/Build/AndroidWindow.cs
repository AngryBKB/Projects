using System;
using System.IO;
using Framework.Logger;
using UnityEditor;
using UnityEngine;

namespace Framework.Editor
{
    public class AndroidWindow : EditorWindow
    {
        private string adbPath;
        private string pushFrom;
        private string pushTo;

        private const string key_adbPath = "adb_path";
        private const string key_pushFrom = "push_pathFrom";
        private const string key_pushTo = "push_pathTo";

        [MenuItem("Tools/Android/Android Window", priority = 5)]
        public static void Open()
        {
            var window = GetWindow<AndroidWindow>();
            window.titleContent = new GUIContent("Android Window");
            window.Show();
        }

        private void OnFocus()
        {
            if (string.IsNullOrEmpty(adbPath))
            {
                adbPath = EditorPrefs.GetString(key_adbPath, "");
            }

            if (string.IsNullOrEmpty(pushFrom))
            {
                pushFrom = EditorPrefs.GetString(key_pushFrom, "");
            }

            if (string.IsNullOrEmpty(pushTo))
            {
                pushTo = EditorPrefs.GetString(key_pushTo, "");
            }
        }

        private void OnGUI()
        {
            GUILayout.BeginVertical();
            
            GUILayout.BeginHorizontal();
            EditorGUILayout.LabelField(new GUIContent("ADB"), GUILayout.Width(40));
            EditorGUI.BeginChangeCheck();
            adbPath = EditorGUILayout.TextField(adbPath);
            if (EditorGUI.EndChangeCheck())
            {
                EditorPrefs.SetString(key_adbPath, adbPath);
            }

            if (GUILayout.Button("Browse", GUILayout.Width(100)))
            {
                SelectAdbFile();
            }

            GUILayout.EndHorizontal();
            
            GUILayout.Space(20);

            GUILayout.BeginHorizontal();

            EditorGUILayout.LabelField(new GUIContent("Push From"), GUILayout.Width(80));
            EditorGUI.BeginChangeCheck();
            pushFrom = EditorGUILayout.TextField(pushFrom);
            if (EditorGUI.EndChangeCheck())
            {
                EditorPrefs.SetString(key_pushFrom, pushFrom);
            }
            
            if (GUILayout.Button("Browse", GUILayout.Width(100)))
            {
                SelectPushFrom();
            }
            
            GUILayout.EndHorizontal();
            
            GUILayout.BeginHorizontal();

            EditorGUILayout.LabelField(new GUIContent("Push To"), GUILayout.Width(80));
            EditorGUI.BeginChangeCheck();
            pushTo = EditorGUILayout.TextField(pushTo);
            if (EditorGUI.EndChangeCheck())
            {
                EditorPrefs.SetString(key_pushTo, pushTo);
            }
            
            GUILayout.EndHorizontal();

            if (GUILayout.Button("Push Hotfix"))
            {
                EditorApplication.delayCall += PushHotfix;
            }
            
            GUILayout.EndVertical();
        }

        private void PushHotfix()
        {
            if (!File.Exists(adbPath))
            {
                throw new FileNotFoundException(adbPath);
            }

            if (!Directory.Exists(pushFrom))
            {
                throw new DirectoryNotFoundException(pushFrom);
            }

            var adb = string.Format("\"{0}\"", adbPath);
            var args = string.Format("shell mkdir '{0}'", pushTo);
            ProcessHelper.Run(adb, args, useShell:false);

            args = string.Format("push \"{0}\" \"{1}\"", pushFrom, pushTo);
            ProcessHelper.Run(adb, args, useShell:false);
            
            Log.Debug("Push Finish!");
        }
        
        private void SelectAdbFile()
        {
            string path;
            if (File.Exists(adbPath))
            {
                path = Path.GetDirectoryName(adbPath);
            }
            else
            {
                path = Environment.CurrentDirectory;
            }
            
            path = EditorUtility.OpenFilePanel("Select adb.exe", path, "exe");
            if (string.IsNullOrEmpty(path))
            {
                return;
            }

            adbPath = path;
            EditorPrefs.SetString(key_adbPath, adbPath);
        }

        private void SelectPushFrom()
        {
            string path;
            if (Directory.Exists(pushFrom))
            {
                path = pushFrom;
            }
            else
            {
                path = Environment.CurrentDirectory;
            }

            path = EditorUtility.OpenFolderPanel("Select Push From", path, "");
            if (string.IsNullOrEmpty(path))
            {
                return;
            }

            pushFrom = path;
            EditorPrefs.SetString(key_pushFrom, pushFrom);
        }
    }
}