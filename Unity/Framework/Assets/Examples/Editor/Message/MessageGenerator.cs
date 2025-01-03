using System.Text;
using UnityEditor;
using System.IO;

namespace Examples.Editor
{
    public class MessageGenerator
    {
        private const string TemplatePath = "Assets/Examples/Editor/Message/MessageTypeGeneratorTemplate.txt";
        private const string GeneratePath = "Assets/Examples/Runtime/Net/MessageHelper/MessageTypeHelper.Generated.cs";
        
        [MenuItem("Tools/Generate/Message")]
        private static void Generate()
        {
            MessageTypeHelper.RuntimeInit();
            
            var typeCodes = MessageTypeHelper.typeCodes;
            var sb1 = new StringBuilder(10240);
            sb1.AppendFormat("typeCodes = new Dictionary<Type, ushort>({0});\r\n", typeCodes.Count);
            foreach (var typeCode in typeCodes)
            {
                sb1.AppendFormat("\t\t\ttypeCodes.Add(typeof({0}), {1});\r\n", typeCode.Key.FullName, typeCode.Value);
            }

            var codeTypes = MessageTypeHelper.codeTypes;
            var sb2 = new StringBuilder(10240);
            sb2.AppendFormat("\t\t\tcodeTypes = new Dictionary<ushort, Type>({0});\r\n", codeTypes.Count);
            foreach (var codeType in codeTypes)
            {
                sb2.AppendFormat("\t\t\tcodeTypes.Add({0}, typeof({1}));\r\n", codeType.Key, codeType.Value.FullName);
            }

            var handlerTypes = MessageTypeHelper.handlerTypes;
            var sb3 = new StringBuilder(10240);
            sb3.AppendFormat("\t\t\thandlerTypes = new Dictionary<ushort, Type>({0});\r\n", handlerTypes.Count);
            foreach (var handlerType in handlerTypes)
            {
                sb3.AppendFormat("\t\t\thandlerTypes.Add({0}, typeof({1}));\r\n", handlerType.Key, handlerType.Value.FullName);
            }

            var content = string.Format("{0}\r\n{1}\r\n{2}", sb1, sb2, sb3);
            var template = File.ReadAllText(TemplatePath);
            
            File.WriteAllText(GeneratePath, template.Replace("{0}", content));
            AssetDatabase.Refresh();
        }
    }
}