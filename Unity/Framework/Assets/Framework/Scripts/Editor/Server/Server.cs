using System;
using System.IO;
using Framework.Core;
using UnityEditor;
using UnityEngine;

namespace Framework.Editor
{
    public class ServerWindow : EditorWindow
    {
        private const string path = "../../VS/Server/Server/bin/Debug/net5.0/Server.exe";

        private string ip;
        private int port = 7788;

        private const string default_ip = "127.0.0.1";
        private const int default_port = 7788;

        private const string key_ip = "server_ip";
        private const string key_port = "server_port";
        
        [MenuItem("Tools/Server/Window", priority = 10)]
        public static void OpenDebugger()
        {
            var window = GetWindow<ServerWindow>();
            window.titleContent = new GUIContent("Server Window");
            window.minSize = new Vector2(430, 250);

            window.ip = EditorPrefs.GetString(key_ip, default_ip);
            window.port = EditorPrefs.GetInt(key_port, default_port);
            
            window.Show();
        }

        private void OnGUI()
        {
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
        }

        public void StartServer()
        {
            var file = PathUtility.Combine(Environment.CurrentDirectory, path);
            var directory = Path.GetDirectoryName(file);
            ProcessHelper.Run(file, $"-i {ip} -p {port}", directory:directory);
        }
    }
}