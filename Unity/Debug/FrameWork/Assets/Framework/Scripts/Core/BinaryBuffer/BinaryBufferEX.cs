namespace Framework.Core
{
    public static class BinaryBufferEx
    {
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
