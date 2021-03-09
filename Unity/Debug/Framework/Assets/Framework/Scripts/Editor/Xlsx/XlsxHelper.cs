using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using Framework.Core;
using JetBrains.Annotations;
using OfficeOpenXml;
using UnityEngine;

namespace Framework.Editor
{
	public class XlsxHelper
	{
		private const int INT_LENGTH = sizeof(int);

		//bool int float double string vector2 vector3
		public static void ParseXlsx()
		{
			//test
			{
				Type type = Type.GetType("Framework.Core.PanelConfig,Framework.Core");
				Debug.Log(type.IsValueType);
				return;
			}
			var fileInfos = IOUtility.GetFiles(PathUtility.EditorConfigExcelsPath, "*.xlsx");

			var recorder = new Dictionary<string, BinaryBuffer>();
			foreach (var fileInfo in fileInfos)
			{
				DoParseXlsx(fileInfo, recorder);
			}

			foreach (var record in recorder)
			{
				IOUtility.WriteAllBytes($"{PathUtility.EditorConfigBytesPath}/{record.Key}.bytes", record.Value);
			}

			WriteConfigRecorder(recorder.Keys);
		}

		private static void DoParseXlsx(string file, Dictionary<string, BinaryBuffer> recorder)
		{
			var excelPackage = new ExcelPackage(new FileInfo(file));
			var worksheets = excelPackage.Workbook.Worksheets;
			foreach (var worksheet in worksheets)
			{
				if (worksheet.Dimension == null)
				{
					continue;
				}

				var worksheetname = worksheet.Name;
				if (worksheetname.StartsWith("--") || worksheetname.StartsWith("//"))
				{
					continue;
				}

				if (recorder.ContainsKey(worksheetname))
				{
					Debug.LogWarning($"[XlsxHelper:DoParseXlsx] already exist same sheet({worksheetname}) in excels");
					continue;
				}

				var rows = worksheet.Dimension.End.Row;
				var cols = worksheet.Dimension.End.Column;

				var types = new string[cols - 1];
				for (var j = 2; j <= cols; j++)
				{
					types[j - 2] = worksheet.Cells[1, j].Value.ToString().ToLower();
				}

				var buffer = new BinaryBuffer();

				var count = rows - 3;
				buffer.Write(count);
				var pos = buffer.position;
				buffer.position += INT_LENGTH * count * 2;

				for (var i = 4; i <= rows; i++)
				{
					var currentPos = buffer.position;
					buffer.position = pos + (i - 4) * INT_LENGTH * 2;
					buffer.Write(int.Parse(worksheet.Cells[i, 1].Value.ToString()));
					buffer.Write(currentPos);
					buffer.position = currentPos;

					for (var j = 2; j <= cols; j++)
					{
						var value = worksheet.Cells[i, j].Value.ToString();
						if (!WriteData(buffer, types[j - 2], value))
						{
							excelPackage.Dispose();
							throw new Exception($"[XlsxHelper:DoParseXlsx] parse excel failed: {worksheetname}-{j}-{types[j - 2]}");
						}
					}
				}

				recorder.Add(worksheetname, buffer);
			}

			excelPackage.Dispose();
		}

		private static bool WriteData(BinaryBuffer buffer, string type, string value)
		{
			bool result;
			if (type.Contains("[]"))
			{
				result = WriteArray(buffer, type, value);
			}
			else
			{
				result = WriteBase(buffer, type, value);
			}

			return result;
		}

		private static bool WriteArray(BinaryBuffer buffer, string type, [NotNull]string value)
		{
			var result = true;
			var values = value.Split(',');
			var length = values.Length;
			buffer.Write(length);

			for (int i = 0; i < length; i++)
			{
				if (!WriteBase(buffer, type, values[i]))
				{
					result = false;
					break;
				}
			}

			return result;
		}

