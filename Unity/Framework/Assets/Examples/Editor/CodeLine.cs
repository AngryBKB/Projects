using System.IO;
using UnityEditor;
using UnityEngine;

namespace Examples.Editor
{
    public class CodeLine
    {
        private const string assetsPath = "Assets";

        [MenuItem("Tools/统计代码行数")]
        private static void Calc()
        {
            if (!Directory.Exists(assetsPath))
            {
                return;
            }

            var fileName = Directory.GetFiles(assetsPath, "*.cs", SearchOption.AllDirectories);
            var totalLine = 0;
            foreach (var file in fileName)
            {
                if (!file.Contains("Framework") && !file.Contains("Examples"))
                {
                    continue;
                }
                
                var line = 0;
                var sr = new StreamReader(file);
                while (sr.ReadLine() != null)
                {
                    line += 1;
                }

                //Debug.LogError($"{file}:{line}");
                totalLine += line;
            }
            
            Debug.LogError($"total:{totalLine}");
        }
    }
}