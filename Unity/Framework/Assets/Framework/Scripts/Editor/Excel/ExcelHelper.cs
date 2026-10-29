using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using Framework.Core;
using Framework.Logger;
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
		private delegate bool FieldWriter(BinaryBuffer buffer, string value);

		private struct ConfigField
		{
			public string name;
			public string type;
			public FieldWriter write;
			public FieldWriter writeDefault;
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
				CreateWriters(field.FieldType, out var write, out var writeDefault);
				if (configType == null || write == null)
				{
					throw new FormatException($"unsupported config field: {type.FullName}.{field.Name} ({field.FieldType})");
				}

				fields.Add(new ConfigField
				{
					name = field.Name,
					type = configType,
					write = write,
					writeDefault = writeDefault
				});
			}
		}

		private static void CreateWriters(Type type, out FieldWriter write, out FieldWriter writeDefault)
		{
			var rank = 0;
			var element = type;
			while (element.IsArray)
			{
				rank++;
				element = element.GetElementType();
			}

			if (rank > 3)
			{
				write = null;
				writeDefault = null;
				return;
			}

			var writeElement = CreateElementWriter(element);
			if (writeElement == null)
			{
				write = null;
				writeDefault = null;
				return;
			}

			if (rank == 0)
			{
				write = writeElement;
				writeDefault = CreateDefaultWriter(element);
				return;
			}

			var arrayRank = rank;
			write = (buffer, value) => WriteArray(buffer, value ?? "", arrayRank, writeElement);
			writeDefault = (buffer, _) =>
			{
				buffer.Write(0);
				return true;
			};
		}

		private static FieldWriter CreateDefaultWriter(Type type)
		{
			if (type == typeof(string))
			{
				return (buffer, _) =>
				{
					buffer.Write(string.Empty);
					return true;
				};
			}

			if (type == typeof(bool))
			{
				return (buffer, _) =>
				{
					buffer.Write(false);
					return true;
				};
			}

			if (type == typeof(char))
			{
				return (buffer, _) =>
				{
					buffer.Write('\0');
					return true;
				};
			}

			var writeElement = CreateElementWriter(type);
			return (buffer, _) => writeElement(buffer, "0");
		}

		private static FieldWriter CreateElementWriter(Type type)
		{
			if (type.IsEnum || type == typeof(int))
			{
				return TryWrite((buffer, value) => buffer.Write(int.Parse(NumberText(value))));
			}

			if (type == typeof(byte))
			{
				return TryWrite((buffer, value) => buffer.Write(byte.Parse(NumberText(value))));
			}

			if (type == typeof(sbyte))
			{
				return TryWrite((buffer, value) => buffer.Write(sbyte.Parse(NumberText(value))));
			}

			if (type == typeof(bool))
			{
				return (buffer, value) =>
				{
					value = NumberText(value);
					if (bool.TryParse(value, out var result))
					{
						buffer.Write(result);
					}
					else if (int.TryParse(value, out var number))
					{
						buffer.Write(number > 0);
					}
					else
					{
						buffer.Write(false);
					}

					return true;
				};
			}

			if (type == typeof(char))
			{
				return TryWrite((buffer, value) => buffer.Write(char.Parse(NumberText(value))));
			}

			if (type == typeof(short))
			{
				return TryWrite((buffer, value) => buffer.Write(short.Parse(NumberText(value))));
			}

			if (type == typeof(ushort))
			{
				return TryWrite((buffer, value) => buffer.Write(ushort.Parse(NumberText(value))));
			}

			if (type == typeof(uint))
			{
				return TryWrite((buffer, value) => buffer.Write(uint.Parse(NumberText(value))));
			}

			if (type == typeof(long))
			{
				return TryWrite((buffer, value) => buffer.Write(long.Parse(NumberText(value))));
			}

			if (type == typeof(ulong))
			{
				return TryWrite((buffer, value) => buffer.Write(ulong.Parse(NumberText(value))));
			}

			if (type == typeof(float))
			{
				return TryWrite((buffer, value) => buffer.Write(float.Parse(NumberText(value))));
			}

			if (type == typeof(double))
			{
				return TryWrite((buffer, value) => buffer.Write(double.Parse(NumberText(value))));
			}

			if (type == typeof(string))
			{
				return (buffer, value) =>
				{
					buffer.Write(value);
					return true;
				};
			}

			if (type == typeof(Vector2))
			{
				return TryWrite((buffer, value) =>
				{
					var vec = Vector2.zero;
					var floats = Array.ConvertAll(NumberText(value).Split(','), float.Parse);
					if (floats.Length > 0)
					{
						vec.x = floats[0];
					}

					if (floats.Length > 1)
					{
						vec.y = floats[1];
					}

					buffer.Write(vec);
				});
			}

			if (type == typeof(Vector3))
			{
				return TryWrite((buffer, value) =>
				{
					var vec = Vector3.zero;
					var floats = Array.ConvertAll(NumberText(value).Split(','), float.Parse);
					if (floats.Length > 0)
					{
						vec.x = floats[0];
					}

					if (floats.Length > 1)
					{
						vec.y = floats[1];
					}

					if (floats.Length > 2)
					{
						vec.z = floats[2];
					}

					buffer.Write(vec);
				});
			}

			return null;
		}

		private static FieldWriter TryWrite(Action<BinaryBuffer, string> write)
		{
			return (buffer, value) =>
			{
				try
				{
					write(buffer, value);
					return true;
				}
				catch
				{
					return false;
				}
			};
		}

		private static string NumberText(string value)
		{
			return string.IsNullOrEmpty(value) ? "0" : value;
		}

		private static bool WriteArray(BinaryBuffer buffer, string value, int rank, FieldWriter writeElement)
		{
			var separator = rank == 3 ? '&' : rank == 2 ? '|' : '+';
			var values = value.Split(separator);
			buffer.Write(values.Length);
			if (rank == 1)
			{
				for (var i = 0; i < values.Length; i++)
				{
					if (!writeElement(buffer, values[i]))
					{
						return false;
					}
				}

				return true;
			}

			for (var i = 0; i < values.Length; i++)
			{
				if (!WriteArray(buffer, values[i], rank - 1, writeElement))
				{
					return false;
				}
			}

			return true;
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
						var value = column < 0 ? null : worksheet.Cells[i, column].Value?.ToString();
						var write = column < 0 ? fields[f].writeDefault : fields[f].write;
						if (!write(buffer, value))
						{
							throw new FormatException($"parse excel failed: {fields[f].type}-'{key}'-'{value}'({i},{column})");
						}
					}
				}

				recorder.Add(key, buffer);
			}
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
