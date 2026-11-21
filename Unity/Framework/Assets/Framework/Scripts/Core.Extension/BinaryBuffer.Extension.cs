// using UnityEngine;
// using Framework.Buffers;
//
// namespace Framework.Core.Extension
// {
//     public static partial class Extensions
//     {
//         #region bool
//
//         public static bool ReadBool(this BinaryBuffer buffer)
//         {
//             buffer.Read(out bool value);
//             return value;
//         }
//         
//         public static bool[] ReadBoolA(this BinaryBuffer buffer)
//         {
//             buffer.Read(out bool[] value);
//             return value;
//         }
//         
//         public static bool[][] ReadBoolAA(this BinaryBuffer buffer)
//         {
//             buffer.Read(out bool[][] value);
//             return value;
//         }
//         
//         public static bool[][][] ReadBoolAAA(this BinaryBuffer buffer)
//         {
//             buffer.Read(out bool[][][] value);
//             return value;
//         }
//
//         #endregion
//
//         #region byte
//
//         public static byte ReadByte(this BinaryBuffer buffer)
//         {
//             buffer.Read(out byte value);
//             return value;
//         }
//         
//         public static byte[] ReadByteA(this BinaryBuffer buffer)
//         {
//             buffer.Read(out byte[] value);
//             return value;
//         }
//         
//         public static byte[][] ReadByteAA(this BinaryBuffer buffer)
//         {
//             buffer.Read(out byte[][] value);
//             return value;
//         }
//         
//         public static byte[][][] ReadByteAAA(this BinaryBuffer buffer)
//         {
//             buffer.Read(out byte[][][] value);
//             return value;
//         }
//
//         #endregion
//         
//         #region sbyte
//
//         public static sbyte ReadSByte(this BinaryBuffer buffer)
//         {
//             buffer.Read(out sbyte value);
//             return value;
//         }
//         
//         public static sbyte[] ReadSByteA(this BinaryBuffer buffer)
//         {
//             buffer.Read(out sbyte[] value);
//             return value;
//         }
//         
//         public static sbyte[][] ReadSByteAA(this BinaryBuffer buffer)
//         {
//             buffer.Read(out sbyte[][] value);
//             return value;
//         }
//         
//         public static sbyte[][][] ReadSByteAAA(this BinaryBuffer buffer)
//         {
//             buffer.Read(out sbyte[][][] value);
//             return value;
//         }
//
//         #endregion
//
//         #region char
//
//         public static char ReadChar(this BinaryBuffer buffer)
//         {
//             buffer.Read(out char value);
//             return value;
//         }
//         
//         public static char[] ReadCharA(this BinaryBuffer buffer)
//         {
//             buffer.Read(out char[] value);
//             return value;
//         }
//         
//         public static char[][] ReadCharAA(this BinaryBuffer buffer)
//         {
//             buffer.Read(out char[][] value);
//             return value;
//         }
//         
//         public static char[][][] ReadCharAAA(this BinaryBuffer buffer)
//         {
//             buffer.Read(out char[][][] value);
//             return value;
//         }
//
//         #endregion
//         
//         #region short
//
//         public static short ReadShort(this BinaryBuffer buffer)
//         {
//             buffer.Read(out short value);
//             return value;
//         }
//         
//         public static short[] ReadShortA(this BinaryBuffer buffer)
//         {
//             buffer.Read(out short[] value);
//             return value;
//         }
//         
//         public static short[][] ReadShortAA(this BinaryBuffer buffer)
//         {
//             buffer.Read(out short[][] value);
//             return value;
//         }
//         
//         public static short[][][] ReadShortAAA(this BinaryBuffer buffer)
//         {
//             buffer.Read(out short[][][] value);
//             return value;
//         }
//
//         #endregion
//         
//         #region ushort
//
//         public static ushort ReadUShort(this BinaryBuffer buffer)
//         {
//             buffer.Read(out ushort value);
//             return value;
//         }
//         
//         public static ushort[] ReadUShortA(this BinaryBuffer buffer)
//         {
//             buffer.Read(out ushort[] value);
//             return value;
//         }
//         
//         public static ushort[][] ReadUShortAA(this BinaryBuffer buffer)
//         {
//             buffer.Read(out ushort[][] value);
//             return value;
//         }
//         
//         public static ushort[][][] ReadUShortAAA(this BinaryBuffer buffer)
//         {
//             buffer.Read(out ushort[][][] value);
//             return value;
//         }
//
//         #endregion
//         
//         #region int
//
//         public static int ReadInt(this BinaryBuffer buffer)
//         {
//             buffer.Read(out int value);
//             return value;
//         }
//         
//         public static int[] ReadIntA(this BinaryBuffer buffer)
//         {
//             buffer.Read(out int[] value);
//             return value;
//         }
//         
//         public static int[][] ReadIntAA(this BinaryBuffer buffer)
//         {
//             buffer.Read(out int[][] value);
//             return value;
//         }
//         
//         public static int[][][] ReadIntAAA(this BinaryBuffer buffer)
//         {
//             buffer.Read(out int[][][] value);
//             return value;
//         }
//
//         #endregion
//         
//         #region uint
//
//         public static uint ReadUInt(this BinaryBuffer buffer)
//         {
//             buffer.Read(out uint value);
//             return value;
//         }
//         
//         public static uint[] ReadUIntA(this BinaryBuffer buffer)
//         {
//             buffer.Read(out uint[] value);
//             return value;
//         }
//         
//         public static uint[][] ReadUIntAA(this BinaryBuffer buffer)
//         {
//             buffer.Read(out uint[][] value);
//             return value;
//         }
//         
//         public static uint[][][] ReadUIntAAA(this BinaryBuffer buffer)
//         {
//             buffer.Read(out uint[][][] value);
//             return value;
//         }
//
//         #endregion
//         
//         #region long
//
//         public static long ReadLong(this BinaryBuffer buffer)
//         {
//             buffer.Read(out long value);
//             return value;
//         }
//         
//         public static long[] ReadLongA(this BinaryBuffer buffer)
//         {
//             buffer.Read(out long[] value);
//             return value;
//         }
//         
//         public static long[][] ReadLongAA(this BinaryBuffer buffer)
//         {
//             buffer.Read(out long[][] value);
//             return value;
//         }
//         
//         public static long[][][] ReadLongAAA(this BinaryBuffer buffer)
//         {
//             buffer.Read(out long[][][] value);
//             return value;
//         }
//
//         #endregion
//         
//         #region ulong
//
//         public static ulong ReadULong(this BinaryBuffer buffer)
//         {
//             buffer.Read(out ulong value);
//             return value;
//         }
//         
//         public static ulong[] ReadULongA(this BinaryBuffer buffer)
//         {
//             buffer.Read(out ulong[] value);
//             return value;
//         }
//         
//         public static ulong[][] ReadULongAA(this BinaryBuffer buffer)
//         {
//             buffer.Read(out ulong[][] value);
//             return value;
//         }
//         
//         public static ulong[][][] ReadULongAAA(this BinaryBuffer buffer)
//         {
//             buffer.Read(out ulong[][][] value);
//             return value;
//         }
//
//         #endregion
//         
//         #region float
//
//         public static float ReadFloat(this BinaryBuffer buffer)
//         {
//             buffer.Read(out float value);
//             return value;
//         }
//         
//         public static float[] ReadFloatA(this BinaryBuffer buffer)
//         {
//             buffer.Read(out float[] value);
//             return value;
//         }
//         
//         public static float[][] ReadFloatAA(this BinaryBuffer buffer)
//         {
//             buffer.Read(out float[][] value);
//             return value;
//         }
//         
//         public static float[][][] ReadFloatAAA(this BinaryBuffer buffer)
//         {
//             buffer.Read(out float[][][] value);
//             return value;
//         }
//
//         #endregion
//
//         #region double
//
//         public static double ReadDouble(this BinaryBuffer buffer)
//         {
//             buffer.Read(out double value);
//             return value;
//         }
//         
//         public static double[] ReadDoubleA(this BinaryBuffer buffer)
//         {
//             buffer.Read(out double[] value);
//             return value;
//         }
//         
//         public static double[][] ReadDoubleAA(this BinaryBuffer buffer)
//         {
//             buffer.Read(out double[][] value);
//             return value;
//         }
//         
//         public static double[][][] ReadDoubleAAA(this BinaryBuffer buffer)
//         {
//             buffer.Read(out double[][][] value);
//             return value;
//         }
//
//         #endregion
//         
//         #region string
//
//         public static string ReadString(this BinaryBuffer buffer)
//         {
//             buffer.Read(out string value);
//             return value;
//         }
//         
//         public static string[] ReadStringA(this BinaryBuffer buffer)
//         {
//             buffer.Read(out string[] value);
//             return value;
//         }
//         
//         public static string[][] ReadStringAA(this BinaryBuffer buffer)
//         {
//             buffer.Read(out string[][] value);
//             return value;
//         }
//         
//         public static string[][][] ReadStringAAA(this BinaryBuffer buffer)
//         {
//             buffer.Read(out string[][][] value);
//             return value;
//         }
//
//         #endregion
//         
//         #region vector2
//
//         public static void Write(this BinaryBuffer buffer, Vector2 value)
//         {
//             buffer.Write(value.x);
//             buffer.Write(value.y);
//         }
//         
//         public static void Write(this BinaryBuffer buffer, Vector2[] value)
//         {
//             if (value == null)
//             {
//                 buffer.Write(0);
//             }
//             else
//             {
//                 var length = value.Length;
//                 buffer.Write(length);
//
//                 for (var i = 0; i < length; i++)
//                 {
//                     buffer.Write(value[i]);
//                 }
//             }
//         }
//
//         public static void Write(this BinaryBuffer buffer, Vector2[][] value)
//         {
//             if (value == null)
//             {
//                 buffer.Write(0);
//             }
//             else
//             {
//                 var length = value.Length;
//                 buffer.Write(length);
//
//                 for (var i = 0; i < length; i++)
//                 {
//                     buffer.Write(value[i]);
//                 }
//             }
//         }
//
//         public static void Write(this BinaryBuffer buffer, Vector2[][][] value)
//         {
//             if (value == null)
//             {
//                 buffer.Write(0);
//             }
//             else
//             {
//                 var length = value.Length;
//                 buffer.Write(length);
//
//                 for (var i = 0; i < length; i++)
//                 {
//                     buffer.Write(value[i]);
//                 }
//             }
//         }
//
//         public static void Read(this BinaryBuffer buffer, out Vector2 value)
//         {
//             buffer.Read(out float x);
//             buffer.Read(out float y);
//             value = new Vector2 {x = x, y = y};
//         }
//         
//         public static void Read(this BinaryBuffer buffer, out Vector2[] value)
//         {
//             buffer.Read(out int length);
//             buffer.CheckReadLength(length, 8);
//             value = new Vector2[length];
//             for (var i = 0; i < length; i++)
//             {
//                 buffer.Read(out value[i]);
//             }
//         }
//
//         public static void Read(this BinaryBuffer buffer, out Vector2[][] value)
//         {
//             buffer.Read(out int length);
//             buffer.CheckReadLength(length, 4);
//             value = new Vector2[length][];
//             for (var i = 0; i < length; i++)
//             {
//                 buffer.Read(out value[i]);
//             }
//         }
//
//         public static void Read(this BinaryBuffer buffer, out Vector2[][][] value)
//         {
//             buffer.Read(out int length);
//             buffer.CheckReadLength(length, 4);
//             value = new Vector2[length][][];
//             for (var i = 0; i < length; i++)
//             {
//                 buffer.Read(out value[i]);
//             }
//         }
//         
//         public static Vector2 ReadVector2(this BinaryBuffer buffer)
//         {
//             buffer.Read(out Vector2 value);
//             return value;
//         }
//         
//         public static Vector2[] ReadVector2A(this BinaryBuffer buffer)
//         {
//             buffer.Read(out Vector2[] value);
//             return value;
//         }
//         
//         public static Vector2[][] ReadVector2AA(this BinaryBuffer buffer)
//         {
//             buffer.Read(out Vector2[][] value);
//             return value;
//         }
//         
//         public static Vector2[][][] ReadVector2AAA(this BinaryBuffer buffer)
//         {
//             buffer.Read(out Vector2[][][] value);
//             return value;
//         }
//
//         #endregion
//
//         #region vector3
//
//         public static void Write(this BinaryBuffer buffer, Vector3 value)
//         {
//             buffer.Write(value.x);
//             buffer.Write(value.y);
//             buffer.Write(value.z);
//         }
//         
//         public static void Write(this BinaryBuffer buffer, Vector3[] value)
//         {
//             if (value == null)
//             {
//                 buffer.Write(0);
//             }
//             else
//             {
//                 var length = value.Length;
//                 buffer.Write(length);
//
//                 for (var i = 0; i < length; i++)
//                 {
//                     buffer.Write(value[i]);
//                 }
//             }
//         }
//
//         public static void Write(this BinaryBuffer buffer, Vector3[][] value)
//         {
//             if (value == null)
//             {
//                 buffer.Write(0);
//             }
//             else
//             {
//                 var length = value.Length;
//                 buffer.Write(length);
//
//                 for (var i = 0; i < length; i++)
//                 {
//                     buffer.Write(value[i]);
//                 }
//             }
//         }
//
//         public static void Write(this BinaryBuffer buffer, Vector3[][][] value)
//         {
//             if (value == null)
//             {
//                 buffer.Write(0);
//             }
//             else
//             {
//                 var length = value.Length;
//                 buffer.Write(length);
//
//                 for (var i = 0; i < length; i++)
//                 {
//                     buffer.Write(value[i]);
//                 }
//             }
//         }
//
//         public static void Read(this BinaryBuffer buffer, out Vector3 value)
//         {
//             buffer.Read(out float x);
//             buffer.Read(out float y);
//             buffer.Read(out float z);
//             value = new Vector3 {x = x, y = y, z = z};
//         }
//         
//         public static void Read(this BinaryBuffer buffer, out Vector3[] value)
//         {
//             buffer.Read(out int length);
//             buffer.CheckReadLength(length, 12);
//             value = new Vector3[length];
//             for (var i = 0; i < length; i++)
//             {
//                 buffer.Read(out value[i]);
//             }
//         }
//
//         public static void Read(this BinaryBuffer buffer, out Vector3[][] value)
//         {
//             buffer.Read(out int length);
//             buffer.CheckReadLength(length, 4);
//             value = new Vector3[length][];
//             for (var i = 0; i < length; i++)
//             {
//                 buffer.Read(out value[i]);
//             }
//         }
//
//         public static void Read(this BinaryBuffer buffer, out Vector3[][][] value)
//         {
//             buffer.Read(out int length);
//             buffer.CheckReadLength(length, 4);
//             value = new Vector3[length][][];
//             for (var i = 0; i < length; i++)
//             {
//                 buffer.Read(out value[i]);
//             }
//         }
//         
//         public static Vector3 ReadVector3(this BinaryBuffer buffer)
//         {
//             buffer.Read(out Vector3 value);
//             return value;
//         }
//         
//         public static Vector3[] ReadVector3A(this BinaryBuffer buffer)
//         {
//             buffer.Read(out Vector3[] value);
//             return value;
//         }
//         
//         public static Vector3[][] ReadVector3AA(this BinaryBuffer buffer)
//         {
//             buffer.Read(out Vector3[][] value);
//             return value;
//         }
//         
//         public static Vector3[][][] ReadVector3AAA(this BinaryBuffer buffer)
//         {
//             buffer.Read(out Vector3[][][] value);
//             return value;
//         }
//
//         #endregion
//     }
// }
