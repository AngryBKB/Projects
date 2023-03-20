#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Platformer.Examples
{
    public static class ClacCodeLine
    {
        private const string path = "Assets";

        [MenuItem("Tools/统计代码行数")]
        private static void Clac()
        {
            if (!Directory.Exists(path))
            {
                return;
            }

            var fileName = Directory.GetFiles(path, "*.cs", SearchOption.AllDirectories);
            var totalLine = 0;
            foreach (var file in fileName)
            {
                var line = 0;
                var sr = new StreamReader(file);
                while (sr.ReadLine() != null)
                {
                    line += 1;
                }

                totalLine += line;
            }
            
            Debug.LogError($"total:{totalLine}");
        }
    }
}

#endif