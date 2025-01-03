using System.Text;
using UnityEditor;
using System.IO;
using Examples.Lockstep;

namespace Examples.Editor
{
    public class CommandGenerator
    {
        private const string TemplatePath = "Assets/Examples/Editor/Command/CommandTypeGeneratorTemplate.txt";
        private const string GeneratePath = "Assets/Examples/Runtime/Sync/Lockstep/Command/CommandTypeHelper.Generated.cs";
        
        [MenuItem("Tools/Generate/Command")]
        private static void Generate()
        {
            CommandTypeHelper.RuntimeInit();
            
            var typeCodes = CommandTypeHelper.typeCodes;
            var sb1 = new StringBuilder(10240);
            sb1.AppendFormat("typeCodes = new Dictionary<Type, ushort>({0});\r\n", typeCodes.Count);
            foreach (var typeCode in typeCodes)
            {
                sb1.AppendFormat("\t\t\ttypeCodes.Add(typeof({0}), {1});\r\n", typeCode.Key.FullName, typeCode.Value);
            }

            var codeTypes = CommandTypeHelper.codeTypes;
            var sb2 = new StringBuilder(10240);
            sb2.AppendFormat("\t\t\tcodeTypes = new Dictionary<ushort, Type>({0});\r\n", codeTypes.Count);
            foreach (var codeType in codeTypes)
            {
                sb2.AppendFormat("\t\t\tcodeTypes.Add({0}, typeof({1}));\r\n", codeType.Key, codeType.Value.FullName);
            }

            var content = string.Format("{0}\r\n{1}", sb1, sb2);
            var template = File.ReadAllText(TemplatePath);
            
            File.WriteAllText(GeneratePath, template.Replace("{0}", content));
            AssetDatabase.Refresh();
        }
    }
}