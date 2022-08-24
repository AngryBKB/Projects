// using System.IO;
// using UnityEditor;
//
// namespace Framework.Editor
// {
//     public class TexturePackerExportEditor
//     {
//         [MenuItem("Assets/TexturePacker/Export", validate = true)]
//         private static bool ExporterValid()
//         {
//             var guids = Selection.assetGUIDs;
//             return guids != null && guids.Length == 1;
//         }
//
//         [MenuItem("Assets/TexturePacker/Export")]
//         private static void Export()
//         {
//             var assetPath = AssetDatabase.GUIDToAssetPath(Selection.assetGUIDs[0]);
//             var exportInfo = File.Exists(assetPath) ? new FileInfo(assetPath).Directory : new DirectoryInfo(assetPath);
//             if (exportInfo == null)
//             {
//                 return;
//             }
//
//             var spritesPath = Path.Combine(exportInfo.FullName, "..Sprites");
//             if (!Directory.Exists(spritesPath))
//             {
//                 return;
//             }
//
//             var outputPath = Path.Combine(exportInfo.FullName, exportInfo.Name);
//
//             ProcessHelper.RunWithCmd("TexturePacker", $"--format unity-texture2d --force-squared --sheet {outputPath}.png --data {outputPath}.tpsheet {spritesPath}");
//             AssetDatabase.Refresh();
//         }
//     }
// }