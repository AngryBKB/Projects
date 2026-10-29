using System;
using System.Collections.Generic;
using System.IO;
using Framework.Core;
using Framework.Logger;
using JetBrains.Annotations;
using OfficeOpenXml;
using UnityEngine;
using Framework.Core.Extention;
using Framework.Core.Game;
using UnityEditor;

namespace Framework.Editor
{
	public class ExcelHelper
	{
		private const int IntLength = sizeof(int);
		private const string ConfigExcelsPath = "Excels";
		private const string OutputDirectory = "ConfigBytes";
		private const string ConfigRecorder = "ConfigRecorder.bytes";
		private static readonly Dictionary<string, Type> configTypes = new Dictionary<string, Type>(64);

		private static void CacheConfigTypes()
		{
			configTypes.Clear();
			foreach (var type in TypeCache.GetTypesDerivedFrom<Config>())
			{
				if (type.IsAbstract || string.IsNullOrEmpty(type.FullName))
				{
					continue;
				}
				
				configTypes.Add(type.FullName, type);
			}
		}
		
		public static void ParseExcels(string path)
		{
			CacheConfigTypes();
			var files = IOUtility.GetFiles(ConfigExcelsPath, "*.xlsx", selector: file => file.AltDirStyle());

			var recorder = new Dictionary<string, BinaryBuffer>(64);
			foreach (var file in files)
			{
				ParseExcel(file, recorder);
			}

			var configBytesPath = PathUtility.Combine(path, OutputDirectory);
			foreach (var record in recorder)
			{
				var configPath = StringUtility.Format("{0}/{1}.bytes", configBytesPath, record.Key);
				IOUtility.WriteAllBytes(configPath, record.Value);
			}
			
			using var buffer = BinaryBufferPool.Get();
			buffer.Write(recorder.Count);
			foreach (var record in recorder.Keys)
			{
				buffer.Write(record);
			}

			IOUtility.WriteAllBytes(PathUtility.Combine(configBytesPath, ConfigRecorder), buffer);
		}

		private static void ParseExcel(string file, Dictionary<string, BinaryBuffer> recorder)
		{
			var excelPackage = new ExcelPackage(new FileInfo(file));
			var worksheets = excelPackage.Workbook.Worksheets;
			foreach (var worksheet in worksheets)
			{
				if (worksheet.Dimension == null)
				{
					continue;
				}

				var name = worksheet.Name;
				if (name.StartsWith("--") || name.StartsWith("//"))
				{
					continue;
				}

				var key = name;
				var index1 = file.IndexOf('/');
				var index2 = file.LastIndexOf('/');
				if (index1 != index2)
				{
					key = file.Substring(index1 + 1, index2 - index1).Replace('/', '.') + key;
				}

				if (!configTypes.TryGetValue(key, out _))
				{
					Log.ErrorFormat("can not find config type: {0}", key);
					continue;
				}
				
				if (recorder.TryGetValue(key, out var buffer))
				{
					Log.WarningFormat("already exist same sheet({0}) in excels", key);
					continue;
				}

				var rows = worksheet.Dimension.End.Row;
				var cols = worksheet.Dimension.End.Column;

				var types = new string[cols - 1];
				for (var j = 2; j <= cols; j++)
				{
					types[j - 2] = worksheet.Cells[1, j].Value.ToString().ToLower();
				}

				buffer = new BinaryBuffer(1024);

				var count = rows - 3;
				buffer.Write(count);
				var pos = buffer.GetPosition();
				buffer.SetPosition(buffer.GetPosition() + IntLength * count * 2);

				for (var i = 4; i <= rows; i++)
				{
					var currentPos = buffer.GetPosition();
					buffer.SetPosition(pos + (i - 4) * IntLength * 2);
					buffer.Write(int.Parse(worksheet.Cells[i, 1].Value.ToString()));
					buffer.Write(currentPos);
					buffer.SetPosition(currentPos);

					for (var j = 2; j <= cols; j++)
					{
						var value = worksheet.Cells[i, j].Value?.ToString();
						if (!WriteData(buffer, types[j - 2], value))
						{
							excelPackage.Dispose();
							throw new FormatException($"parse excel failed: {types[j - 2]}-'{key}'-'{value}'({i},{j})");
						}
					}
				}

				recorder.Add(key, buffer);
			}

			excelPackage.Dispose();
		}