		private static bool WriteArrayArray(BinaryBuffer buffer, string type, [NotNull] string value)
		{
			var result = true;
			if (type.Contains("[][]"))
			{
				var values = value.Split('|');
				var length = values.Length;
				buffer.Write(length);
				
				type = type.Replace("[][]", "");
				for (int i = 0; i < length; i++)
				{
					if (!WriteArray(buffer, type, values[i]))
					{
						result = false;
						break;
					}
				}
			}
			else
			{
				result = false;
			}
			
			return result;
		}
		
		private static bool WriteArrayArrayArray(BinaryBuffer buffer, string type, [NotNull] string value)
		{
			var result = true;
			
			var values = value.Split('+');
			var length = values.Length;
			buffer.Write(length);
			
			type = type.Replace("[][][]", "");
			for (int i = 0; i < length; i++)
			{
				if (!WriteBase(buffer, type, values[i]))
				{
					result = false;
					break;
				}
			}

			return result;
		}

		private static bool WriteBase(BinaryBuffer buffer, string type, [NotNull]string value)
		{
			bool result = true;
			try
			{
				switch (type)
				{
					case "byte":
					{
						byte.TryParse(value, out var data);
						buffer.Write(data);
					}
						break;
					case "sbyte":
					{
						sbyte.TryParse(value, out var data);
						buffer.Write(data);
					}
						break;
					case "bool":
						if (bool.TryParse(value, out var res))
						{
							buffer.Write(res);
						}
						else if (int.TryParse(value, out var num))
						{
							buffer.Write(num != 0);
						}
						else
						{
							buffer.Write(false);
						}
						break;
					case "char":
					{
						char.TryParse(value, out var data);
						buffer.Write(data);
					}
						break;
					case "short":
					{
						short.TryParse(value, out var data);
						buffer.Write(data);
					}
						break;
					case "ushort":
					{
						ushort.TryParse(value, out var data);
						buffer.Write(data);
					}
						break;
					case "int":
					{
						int.TryParse(value, out var data);
						buffer.Write(data);
					}
						break;
					case "uint":
					{
						uint.TryParse(value, out var data);
						buffer.Write(data);
					}
						break;
					case "long":
					{
						long.TryParse(value, out var data);
						buffer.Write(data);
					}
						break;
					case "ulong":
					{
						ulong.TryParse(value, out var data);
						buffer.Write(data);
					}
						break;
					case "float":
					{
						float.TryParse(value, out var data);
						buffer.Write(data);
					}
						break;
					case "double":
					{
						double.TryParse(value, out var data);
						buffer.Write(data);
					}
						break;
					case "string":
						buffer.Write(value);
						break;
					case "vector2":
					{
						var vec2 = Vector2.zero;
						var floats = Array.ConvertAll(value.Split('+'), float.Parse);
						if (floats.Length > 0)
						{
							vec2.x = floats[0];
						}

						if (floats.Length > 1)
						{
							vec2.y = floats[1];
						}

						buffer.Write(vec2);
					}
						break;
					case "vector3":
					{
						var vec3 = Vector3.zero;
						var floats = Array.ConvertAll(value.Split('+'), float.Parse);
						if (floats.Length > 0)
						{
							vec3.x = floats[0];
						}

						if (floats.Length > 1)
						{
							vec3.y = floats[1];
						}

						if (floats.Length > 2)
						{
							vec3.z = floats[2];
						}

						buffer.Write(vec3);
					}
						break;
					default:
						result = false;
						break;
				}
			}
			catch
			{
				result = false;
			}

			return result;
		}

		private static void RemoveUnusedConfigBytes(string path, HashSet<string> names)
		{
			var files = IOUtility.GetFiles(path);
			foreach (var file in files)
			{
				var name = Path.GetFileNameWithoutExtension(file);
				if (string.IsNullOrEmpty(name) || !names.Contains(name))
				{
					IOUtility.SafeDelete(file);
				}
			}
		}

		private static void WriteConfigRecorder(IEnumerable<string> configs)
		{
			var buffer = new BinaryBuffer();
			foreach (var config in configs)
			{
				buffer.Write(config);
			}

			IOUtility.WriteAllBytes(PathUtility.EditorConfigRecorderPath, buffer);
		}
	}
}
