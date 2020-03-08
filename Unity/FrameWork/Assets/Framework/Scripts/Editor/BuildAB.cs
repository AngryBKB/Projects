// using System.Collections.Generic;
// using System.IO;
// using System.Linq;
// using System.Text;
// using Framework.Core;
// using UnityEditor;
//
// namespace Framework.Editor {
// 	public class BuildAB {
// 		private const string EDITOR_ONLY = "EditorOnly";
// 		private const string BUILD_FILE = "BuildFile";
// 		private const string BUILD_EACH_FILE = "BuildEachFile";
// 		private const string BUILD_DIRECTORY = "BuildDirectory";
// 		private const string BUILD_EATCH_DIRECTORY = "BuildEachDirectory";
//
// 		[MenuItem("Tools/Build AB")]
// 		private static void BuildABs() {
// 			Dictionary<string, AssetBundleBuild> builds = new Dictionary<string, AssetBundleBuild>();
// 			GetAssetBundleBuilds(PathUtility.EditorResourcePath, builds);
//
// 			StringBuilder builder = new StringBuilder();
// 			foreach (var build in builds.Values) {
// 				foreach (var asset in build.assetNames) {
// 					builder.AppendLine(asset + "\t\t\t" + GetRelativePathResources(asset).Split('.')[0] + "\t\t\t" + build.assetBundleName + "." + build.assetBundleVariant);
// 				}
// 			}
// 		
// 			File.WriteAllText(PathUtility.EditorAssetBundlePath + "/recorder.txt", builder.ToString());
// 		
// 			BuildPipeline.BuildAssetBundles(PathUtility.EditorAssetBundlePath, builds.Values.ToArray(), BuildAssetBundleOptions.ChunkBasedCompression,
// 				BuildTarget.StandaloneWindows64);
// 		
// 			AssetDatabase.Refresh();
// 		}
//
// 		private static void GetAssetBundleBuilds(string path, Dictionary<string, AssetBundleBuild> builds, string label = "", string assetBundleName = "") {
// 			if (File.Exists(path)) {
// 				var obj = AssetDatabase.LoadMainAssetAtPath(path);
// 				if (obj != null && !AssetDatabase.GetLabels(obj).Contains(EDITOR_ONLY)) {
// 					BuildFile(path, builds, assetBundleName);
// 				}
// 			
// 				return;
// 			}
// 		
// 			var entries = Directory.GetFileSystemEntries(path);
// 			for (int i = 0; i < entries.Length; i++) {
// 				string entry = entries[i].Replace('\\', '/');
// 				var obj = AssetDatabase.LoadMainAssetAtPath(entry);
// 				if (obj == null) {
// 					continue;
// 				}
// 			
// 				var labels = AssetDatabase.GetLabels(obj);
// 				if (labels.Contains(EDITOR_ONLY)) {
// 					continue;
// 				}
// 			
// 				if (File.Exists(entry)) {
// 					BuildFile(entry, builds, assetBundleName);
// 				}
// 				else {
// 					string _label = "", _assetBundleName = assetBundleName;
// 					if (labels.Contains(BUILD_FILE) || labels.Contains(BUILD_EACH_FILE)) {
// 						_assetBundleName = "";
// 					}
// 					else if (label == BUILD_EATCH_DIRECTORY || labels.Contains(BUILD_DIRECTORY)) {
// 						_assetBundleName = PathUtility.EditorGetAssetBundleName(entry, false);
// 					}
// 					else if (labels.Contains(BUILD_EATCH_DIRECTORY)) {
// 						_assetBundleName = PathUtility.EditorGetAssetBundleName(entry, false);
// 						_label = BUILD_EATCH_DIRECTORY;
// 					}
//
// 					GetAssetBundleBuilds(entry, builds, _label, _assetBundleName);
// 				}
// 			}
// 		}
//
// 		private static void BuildFile(string path, Dictionary<string, AssetBundleBuild> builds, string assetBundleName = "") {
// 			if (string.IsNullOrEmpty(assetBundleName)) {
// 				assetBundleName = PathUtility.EditorGetAssetBundleName(path);
// 			}
//
// 			if (builds.TryGetValue(assetBundleName, out var build)) {
// 				ArrayUtility.Add(ref build.assetNames, path);
// 			}
// 			else {
// 				build = new AssetBundleBuild {
// 					assetBundleName = assetBundleName,
// 					assetNames = new [] {path},
// 					assetBundleVariant = "unity3d"
// 				};
// 			}
//
// 			builds[assetBundleName] = build;
// 		}
//
// 		//private static readonly Regex regex = new Regex(@"(?<=Resources/).+(?=[\.|])");
// 		private static string GetAssetBundleNameFromPath(string path) {
// 			string relativePath = GetRelativePathResources(path);
// 			return relativePath.Split('.')[0].ToLower();
// 		}
// 	
// 		private static string GetRelativePathResources(string path) {
// 			return path.Replace('\\', '/').Replace("Assets/Resources/", "");
// 		}
// 	}
// }
