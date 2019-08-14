using System.Diagnostics;
using System.IO;
using OfficeOpenXml;
using UnityEditor;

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
		process.WaitForExit();
		Log.Debug("Parse xlsx success!");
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

	[MenuItem("Tools/TestXlsx")]
	public static void TestXlsx() {
		ExcelPackage excelPackage = new ExcelPackage(new FileInfo(ConfigXlsxPath));
		var workbook = excelPackage.Workbook;
		var worksheets = workbook.Worksheets;
		foreach (var worksheet in worksheets) {
			var rows = worksheet.Dimension.End.Row;
			var cols = worksheet.Dimension.End.Column;
			
			for (int i = worksheet.Dimension.Start.Row; i < rows; i++) {
				for (int j = worksheet.Dimension.Start.Column; j < cols; j++)
					Log.Debug(worksheet.Cells[i, j].Value);
			}
		}
		
		excelPackage.Dispose();
	}
}
