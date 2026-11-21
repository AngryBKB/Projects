#pragma warning disable CS0649
using System;
using System.Collections.Generic;
using System.Linq;
using Framework.Core.Game;
using UnityEngine;

namespace Examples
{
    public class TestConfig : Config
    {
        public readonly bool[][] _bool;
        public readonly byte _byte;
        public readonly sbyte _sbyte;
        public readonly char _char;
        public readonly short _short;
        public readonly ushort _ushort;
        public readonly int _int;
        public readonly uint _uint;
        public readonly long _long;
        public readonly ulong _ulong;
        public readonly float _float;
        public readonly double _double;
        public readonly string _string;
        public readonly string[] _strings;
        public readonly string[][] _stringss;
        public readonly string[][][] _stringsss;
        public readonly bool[] _bools;
        public readonly byte[] _bytes;
        public readonly sbyte[] _sbytes;
        public readonly short[] _shorts;
        public readonly ushort[] _ushorts;
        public readonly int[] _ints;
        public readonly uint[] _uints;
        public readonly long[] _longs;
        public readonly ulong[] _ulongs;
        public readonly float[] _floats;
        public readonly double[] _doubles;
        public readonly char[] _chars;
        public readonly Vector2 _vector2;
        public readonly Vector3 _vector3;
        public readonly Vector2[] _vector2s;
        public readonly Vector3[] _vector3s;
        public readonly int[][] _intss;
        public readonly float[][] _floatss;
        public readonly int[][][] _intsss;

        public override string ToString()
        {
            var parts = new List<string>
            {
                ArraysToString(_bool),
                ArraysToString(_bools),
                ArraysToString(_bytes),
                ArraysToString(_sbytes),
                ArraysToString(_chars),
                ArraysToString(_shorts),
                ArraysToString(_ushorts),
                ArraysToString(_ints),
                ArraysToString(_uints),
                ArraysToString(_longs),
                ArraysToString(_ulongs),
                ArraysToString(_floats),
                ArraysToString(_doubles),
                _byte.ToString(),
                _sbyte.ToString(),
                _char.ToString(),
                _short.ToString(),
                _ushort.ToString(),
                _int.ToString(),
                _uint.ToString(),
                _long.ToString(),
                _ulong.ToString(),
                _float.ToString(),
                _double.ToString(),
                _string,
                string.Join("+", _strings),
                ArraysToString(_stringss),
                ArraysToString(_stringsss),
                _vector2.ToString(),
                _vector3.ToString(),
                ArraysToString(_vector2s),
                ArraysToString(_vector3s),
                ArraysToString(_intss),
                ArraysToString(_floatss),
                ArraysToString(_intsss),
            };

            return string.Join(",", parts);
        }

        private static string ArraysToString<T>(T[] array)
        {
            return array == null ? string.Empty : string.Join("+", array);
        }

        private static string ArraysToString<T>(T[][] array)
        {
            return array == null ? string.Empty : string.Join("|", array.Select(ArraysToString));
        }

        private static string ArraysToString<T>(T[][][] array)
        {
            return array == null ? string.Empty : string.Join("&", array.Select(ArraysToString));
        }
    }
}
