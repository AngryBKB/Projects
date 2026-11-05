using System;
using System.IO;
using Framework.Network;
using UnityEditor;
using UnityEngine;

namespace Framework.Editor
{
    public class ServerWindow : EditorWindow
    {
        private readonly ServerBuild serverBuild = new ServerBuild();
        private readonly ServerRun serverRun = new ServerRun();

        [MenuItem("Tools/Server/Server Window", priority = 10)]
        public static void Open()
        {
            var window = GetWindow<ServerWindow>();
            window.titleContent = new GUIContent("Server Window");
            window.minSize = new Vector2(430, 250);

            window.Show();
        }

        private void OnFocus()
        {
            serverBuild.OnFocus();
            serverRun.OnFocus();
        }

        private void OnGUI()
        {
            serverBuild.OnGUI();
            GUILayout.Space(25);
            serverRun.OnGUI();
        }

        private class ServerBuild
        {
            private string file;
            
            private const string default_file = "E:/Projects/Projects/VS/Server/Server/Server.csproj";
            private const string key_file = "server_file";
            
            public void OnFocus()
            {
                if (string.IsNullOrEmpty(file))
                {
                    file = EditorPrefs.GetString(key_file, default_file);
                }
            }
            
            public void OnGUI()
            {
                GUILayout.BeginVertical();
            
                GUILayout.BeginHorizontal();

                EditorGUILayout.LabelField(new GUIContent("Folder"), GUILayout.Width(40));
                EditorGUI.BeginChangeCheck();
                file = EditorGUILayout.TextField(file);
                if (EditorGUI.EndChangeCheck())
                {
                    EditorPrefs.SetString(key_file, file);
                }
            
                if (GUILayout.Button("Browse", GUILayout.Width(100)))
                {
                    SelectServerFolder();
                }
            
                GUILayout.EndHorizontal();

                GUILayout.Space(10);
                if (GUILayout.Button("Build Server"))
                {
                    EditorApplication.delayCall += BuildServer;
                }
            
                GUILayout.EndVertical();
            }
            
            private void SelectServerFolder()
            {
                string directory;
                if (File.Exists(file))
                {
                    directory = Path.GetDirectoryName(file);
                }
                else
                {
                    directory = Environment.CurrentDirectory;
                }
            
                var selectFile = EditorUtility.OpenFilePanel("Select server", directory, "csproj");
                if (string.IsNullOrEmpty(selectFile))
                {
                    return;
                }

                file = selectFile;
                EditorPrefs.SetString(key_file, file);
            }
            
            private void BuildServer()
            {
                if (!File.Exists(file))
                {
                    throw new FileNotFoundException(file);
                }
            
                ProcessHelper.Run("dotnet", $"build {file}", useShell:false, waitForExit:false);
            }
        }
        
        private class ServerRun
        {
            private string file;
            private string ip;
            private int port;
            private NetworkProtocol protocol;

            private const string default_file = "E:/Projects/Projects/VS/Server/Server/bin/Debug/net5.0/Server.exe";
            private const string default_ip = "127.0.0.1";
            private const int default_port = 7788;
            private const NetworkProtocol default_protocol = NetworkProtocol.Tcp;

            private const string key_file = "server_file";
            private const string key_ip = "server_ip";
            private const string key_port = "server_port";
            private const string key_protocol = "server_protocol";
            
            public void OnFocus()
            {
                if (string.IsNullOrEmpty(file))
                {
                    file = EditorPrefs.GetString(key_file, default_file);
                }
            
                if (string.IsNullOrEmpty(ip))
                {
                    ip = EditorPrefs.GetString(key_ip, default_ip);
                }

                if (port <= 0)
                {
                    port = EditorPrefs.GetInt(key_port, default_port);
                }

                if (protocol <= 0)
                {
                    protocol = (NetworkProtocol)EditorPrefs.GetInt(key_protocol, (int)default_protocol);
                }
            }

            public void OnGUI()
            {
                GUILayout.BeginVertical();
            
                GUILayout.BeginHorizontal();

                EditorGUILayout.LabelField(new GUIContent("File"), GUILayout.Width(40));
                EditorGUI.BeginChangeCheck();
                file = EditorGUILayout.TextField(file);
                if (EditorGUI.EndChangeCheck())
                {
                    EditorPrefs.SetString(key_file, file);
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
                
                EditorGUI.BeginChangeCheck();
                protocol = (NetworkProtocol)EditorGUILayout.EnumPopup(new GUIContent("protocol"), protocol, GUILayout.ExpandWidth(true));
                if (EditorGUI.EndChangeCheck())
                {
                    EditorPrefs.SetInt(key_protocol, (int)protocol);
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
                string directory;
                if (File.Exists(file))
                {
                    directory = Path.GetDirectoryName(file);
                }
                else
                {
                    directory = Environment.CurrentDirectory;
                }
            
                var selectFile = EditorUtility.OpenFilePanel("Select server.exe", directory, "exe");
                if (string.IsNullOrEmpty(selectFile))
                {
                    return;
                }

                file = selectFile;
                EditorPrefs.SetString(key_file, file);
            }
        
            private void StartServer()
            {
                if (!File.Exists(file))
                {
                    throw new FileNotFoundException(file);
                }
            
                var directory = Path.GetDirectoryName(file);
                ProcessHelper.Run(file, $"-i {ip} -p {port} -r {protocol}", directory, waitForExit:false);
            }
        }
    }
}