using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using OfficeOpenXml;
using UnityEditor;
using UnityEngine;

public class XlsxHelper {
	[MenuItem("Tools/Xlsx/Parse Xlsx")]
	private static void ParseXlsx() {
		FileInfo[] fileInfos = new DirectoryInfo(PathHelper.Editor_ConfigExcelsPath).GetFiles("*.xlsx", SearchOption.AllDirectories);

		//HashSet<string> recorder = new HashSet<string>();
		Dictionary<string, BinaryBuffer> recorder = new Dictionary<string, BinaryBuffer>();
		foreach (var fileInfo in fileInfos) {
			DoParseXlsx(fileInfo, recorder);
		}

		foreach (var record in recorder) {
			IOHelper.WriteAllBytes(Path.Combine(PathHelper.Editor_ConfigBytesPath, record.Key + ".bytes"), record.Value.buffer, record.Value.count);
		}

		//RemoveUnusedConfigBytes("Assets/Resources/ConfigBytes", "Assets/Resources/ConfigBytes", recorder);
		
		WriteConfigRecorder(recorder.Keys.ToArray());
		
		Log.Debug("Parse Xlsx Success!");
		AssetDatabase.Refresh();
	}

	private static void DoParseXlsx(FileInfo fileInfo, Dictionary<string, BinaryBuffer> recorder) {
		ExcelPackage excelPackage = new ExcelPackage(fileInfo);
		var worksheets = excelPackage.Workbook.Worksheets;
		foreach (var worksheet in worksheets) {
			if (worksheet.Dimension == null) {
				continue;
			}

			string worksheetname = worksheet.Name;
			if (worksheetname.StartsWith("--") || worksheetname.StartsWith("//")) {
				continue;
			}

			if (recorder.ContainsKey(worksheetname)) {
				Log.Warning($"[XlsxHelper:DoParseXlsx] already exist same sheet({worksheetname}) in excels");
				continue;
			}
			
//			if (!recorder.Add(worksheetname)) {
//				Log.Warning($"[XlsxHelper:DoParseXlsx] already exist same sheet({worksheetname}) in excels");
//				continue;
//			}
			
			var rows = worksheet.Dimension.End.Row;
			var cols = worksheet.Dimension.End.Column;

			string[] types = new string[cols - 1];
			for (int j = 2; j <= cols; j++) {
				types[j - 2] = worksheet.Cells[1, j].Value.ToString().ToLower();
			}

			BinaryBuffer buffer = new BinaryBuffer();

			int count = rows - 2;
			buffer.Write(count);
			int pos = buffer.Position;
			buffer.Position += sizeof(int) * count * 2;
			
			for (int i = 3; i <= rows; i++) {
				int currentPos = buffer.Position;
				buffer.Position = pos + (i - 3) * sizeof(int) * 2;
				buffer.Write(int.Parse(worksheet.Cells[i, 1].Value.ToString()));
				buffer.Write(currentPos);
				buffer.Position = currentPos;
				
				for (int j = 2; j <= cols; j++) {
					string value = worksheet.Cells[i, j].Value.ToString();
					if (!WriteData(buffer, types[j - 2], value)) {
						excelPackage.Dispose();
						throw new Exception("[XlsxHelper:DoParseXlsx] parse excel failed: " + worksheetname + "-" + j + "-" + types[j - 2]);
					}
				}
			}
			
			//IOHelper.WriteAllBytes(Path.Combine(PathHelper.Editor_ConfigBytesPath, worksheetname + ".bytes"), buffer.buffer, buffer.count);
			recorder.Add(worksheetname, buffer);
		}
		
		excelPackage.Dispose();
	}

