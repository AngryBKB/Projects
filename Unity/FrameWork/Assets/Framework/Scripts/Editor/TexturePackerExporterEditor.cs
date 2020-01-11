using System.IO;
using UnityEditor;

namespace Framework.Editor {
    public class TexturePackerExporterEditor {
        [MenuItem("Assets/TexturePacker/Exporter", validate = true)]
        private static bool ExporterValid() {
            var guids = Selection.assetGUIDs;
            return guids != null && guids.Length == 1;
        }
    
        [MenuItem("Assets/TexturePacker/Exporter")]
        private static void Exporter() {
            string assetPath = AssetDatabase.GUIDToAssetPath(Selection.assetGUIDs[0]);
            DirectoryInfo exporterDirectoryInfo = File.Exists(assetPath) ? new FileInfo(assetPath).Directory : new DirectoryInfo(assetPath);

            string spritesPath = Path.Combine(exporterDirectoryInfo.FullName, "..Sprites");
            string outputPath = Path.Combine(exporterDirectoryInfo.FullName, exporterDirectoryInfo.Name);
        
            ProcessHelper.RunWithCmd("TexturePacker",
                $"--format unity-texture2d --force-squared --sheet {outputPath}.png --data {outputPath}.tpsheet {spritesPath}");
            AssetDatabase.Refresh();
        }
    }
}