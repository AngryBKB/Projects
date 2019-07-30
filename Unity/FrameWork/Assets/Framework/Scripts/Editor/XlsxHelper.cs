using System.Diagnostics;
using System.IO;
//using Spire.Xls;
using UnityEditor;
using UnityEditor.VersionControl;
using UnityEngine;
using Debug = UnityEngine.Debug;

public class XlsxHelper {
	private const string ExeName = "../../VS/ParseXlsxs/ParseXlsxs/bin/Release/ParseXlsxs.exe";
	private const string ConfigXlsxPath = "Assets/ConfigXlsxs/Config.xlsx";
	private const string ConfigBytesPath = "Assets/Resources/ConfigBytes/Config.bytes";

	[MenuItem("Tools/Parse Xlsx")]
	private static void ParseXlsx() {
		FileInfo exeFileInfo = new FileInfo(ExeName);
		FileInfo configXlsxFileInfo = new FileInfo(ConfigXlsxPath);
		FileInfo configBytesFileInfo = new FileInfo(ConfigBytesPath);
		
		Process process = CreateProcess(exeFileInfo.FullName, configXlsxFileInfo.FullName + " " + configBytesFileInfo.FullName);
		process.Start();
	}

	private static Process CreateProcess(string fileName, string arguments) {
		Process process = new Process {
			StartInfo = {
				FileName = fileName,
				Arguments = arguments,
				CreateNoWindow = true
			}
		};

		return process;
	}

	[MenuItem("Assets/Parse Xlsx", priority = 10000)]
	private static void ParseXlsx2() {
		EditorApplication.ExecuteMenuItem("Tools/Parse Xlsx");
	}
}