	private static bool WriteData(BinaryBuffer buffer, string type, string value) {
		try {
			bool isValid = !string.IsNullOrEmpty(value);
			switch (type) {
				case "byte":
					buffer.Write(isValid ? byte.Parse(value) : default);
					break;
				case "sbyte":
					buffer.Write(isValid ? sbyte.Parse(value) : default);
					break;
				case "bool":
					if (isValid) {
						if (bool.TryParse(value, out var res)) {
							buffer.Write(res);
						}
						else if (int.TryParse(value, out var num)) {
							buffer.Write(num != 0);
						}
					}
					else {
						buffer.Write(false);
					}
					break;
				case "char":
					buffer.Write(isValid ? char.Parse(value) : default);
					break;
				case "short":
					buffer.Write(isValid ? short.Parse(value) : default);
					break;
				case "ushort":
					buffer.Write(isValid ? ushort.Parse(value) : default);
					break;
				case "int":
					buffer.Write(isValid ? int.Parse(value) : default);
					break;
				case "int[]":
					if (isValid) {
						int[] res = Array.ConvertAll(value.Split('+'), int.Parse);
						buffer.Write(res);
					}
					else {
						buffer.Write((int[])null);
					}
					break;
				case "uint":
					buffer.Write(isValid ? uint.Parse(value) : default);
					break;
				case "long":
					buffer.Write(isValid ? long.Parse(value) : default);
					break;
				case "ulong":
					buffer.Write(isValid ? ulong.Parse(value) : default);
					break;
				case "float":
					buffer.Write(isValid ? float.Parse(value) : default);
					break;
				case "float[]": 
					if (isValid) {
						float[] res = Array.ConvertAll(value.Split('+'), float.Parse);
						buffer.Write(res);
					}
					else {
						buffer.Write((float[])null);
					}
					break;
				case "double":
					buffer.Write(isValid ? double.Parse(value) : default);
					break;
				case "string":
				case "enum":
					buffer.Write(isValid ? value : default);
					break;
				case "string[]": 
					if (isValid) {
						string[] res = value.Split('+');
						buffer.Write(res);
					}
					else {
						buffer.Write((string[])null);	
					}
					break;
				case "vector2":
					if (isValid) {
						Vector2 vec2 = Vector2.zero;
						float[] floats = Array.ConvertAll(value.Split('+'), float.Parse);
						if (floats.Length == 1) {
							vec2.x = floats[0];
						}
						else if (floats.Length >= 2) {
							vec2.x = floats[0];
							vec2.y = floats[1];
						}

						buffer.Write(vec2);
					}
					else {
						buffer.Write(Vector2.zero);
					}
					break;
				case "vector3":
					if (isValid) {
						Vector3 vec3 = Vector3.zero;
						float[] floats = Array.ConvertAll(value.Split('+'), float.Parse);
						if (floats.Length == 1) {
							vec3.x = floats[0];
						}
						else if (floats.Length == 2) {
							vec3.x = floats[0];
							vec3.y = floats[1];
						}
						else if (floats.Length >= 3) {
							vec3.x = floats[0];
							vec3.y = floats[1];
							vec3.z = floats[2];
						}

						buffer.Write(vec3);
					}
					else {
						buffer.Write(Vector3.zero);
					}
					break;
				default:
					return false;
			}

			return true;
		}
		catch {
			return false;
		}
	}

	public static void ClearAllConfigBytes(string path) {
		foreach (string entry in Directory.GetFileSystemEntries(path))
		{
			if (File.Exists(entry))
			{
				FileInfo fileInfo = new FileInfo(entry) {Attributes = FileAttributes.Normal};
				File.Delete(entry);
			}
			else
			{
				DirectoryInfo directoryInfo = new DirectoryInfo(entry);
				if (directoryInfo.GetFiles().Length != 0)
				{
					ClearAllConfigBytes(directoryInfo.FullName);////递归删除子文件夹
				}
				
				Directory.Delete(entry);
			}
		}
	}
	
	private static void RemoveUnusedConfigBytes(string path, Dictionary<string, BinaryBuffer> recorder) {
		FileInfo[] files = new DirectoryInfo(path).GetFiles("*", SearchOption.AllDirectories);
		foreach (var file in files) {
			string configname = file.Name.Replace(file.Extension, "");
			if (!recorder.ContainsKey(configname)) {
				file.Delete();
			}
		}
	}

	private static void RemoveUnusedConfigBytes(string currentPath, string basePath, Dictionary<string, BinaryBuffer> recorder) {
		string[] directories = Directory.GetDirectories(currentPath, "*", SearchOption.TopDirectoryOnly);
		foreach (var directory in directories) {
			RemoveUnusedConfigBytes(directory, basePath, recorder);
		}
        
		string[] files = Directory.GetFiles(currentPath, "*", SearchOption.TopDirectoryOnly);
		foreach (var file in files) {
			string configname = file.Replace('\\', '/').Substring(basePath.Length + 1)
				.Replace(".bytes", "");
			if (!recorder.ContainsKey(configname)) {
				File.Delete(file);
			}
		}
		
		IOHelper.DeleteDirectoryIfEmpty(currentPath);
	}

	private static void WriteConfigRecorder(string[] recorder) {
		BinaryBuffer buffer = new BinaryBuffer();
		foreach (var config in recorder) {
			buffer.Write(config);
		}
		
		IOHelper.WriteAllBytes(PathHelper.Editor_ConfigRecorderPath, buffer.buffer, buffer.count);
	}
}
