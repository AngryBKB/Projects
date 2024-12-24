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
        private string deletePath;
        private string installPath;

        private const string key_adbPath = "adb_path";
        private const string key_pushFrom = "push_pathFrom";
        private const string key_pushTo = "push_pathTo";
        private const string key_deletePath = "delete_path";
        private const string key_installPath = "install_path";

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

            if (string.IsNullOrEmpty(deletePath))
            {
                deletePath = EditorPrefs.GetString(key_deletePath, "");
            }

            if (string.IsNullOrEmpty(installPath))
            {
                installPath = EditorPrefs.GetString(key_installPath, "");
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

            if (GUILayout.Button("Push Files"))
            {
                EditorApplication.delayCall += PushFiles;
            }
            
            GUILayout.Space(20);
            GUILayout.BeginHorizontal();
            EditorGUILayout.LabelField(new GUIContent("Delete"), GUILayout.Width(80));
            EditorGUI.BeginChangeCheck();
            deletePath = EditorGUILayout.TextField(deletePath);
            if (EditorGUI.EndChangeCheck())
            {
                EditorPrefs.SetString(key_deletePath, deletePath);
            }
            
            GUILayout.EndHorizontal();

            if (GUILayout.Button("Delete Files"))
            {
                EditorApplication.delayCall += DeleteFiles;
            }
            
            GUILayout.Space(20);
            GUILayout.BeginHorizontal();
            EditorGUILayout.LabelField(new GUIContent("Install"), GUILayout.Width(80));
            EditorGUI.BeginChangeCheck();
            installPath = EditorGUILayout.TextField(installPath);
            if (EditorGUI.EndChangeCheck())
            {
                EditorPrefs.SetString(key_installPath, installPath);
            }
            
            if (GUILayout.Button("Browse", GUILayout.Width(100)))
            {
                SelectAPK();
            }
            
            GUILayout.EndHorizontal();

            if (GUILayout.Button("Install APK"))
            {
                EditorApplication.delayCall += InstallAPK;
            }
            
            GUILayout.EndVertical();
        }

        private void PushFiles()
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
            //ProcessHelper.Run(adb, args, useShell:false);

            args = string.Format("push \"{0}\" \"{1}\"", pushFrom, pushTo);
            ProcessHelper.Run(adb, args, useShell:false);
            
            Log.Debug("Push Files Finish!");
        }

        private void DeleteFiles()
        {
            if (!File.Exists(adbPath))
            {
                throw new FileNotFoundException(adbPath);
            }
            
            var adb = string.Format("\"{0}\"", adbPath);
            var args = string.Format("shell rm -rf '{0}'", deletePath);
            ProcessHelper.Run(adb, args, useShell:false);
            Log.Debug("Delete Files Finish!");
        }

        private void InstallAPK()
        {
            if (!File.Exists(adbPath))
            {
                throw new FileNotFoundException(adbPath);
            }
            
            if (!File.Exists(installPath))
            {
                throw new FileNotFoundException(installPath);
            }
            
            var adb = string.Format("\"{0}\"", adbPath);
            var args = string.Format("install \"{0}\"", installPath);
            ProcessHelper.Run(adb, args, useShell:false);
            Log.Debug("Install APK Finish!");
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

        private void SelectAPK()
        {
            string path;
            if (File.Exists(installPath))
            {
                path = Path.GetDirectoryName(installPath);
            }
            else
            {
                path = Environment.CurrentDirectory;
            }

            path = EditorUtility.OpenFilePanel("Select APK", path, "apk");
            if (string.IsNullOrEmpty(path))
            {
                return;
            }

            installPath = path;
            EditorPrefs.SetString(key_installPath, installPath);
        }
    }
}