using System.Diagnostics;
using System.IO;
//using Spire.Xls;
using UnityEditor;
using UnityEditor.VersionControl;
using UnityEngine;
using Debug = UnityEngine.Debug;

public class EditorScript {
	private const string ExeName = "../../VS/ParseXlsxs/ParseXlsxs/bin/Release/ParseXlsxs.exe";
	private const string ConfigXlsxPath = "Assets/Framework/ConfigXlsxs/Config.xlsx";
	private const string ConfigBytesPath = "Assets/Framework/Resources/ConfigBytes/Config.bytes";
	
//	[MenuItem("Tools/1.ParseXlsx")]
//	private static void ParseXlsx() {
//		Workbook workbook = new Workbook();
//		workbook.LoadFromFile(ConfigXlsxPath);
//
//		BinaryBuffer buffer = new BinaryBuffer();
//		
//		int sheetCount = workbook.Worksheets.Count;
//		buffer.Write(sheetCount);
//
//		string nameSpacePre = typeof(IConfig).Namespace;
//		foreach (var worksheet in workbook.Worksheets)
//		{
//			for (int i = worksheet.Rows.Length - 1; i >= 0; i--) {
//				if (worksheet.Rows[i].IsBlank) {
//					worksheet.DeleteRow(i);
//				}
//			}
//
//			for (int i = worksheet.Columns.Length - 1; i >= 0; i--) {
//				if (worksheet.Columns[i].IsBlank) {
//					worksheet.DeleteColumn(i);
//				}
//			}
//
//			int currentPos = buffer.Position;
//			buffer.Position += sizeof(int) * 2;
//			buffer.Write(string.IsNullOrEmpty(nameSpacePre) ? worksheet.Name : nameSpacePre + "." + worksheet.Name);
//			int nowPos = buffer.Position;
//			buffer.Position = currentPos;
//			buffer.Write(nowPos);
//			int nextPos = buffer.Position;
//
//			int rowCount = worksheet.Rows.Length;
//			buffer.Write(rowCount);
//
//			buffer.Position += rowCount * sizeof(int) * 2;
//
//			string[] types = new string[worksheet.Columns.Length];
//			for (int j = 0; j < worksheet.Columns.Length; j++) {
//				types[j] = worksheet.Rows[0].Columns[j].Value;
//			}
//			
//			currentPos = buffer.Position;
//			for (int i = 2; i < worksheet.Rows.Length; i++) {
//				nowPos = buffer.Position;
//				buffer.Position = currentPos + (i - 2) * sizeof(int) * 2;
//				buffer.Write(int.Parse(worksheet.Rows[i].Columns[0].Value));
//				buffer.Write(nowPos);
//				buffer.Position = nowPos;
//				
//				for (int j = 0; j < worksheet.Columns.Length; j++) {
//					string value = worksheet.Rows[i].Columns[j].Value;
//					bool isValid = !string.IsNullOrEmpty(value);
//					switch (types[j]) {
//						case "byte":
//							buffer.Write(isValid ? byte.Parse(value) : default(byte));
//							break;
//						case "sbyte":
//							buffer.Write(isValid ? sbyte.Parse(value) : default(sbyte));
//							break;
//						case "bool":
//							buffer.Write(isValid && bool.Parse(value));
//							break;
//						case "char":
//							buffer.Write(isValid ? char.Parse(value) : default(char));
//							break;
//						case "short":
//							buffer.Write(isValid ? short.Parse(value) : default(short));
//							break;
//						case "ushort":
//							buffer.Write(isValid ? ushort.Parse(value) : default(ushort));
//							break;
//						case "int":
//							buffer.Write(isValid ? int.Parse(value) : default(int));
//							break;
//						case "uint":
//							buffer.Write(isValid ? uint.Parse(value) : default(uint));
//							break;
//						case "long":
//							buffer.Write(isValid ? long.Parse(value) : default(long));
//							break;
//						case "ulong":
//							buffer.Write(isValid ? ulong.Parse(value) : default(ulong));
//							break;
//						case "float":
//							buffer.Write(isValid ? float.Parse(value) : default(float));
//							break;
//						case "double":
//							buffer.Write(isValid ? double.Parse(value) : default(double));
//							break;
//						case "string":
//							buffer.Write(isValid ? value : default(string));
//							break;
//						default:
//							Debug.LogError("[Parse Xlsx] " + workbook.FileName + "-" + j + "-" + types[j]);
//							break;
//					}
//				}
//
//				nowPos = buffer.Position;
//				buffer.Position = nextPos;
//				buffer.Write(nowPos);
//				buffer.Position = nowPos;
//			}
//		}
//		
//		FileStream stream = new FileStream(ConfigBytesPath, FileMode.Create, FileAccess.ReadWrite, FileShare.ReadWrite);
//		stream.Write(buffer.Buffer, 0, buffer.Count);
//		stream.Close();
//	}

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

	private const string AssetBundlePath = "AssetBundles";

	[MenuItem("Tools/Build AssetBundle")]
	private static void BuildAssetBundle() {
		if (!Directory.Exists(AssetBundlePath)) {
			Directory.CreateDirectory(AssetBundlePath);
		}
		
		BuildPipeline.BuildAssetBundles(AssetBundlePath, BuildAssetBundleOptions.ChunkBasedCompression,
			BuildTarget.StandaloneWindows);
	}
}
