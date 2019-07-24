using System;
using System.IO;
using Spire.Xls;
using UnityEngine;

public class XlsxHelper {
//	private const string configXlsxPath = @"..\..\Config.xlsx";
//	private const string configBytesPath = @"..\..\..\..\..\Unity\FrameWork\Assets\Framework\Resources\ConfigBytes\Config.bytes";
	
	public static void ParseXlsx(string configXlsxPath, string configBytesPath) {
		Workbook workbook = new Workbook();
		workbook.LoadFromFile(configXlsxPath);

		BinaryBuffer buffer = new BinaryBuffer(8);

		int sheetCount = 0;
		int sheetPos = buffer.Position;
		buffer.Position += sizeof(int);

		const string nameSpacePre = "";
		foreach (var worksheet in workbook.Worksheets) {
			if (worksheet.Name.StartsWith("--")) {
				continue;
			}

			sheetCount++;
			
			for (int i = worksheet.Rows.Length - 1; i >= 0; i--) {
				if (worksheet.Rows[i].IsBlank) {
					worksheet.DeleteRow(i);
				}
			}

			for (int i = worksheet.Columns.Length - 1; i >= 0; i--) {
				if (worksheet.Columns[i].IsBlank) {
					worksheet.DeleteColumn(i);
				}
			}

			string[] types = new string[worksheet.Columns.Length];
			for (int j = 0; j < worksheet.Columns.Length; j++) {
				types[j] = worksheet.Rows[0].Columns[j].Value;
			}
			
			int currentPos = buffer.Position;
			buffer.Position += sizeof(int) * 2;
			buffer.Write(string.IsNullOrEmpty(nameSpacePre) ? worksheet.Name : nameSpacePre + "." + worksheet.Name);
			int nowPos = buffer.Position;
			buffer.Position = currentPos;
			buffer.Write(nowPos);
			int nextPos = buffer.Position;
			buffer.Position = nowPos;

			int rowCount = worksheet.Rows.Length - 2;
			buffer.Write(rowCount);

			currentPos = buffer.Position;
			buffer.Position += rowCount * sizeof(int) * 2;
			
			for (int i = 2; i < worksheet.Rows.Length; i++) {
				nowPos = buffer.Position;
				buffer.Position = currentPos + (i - 2) * sizeof(int) * 2;
				buffer.Write(int.Parse(worksheet.Rows[i].Columns[0].Value));
				buffer.Write(nowPos);
				buffer.Position = nowPos;
				
				for (int j = 1; j < worksheet.Columns.Length; j++) {
					string value = worksheet.Rows[i].Columns[j].Value;
					bool isValid = !string.IsNullOrEmpty(value);
					switch (types[j]) {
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
						case "int[]": {
							int[] res = null;
							if (isValid) {
								res = Array.ConvertAll(value.Split('+'), int.Parse);
							}
							
							buffer.Write(res);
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
						case "float[]": {
							float[] res = null;
							if (isValid) {
								res = Array.ConvertAll(value.Split('+'), float.Parse);
							}
							
							buffer.Write(res);
						}
							break;
						case "double":
							buffer.Write(isValid ? double.Parse(value) : default);
							break;
						case "string":
						case "enum":
							buffer.Write(isValid ? value : default);
							break;
						case "string[]": {
							string[] res = null;
							if (isValid) {
								res = value.Split('+');
							}
							
							buffer.Write(res);
						}
							break;
						case "vector2": {
							Vector2 vec2 = new Vector2();
							if (isValid) {
								float[] floats = Array.ConvertAll(value.Split('+'), float.Parse);
								if (floats.Length == 1) {
									vec2.x = floats[0];
								}
								else if (floats.Length >= 2) {
									vec2.x = floats[0];
									vec2.y = floats[1];
								}
							}
							
							buffer.Write(vec2);
						}
							break;
						case "vector3": {
							Vector3 vec3 = new Vector3();
							if (isValid) {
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
							}

							buffer.Write(vec3);
						}
							break;
						default:
							Console.WriteLine("[Parse Xlsx] " + workbook.FileName + "-" + j + "-" + types[j]);
							break;
					}
				}
			}
			
			nowPos = buffer.Position;
			buffer.Position = nextPos;
			buffer.Write(nowPos);
			buffer.Position = nowPos;
		}

		buffer.Position = sheetPos;
		buffer.Write(sheetCount);
		
		workbook.Dispose();
		FileStream stream = new FileStream(configBytesPath, FileMode.Create, FileAccess.ReadWrite, FileShare.ReadWrite);
		stream.Write(buffer.Buffer, 0, buffer.Count);
		stream.Close();
	}
}
