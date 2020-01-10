using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

public class BuildAB {
	private const string EDITOR_ONLY = "EditorOnly";
	private const string BUILD_FILE = "BuildFile";
	private const string BUILD_EACH_FILE = "BuildEachFile";
	private const string BUILD_DIRECTORY = "BuildDirectory";
	private const string BUILD_EATCH_DIECTORY = "BuildEachDirectory";

	[MenuItem("Tools/Build AB")]
	private static void BuildABs() {
		Dictionary<string, AssetBundleBuild> builds = new Dictionary<string, AssetBundleBuild>();
		GetAssetBundleBuilds("Assets/Resources", builds);

		foreach (var build in builds.Values) {
			
		}
		
		BuildPipeline.BuildAssetBundles(Application.streamingAssetsPath, builds.Values.ToArray(), BuildAssetBundleOptions.ChunkBasedCompression,
			BuildTarget.StandaloneWindows64);
		
		AssetDatabase.Refresh();
	}

	private static void GetAssetBundleBuilds(string path, Dictionary<string, AssetBundleBuild> builds, string label = "", string assetBundleName = "") {
		if (File.Exists(path)) {
			string[] labels = GetAssetLabels(path);
			if (labels != null && !labels.Contains(EDITOR_ONLY)) {
				BuildFile(path, builds, assetBundleName);
			}
		}
		else {
			string[] entries = Directory.GetFileSystemEntries(path);
			foreach (var entry in entries) {
				string[] labels = GetAssetLabels(entry);
				if (labels == null || labels.Contains(EDITOR_ONLY)) {
					continue;
				}

				if (File.Exists(entry)) {
					BuildFile(entry, builds, assetBundleName);
				}
				else {
					string _label = "", _assetBundleName = assetBundleName;
					if (labels.Contains(BUILD_FILE) || labels.Contains(BUILD_EACH_FILE)) {
						_assetBundleName = "";
					}
					else if (label == BUILD_EATCH_DIECTORY || labels.Contains(BUILD_DIRECTORY)) {
						_assetBundleName = GetAssetBundleNameFromPath(entry);
					}
					else if (labels.Contains(BUILD_EATCH_DIECTORY)) {
						_assetBundleName = GetAssetBundleNameFromPath(entry);
						_label = BUILD_EATCH_DIECTORY;
					}

					GetAssetBundleBuilds(entry, builds, _label, _assetBundleName);
				}
			}
		}
	}

	private static void BuildFile(string path, Dictionary<string, AssetBundleBuild> builds, string assetBundleName = "") {
		if (string.IsNullOrEmpty(assetBundleName)) {
			assetBundleName = GetAssetBundleNameFromPath(path);
		}

		AssetBundleBuild build;
		if (builds.TryGetValue(assetBundleName, out build)) {
			ArrayUtility.Add(ref build.assetNames, path);
		}
		else {
			build = new AssetBundleBuild {
				assetBundleName = assetBundleName,
				assetNames = new [] {path},
				assetBundleVariant = "unity3d"
			};
		}

		builds[assetBundleName] = build;
	}

	private static string[] GetAssetLabels(string path) {
		var obj = AssetDatabase.LoadMainAssetAtPath(path);
		return obj != null ? AssetDatabase.GetLabels(obj) : null;
	}

	//private static readonly Regex regex = new Regex(@"(?<=Resources/).+(?=[\.|])");
	private static string GetAssetBundleNameFromPath(string path) {
		return path.Replace('\\', '/').Replace("Assets/Resources/", "").Split('.')[0];
	}
}
