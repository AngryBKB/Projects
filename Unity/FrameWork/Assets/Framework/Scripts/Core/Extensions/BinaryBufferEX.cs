using System;
using UnityEngine;

namespace Framework.Core {
    public static class BinaryBufferEx {
        public static T ReadEnum<T>(this BinaryBuffer buffer) where T : Enum {
            return (T)Enum.Parse(typeof(T), buffer.ReadString());
        }
    
        public static void Write(this BinaryBuffer buffer, Vector2 value) {
            buffer.Write(value.x);
            buffer.Write(value.y);
        }

        public static Vector2 ReadVector2(this BinaryBuffer buffer) {
            return new Vector2 {x = buffer.ReadFloat(), y = buffer.ReadFloat()};
        }
    
        public static void Write(this BinaryBuffer buffer, Vector3 value) {
            buffer.Write(value.x);
            buffer.Write(value.y);
            buffer.Write(value.z);
        }

        public static Vector3 ReadVector3(this BinaryBuffer buffer) {
            return new Vector3 {x = buffer.ReadFloat(), y = buffer.ReadFloat(), z = buffer.ReadFloat()};
        }
    
        public static void Write(this BinaryBuffer buffer, int[] value) {
            if (value == null) {
                value = new int[0];
            }

            int count = value.Length;
            buffer.Write(count);

            for (int i = 0; i < count; i++) {
                buffer.Write(value[i]);
            }
        }

        public static int[] ReadIntArray(this BinaryBuffer buffer) {
            int count = buffer.ReadInt();
        
            int[] res = new int[count];
            for (int i = 0; i < count; i++) {
                res[i] = buffer.ReadInt();
            }

            return res;
        }
    
        public static void Write(this BinaryBuffer buffer, float[] value) {
            if (value == null) {
                value = new float[0];
            }

            int count = value.Length;
            buffer.Write(count);

            for (int i = 0; i < count; i++) {
                buffer.Write(value[i]);
            }
        }

        public static float[] ReadFloatArray(this BinaryBuffer buffer) {
            int count = buffer.ReadInt();
        
            float[] res = new float[count];
            for (int i = 0; i < count; i++) {
                res[i] = buffer.ReadFloat();
            }

            return res;
        }
    
        public static void Write(this BinaryBuffer buffer, string[] value) {
            if (value == null) {
                value = new string[0];
            }

            int count = value.Length;
            buffer.Write(count);
            for (int i = 0; i < count; i++) {
                buffer.Write(value[i]);
            }
        }

        public static string[] ReadStringArray(this BinaryBuffer buffer) {
            int count = buffer.ReadInt();
            string[] res = new string[count];
            for (int i = 0; i < count; i++) {
                res[i] = buffer.ReadString();
            }

            return res;
        }
    }
}
