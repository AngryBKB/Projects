using System;
using UnityEngine;

namespace Framework.Core
{
    public static class BinaryBufferEx
    {
        public static void Encrypt(this BinaryBuffer buffer, byte key)
        {
            for (int i = 0; i < buffer.count; i++)
            {
                buffer.buffer[i] ^= key;
            }
        }

        public static void Decrypt(this BinaryBuffer buffer, byte key)
        {
            for (int i = 0; i < buffer.count; i++)
            {
                buffer.buffer[i] ^= key;
            }
        }

        public static T ReadEnum<T>(this BinaryBuffer buffer) where T : Enum
        {
            return (T) Enum.Parse(typeof(T), buffer.ReadString());
        }

        public static void Write(this BinaryBuffer buffer, Vector2 value)
        {
            buffer.Write(value.x);
            buffer.Write(value.y);
        }

        public static Vector2 ReadVector2(this BinaryBuffer buffer)
        {
            return new Vector2 {x = buffer.ReadFloat(), y = buffer.ReadFloat()};
        }

        public static void Write(this BinaryBuffer buffer, Vector3 value)
        {
            buffer.Write(value.x);
            buffer.Write(value.y);
            buffer.Write(value.z);
        }

        public static Vector3 ReadVector3(this BinaryBuffer buffer)
        {
            return new Vector3 {x = buffer.ReadFloat(), y = buffer.ReadFloat(), z = buffer.ReadFloat()};
        }

        public static void Write(this BinaryBuffer buffer, int[] value)
        {
            if (value == null)
            {
                value = new int[0];
            }

            var count = value.Length;
            buffer.Write(count);

            for (var i = 0; i < count; i++)
            {
                buffer.Write(value[i]);
            }
        }

        public static int[] ReadIntArray(this BinaryBuffer buffer)
        {
            var count = buffer.ReadInt();

            var res = new int[count];
            for (var i = 0; i < count; i++)
            {
                res[i] = buffer.ReadInt();
            }

            return res;
        }

        public static void Write(this BinaryBuffer buffer, float[] value)
        {
            if (value == null)
            {
                value = new float[0];
            }

            var count = value.Length;
            buffer.Write(count);

            for (var i = 0; i < count; i++)
            {
                buffer.Write(value[i]);
            }
        }

        public static float[] ReadFloatArray(this BinaryBuffer buffer)
        {
            var count = buffer.ReadInt();

            var res = new float[count];
            for (var i = 0; i < count; i++)
            {
                res[i] = buffer.ReadFloat();
            }

            return res;
        }

        public static void Write(this BinaryBuffer buffer, string[] value)
        {
            if (value == null)
            {
                value = new string[0];
            }

            var count = value.Length;
            buffer.Write(count);
            for (var i = 0; i < count; i++)
            {
                buffer.Write(value[i]);
            }
        }

        public static string[] ReadStringArray(this BinaryBuffer buffer)
        {
            var count = buffer.ReadInt();
            var res = new string[count];
            for (var i = 0; i < count; i++)
            {
                res[i] = buffer.ReadString();
            }

            return res;
        }
    }
}
