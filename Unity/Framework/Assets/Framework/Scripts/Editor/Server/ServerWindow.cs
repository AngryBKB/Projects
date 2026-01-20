using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Framework.Editor
{
    public class ServerWindow : EditorWindow
    {
        private string path;
        private string ip;
        private int port;

        private const string default_path = "E:/Projects/Projects/VS/Server/Server/bin/Debug/net5.0/Server.exe";
        private const string default_ip = "127.0.0.1";
        private const int default_port = 7788;

        private const string key_path = "server_path";
        private const string key_ip = "server_ip";
        private const string key_port = "server_port";

        [MenuItem("Tools/Server/ServerWindow", priority = 10)]
        public static void Open()
        {
            var window = GetWindow<ServerWindow>();
            window.titleContent = new GUIContent("Server Window");
            window.minSize = new Vector2(430, 250);

            window.Show();
        }

        private void OnFocus()
        {
            if (string.IsNullOrEmpty(path))
            {
                path = EditorPrefs.GetString(key_path, default_path);
            }
            
            if (string.IsNullOrEmpty(ip))
            {
                ip = EditorPrefs.GetString(key_ip, default_ip);
            }

            if (port <= 0)
            {
                port = EditorPrefs.GetInt(key_port, default_port);
            }
        }

        private void OnGUI()
        {
            GUILayout.BeginVertical();
            
            GUILayout.BeginHorizontal();

            EditorGUILayout.LabelField(new GUIContent("Path"), GUILayout.Width(40));
            EditorGUI.BeginChangeCheck();
            path = EditorGUILayout.TextField(path);
            if (EditorGUI.EndChangeCheck())
            {
                EditorPrefs.SetString(key_path, path);
            }
            
            if (GUILayout.Button("Browse", GUILayout.Width(100)))
            {
                SelectServerFile();
            }
            
            GUILayout.EndHorizontal();

            GUILayout.BeginHorizontal();
            EditorGUI.BeginChangeCheck();
            ip = EditorGUILayout.TextField(new GUIContent("ip"), ip, GUILayout.ExpandWidth(true));
            if (EditorGUI.EndChangeCheck())
            {
                EditorPrefs.SetString(key_ip, ip);
            }
            
            EditorGUI.BeginChangeCheck();
            port = EditorGUILayout.IntField(new GUIContent("port"), port, GUILayout.ExpandWidth(true));
            if (EditorGUI.EndChangeCheck())
            {
                EditorPrefs.SetInt(key_port, port);
            }
            
            GUILayout.EndHorizontal();

            GUILayout.Space(10);
            if (GUILayout.Button("Start Server"))
            {
                EditorApplication.delayCall += StartServer;
            }
            
            GUILayout.EndVertical();
        }

        private void SelectServerFile()
        {
            string p;
            if (File.Exists(path))
            {
                p = Path.GetDirectoryName(path);
            }
            else
            {
                p = Environment.CurrentDirectory;
            }
            
            p = EditorUtility.OpenFilePanel("Select server.exe", p, "exe");
            if (string.IsNullOrEmpty(p))
            {
                return;
            }

            path = p;
            EditorPrefs.SetString(key_path, path);
        }
        
        private void StartServer()
        {
            if (!File.Exists(path))
            {
                throw new FileNotFoundException(path);
            }
            
            var directory = Path.GetDirectoryName(path);
            ProcessHelper.Run(path, $"-i {ip} -p {port}", directory, waitForExit:false);
        }
    }
}