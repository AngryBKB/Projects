using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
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
	public static class ExcelHelper
	{
		private const int IntLength = sizeof(int);
		private const string ConfigExcelsPath = "Excels";
		private const string OutputDirectory = "ConfigBytes";
		private const string ConfigRecorder = "ConfigRecorder.bytes";
		private struct ConfigField
		{
			public string name;
			public string type;
		}

		private static readonly Dictionary<string, ConfigField[]> configFields = new Dictionary<string, ConfigField[]>(64);

		private static void CacheConfigTypes()
		{
			configFields.Clear();
			var fields = new List<ConfigField>();
			foreach (var type in TypeCache.GetTypesDerivedFrom<Config>())
			{
				if (type.IsAbstract || string.IsNullOrEmpty(type.FullName))
				{
					continue;
				}

				fields.Clear();
				CollectFields(type, fields);
				configFields.Add(type.FullName, fields.ToArray());
			}
		}

		private static void CollectFields(Type type, List<ConfigField> fields)
		{
			if (type == null || type == typeof(Config))
			{
				return;
			}

			CollectFields(type.BaseType, fields);
			var declared = type.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.DeclaredOnly);
			Array.Sort(declared, (a, b) => a.MetadataToken.CompareTo(b.MetadataToken));
			foreach (var field in declared)
			{
				var configType = ToConfigType(field.FieldType);
				if (configType == null)
				{
					throw new FormatException($"unsupported config field: {type.FullName}.{field.Name} ({field.FieldType})");
				}

				fields.Add(new ConfigField { name = field.Name, type = configType });
			}
		}

		private static string ToConfigType(Type type)
		{
			var array = "";
			while (type.IsArray)
			{
				array += "[]";
				type = type.GetElementType();
			}

			string name;
			if (type.IsEnum)
			{
				name = "int";
			}
			else if (type == typeof(string))
			{
				name = "string";
			}
			else if (type == typeof(bool))
			{
				name = "bool";
			}
			else if (type == typeof(byte))
			{
				name = "byte";
			}
			else if (type == typeof(sbyte))
			{
				name = "sbyte";
			}
			else if (type == typeof(char))
			{
				name = "char";
			}
			else if (type == typeof(short))
			{
				name = "short";
			}
			else if (type == typeof(ushort))
			{
				name = "ushort";
			}
			else if (type == typeof(int))
			{
				name = "int";
			}
			else if (type == typeof(uint))
			{
				name = "uint";
			}
			else if (type == typeof(long))
			{
				name = "long";
			}
			else if (type == typeof(ulong))
			{
				name = "ulong";
			}
			else if (type == typeof(float))
			{
				name = "float";
			}
			else if (type == typeof(double))
			{
				name = "double";
			}
			else if (type == typeof(Vector2))
			{
				name = "vector2";
			}
			else if (type == typeof(Vector3))
			{
				name = "vector3";
			}
			else
			{
				return null;
			}

			return name + array;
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
			using var excelPackage = new ExcelPackage(new FileInfo(file));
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

				if (!configFields.TryGetValue(key, out var fields))
				{
					throw new FormatException($"can not find config type: {key}");
				}
				
				if (recorder.TryGetValue(key, out var buffer))
				{
					Log.WarningFormat("already exist same sheet({0}) in excels", key);
					continue;
				}

				var rows = worksheet.Dimension.End.Row;
				var cols = worksheet.Dimension.End.Column;
				var fieldIndex = new Dictionary<string, int>(fields.Length);
				for (var i = 0; i < fields.Length; i++)
				{
					fieldIndex.Add(fields[i].name, i);
				}

				var columns = new int[fields.Length];
				for (var i = 0; i < columns.Length; i++)
				{
					columns[i] = -1;
				}

				for (var j = 2; j <= cols; j++)
				{
					var fieldName = worksheet.Cells[3, j].Value?.ToString().Trim();
					if (string.IsNullOrEmpty(fieldName))
					{
						continue;
					}

					if (!fieldIndex.TryGetValue(fieldName, out var index))
					{
						Log.WarningFormat("unknown config field({0}) in {1} column {2}", fieldName, key, j);
						continue;
					}

					if (columns[index] >= 0)
					{
						throw new FormatException($"duplicate config field: {key}.{fieldName}");
					}

					var excelType = worksheet.Cells[1, j].Value.ToString().Trim().ToLower();
					var field = fields[index];
					if (excelType != field.type)
					{
						throw new FormatException($"config field mismatch: {key} column {j} excel:{fieldName}:{excelType} type:{field.name}:{field.type}");
					}

					columns[index] = j;
				}

				for (var i = 0; i < fields.Length; i++)
				{
					if (columns[i] < 0)
					{
						Log.WarningFormat("missing config field({0}.{1}), write default {2}", key, fields[i].name, fields[i].type);
					}
				}

				buffer = new BinaryBuffer(1024);

				var count = 0;
				for (var i = 4; i <= rows; i++)
				{
					if (!string.IsNullOrWhiteSpace(worksheet.Cells[i, 1].Value?.ToString()))
					{
						count++;
					}
				}

				buffer.Write(count);
				var pos = buffer.GetPosition();
				buffer.SetPosition(buffer.GetPosition() + IntLength * count * 2);

				var dataIndex = 0;
				for (var i = 4; i <= rows; i++)
				{
					var idText = worksheet.Cells[i, 1].Value?.ToString();
					if (string.IsNullOrWhiteSpace(idText))
					{
						continue;
					}

					var currentPos = buffer.GetPosition();
					buffer.SetPosition(pos + dataIndex * IntLength * 2);
					dataIndex++;
					buffer.Write(int.Parse(idText));
					buffer.Write(currentPos);
					buffer.SetPosition(currentPos);

					for (var f = 0; f < fields.Length; f++)
					{
						var column = columns[f];
						if (column < 0)
						{
							WriteDefault(buffer, fields[f].type);
							continue;
						}

						var value = worksheet.Cells[i, column].Value?.ToString();
						if (!WriteData(buffer, fields[f].type, value))
						{
							throw new FormatException($"parse excel failed: {fields[f].type}-'{key}'-'{value}'({i},{column})");
						}
					}
				}

				recorder.Add(key, buffer);
			}
		}

		private static void WriteDefault(BinaryBuffer buffer, string type)
		{
			if (type.EndsWith("]"))
			{
				buffer.Write(0);
				return;
			}

			if (type == "string")
			{
				buffer.Write(string.Empty);
				return;
			}

			if (type == "bool")
			{
				buffer.Write(false);
				return;
			}

			if (type == "char")
			{
				buffer.Write('\0');
				return;
			}

			if (!WriteData(buffer, type, "0"))
			{
				throw new FormatException($"write default failed: {type}");
			}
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
			
			for (var i = 0; i < length; i++)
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