		private static bool WriteData(BinaryBuffer buffer, string type, string value)
		{
			bool result;
			if (type.EndsWith("]"))
			{
				var temp = type;
				type = type.TrimEnd('[', ']');
				value = value ?? "";
				if (temp.EndsWith("[][][]"))
				{
					result = WriteArray3(buffer, type, value);
				}
				else if (temp.EndsWith("[][]"))
				{
					result = WriteArray2(buffer, type, value);
				}
				else if (temp.EndsWith("[]"))
				{
					result = WriteArray1(buffer, type, value);
				}
				else
				{
					result = false;
				}
			}
			else
			{
				result = WriteBase(buffer, type, value);
			}

			return result;
		}
		
		private static bool WriteArray3(BinaryBuffer buffer, string type, [NotNull] string value)
		{
			var result = true;
			var values = value.Split('&');
			var length = values.Length;
			buffer.Write(length);
			
			for (int i = 0; i < length; i++)
			{
				if (!WriteArray2(buffer, type, values[i]))
				{
					result = false;
					break;
				}
			}

			return result;
		}

		private static bool WriteArray2(BinaryBuffer buffer, string type, [NotNull] string value)
		{
			var result = true;
			var values = value.Split('|');
			var length = values.Length;
			buffer.Write(length);
			
			for (int i = 0; i < length; i++)
			{
				if (!WriteArray1(buffer, type, values[i]))
				{
					result = false;
					break;
				}
			}
			
			return result;
		}

		private static bool WriteArray1(BinaryBuffer buffer, string type, [NotNull]string value)
		{
			var result = true;
			var values = value.Split('+');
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

		private static bool WriteBase(BinaryBuffer buffer, string type, string value)
		{
			if (string.IsNullOrEmpty(value) && type != "string")
			{
				value = "0";
			}
			
			bool result = true;

			try
			{
				switch (type)
				{
					case "byte":
						buffer.Write(byte.Parse(value));
						break;
					case "sbyte":
						buffer.Write(sbyte.Parse(value));
						break;
					case "bool":
						if (bool.TryParse(value, out var res))
						{
							buffer.Write(res);
						}
						else if (int.TryParse(value, out var num))
						{
							buffer.Write(num > 0);
						}
						else
						{
							buffer.Write(false);
						}
						break;
					case "char":
						buffer.Write(char.Parse(value));
						break;
					case "short":
						buffer.Write(short.Parse(value));
						break;
					case "ushort":
						buffer.Write(ushort.Parse(value));
						break;
					case "int":
						buffer.Write(int.Parse(value));
						break;
					case "uint":
						buffer.Write(uint.Parse(value));
						break;
					case "long":
						buffer.Write(long.Parse(value));
						break;
					case "ulong":
						buffer.Write(ulong.Parse(value));
						break;
					case "float":
						buffer.Write(float.Parse(value));
						break;
					case "double":
						buffer.Write(double.Parse(value));
						break;
					case "string":
						buffer.Write(value);
						break;
					case "vector2":
					{
						var vec2 = Vector2.zero;
						var floats = Array.ConvertAll(value.Split(','), float.Parse);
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
						var floats = Array.ConvertAll(value.Split(','), float.Parse);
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

		// private static void RemoveUnusedConfigBytes(string path, HashSet<string> names)
		// {
		// 	var files = IOUtility.GetFiles(path);
		// 	foreach (var file in files)
		// 	{
		// 		var name = Path.GetFileNameWithoutExtension(file);
		// 		if (string.IsNullOrEmpty(name) || !names.Contains(name))
		// 		{
		// 			IOUtility.TryDelete(file);
		// 		}
		// 	}
		// }
	}
}
