using System;
using System.IO;
using Framework.Core;
using UnityEditor;

namespace Framework.Editor
{
    public class Server
    {
        private const string path = "../../VS/Server/Server/bin/Debug/net5.0/Server.exe";
        
        [MenuItem("Server/Start")]
        public static void StartServer()
        {
            var file = PathUtility.Combine(Environment.CurrentDirectory, path);
            var directory = Path.GetDirectoryName(file);
            ProcessHelper.Run(file, "abd", directory:directory);
        }
    }
}