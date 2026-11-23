using System;
using System.Text;
using Framework.Logger;

namespace Framework.Pool
{
    public readonly struct StringBuilderEx : IDisposable
    {
        // 池中保留的 StringBuilder 最大容量（字符数）。StringBuilder.Clear() 只重置 Length，
        // 不释放内部 chunk 数组；超过此阈值的 builder 归还时直接丢弃，避免偶发超大日志
        // 撑大的 buffer 长期驻留池中。
        private const int MaxPooledCapacity = 4096;

        private readonly Entry entry;
        private readonly int version;

        public static StringBuilderEx Get()
        {
            var entry = ReferencePool.Get<Entry>();
            entry.fromPool = true;
            entry.version++;
            entry.isUsing = true;
            entry.builder.Clear();
            return new StringBuilderEx(entry, entry.version);
        }

        public static void Release(StringBuilderEx sb)
        {
            sb.Dispose();
        }
        
        public StringBuilderEx(int capacity)
        {
            entry = new Entry(capacity);
            entry.isUsing = true;
            entry.version = 1;
            version = 1;
        }

        public StringBuilderEx(string value)
        {
            entry = new Entry(value);
            entry.isUsing = true;
            entry.version = 1;
            version = 1;
        }

        public StringBuilderEx(string value, int capacity)
        {
            entry = new Entry(value, capacity);
            entry.isUsing = true;
            entry.version = 1;
            version = 1;
        }

        public StringBuilderEx(string value, int startIndex, int length, int capacity)
        {
            entry = new Entry(value, startIndex, length, capacity);
            entry.isUsing = true;
            entry.version = 1;
            version = 1;
        }

        public StringBuilderEx(int capacity, int maxCapacity)
        {
            entry = new Entry(capacity, maxCapacity);
            entry.isUsing = true;
            entry.version = 1;
            version = 1;
        }

        private StringBuilderEx(Entry entry, int version)
        {
            this.entry = entry;
            this.version = version;
        }

        private bool IsCurrent()
        {
            return entry != null && entry.IsCurrent(version);
        }

        private bool CanAppend()
        {
            if (IsCurrent())
            {
                return true;
            }

            Log.Warning("StringBuilderEx version mismatch. Append was ignored.");
            return false;
        }

        public int Capacity
        {
            get
            {
                if (!IsCurrent())
                {
                    return 0;
                }

                return entry.builder.Capacity;
            }
            set
            {
                if (IsCurrent())
                {
                    entry.builder.Capacity = value;
                }
            }
        }

        public int MaxCapacity
        {
            get
            {
                if (!IsCurrent())
                {
                    return 0;
                }

                return entry.builder.MaxCapacity;
            }
        }

        public int Length
        {
            get
            {
                if (!IsCurrent())
                {
                    return 0;
                }

                return entry.builder.Length;
            }
            set
            {
                if (IsCurrent())
                {
                    entry.builder.Length = value;
                }
            }
        }

        public char this[int index]
        {
            get
            {
                if (!IsCurrent())
                {
                    return '\0';
                }

                return entry.builder[index];
            }
            set
            {
                if (IsCurrent())
                {
                    entry.builder[index] = value;
                }
            }
        }

        public StringBuilder builder
        {
            get
            {
                if (!IsCurrent())
                {
                    return null;
                }

                return entry.builder;
            }
        }

        public StringBuilderEx Append(bool value)
        {
            if (CanAppend())
            {
                entry.builder.Append(value);
            }

            return this;
        }

        public StringBuilderEx Append(byte value)
        {
            if (CanAppend())
            {
                entry.builder.Append(value);
            }

            return this;
        }

        public StringBuilderEx Append(char value)
        {
            if (CanAppend())
            {
                entry.builder.Append(value);
            }

            return this;
        }

        public unsafe StringBuilderEx Append(char* value, int valueCount)
        {
            if (CanAppend())
            {
                entry.builder.Append(value, valueCount);
            }

            return this;
        }

        public StringBuilderEx Append(char value, int repeatCount)
        {
            if (CanAppend())
            {
                entry.builder.Append(value, repeatCount);
            }

            return this;
        }

        public StringBuilderEx Append(char[] value)
        {
            if (CanAppend())
            {
                entry.builder.Append(value);
            }

            return this;
        }

        public StringBuilderEx Append(char[] value, int startIndex, int charCount)
        {
            if (CanAppend())
            {
                entry.builder.Append(value, startIndex, charCount);
            }

            return this;
        }

        public StringBuilderEx Append(decimal value)
        {
            if (CanAppend())
            {
                entry.builder.Append(value);
            }

            return this;
        }

        public StringBuilderEx Append(double value)
        {
            if (CanAppend())
            {
                entry.builder.Append(value);
            }

            return this;
        }

        public StringBuilderEx Append(short value)
        {
            if (CanAppend())
            {
                entry.builder.Append(value);
            }

            return this;
        }

        public StringBuilderEx Append(int value)
        {
            if (CanAppend())
            {
                entry.builder.Append(value);
            }

            return this;
        }

        public StringBuilderEx Append(long value)
        {
            if (CanAppend())
            {
                entry.builder.Append(value);
            }

            return this;
        }

        public StringBuilderEx Append(object value)
        {
            if (CanAppend())
            {
                entry.builder.Append(value);
            }

            return this;
        }

        public StringBuilderEx Append(sbyte value)
        {
            if (CanAppend())
            {
                entry.builder.Append(value);
            }

            return this;
        }

        public StringBuilderEx Append(float value)
        {
            if (CanAppend())
            {
                entry.builder.Append(value);
            }

            return this;
        }

        public StringBuilderEx Append(string value)
        {
            if (CanAppend())
            {
                entry.builder.Append(value);
            }

            return this;
        }

        public StringBuilderEx Append(string value, int startIndex, int count)
        {
            if (CanAppend())
            {
                entry.builder.Append(value, startIndex, count);
            }

            return this;
        }

        public StringBuilderEx Append(StringBuilder value)
        {
            if (CanAppend())
            {
                entry.builder.Append(value);
            }

            return this;
        }

        public StringBuilderEx Append(ushort value)
        {
            if (CanAppend())
            {
                entry.builder.Append(value);
            }

            return this;
        }

        public StringBuilderEx Append(uint value)
        {
            if (CanAppend())
            {
                entry.builder.Append(value);
            }

            return this;
        }

        public StringBuilderEx Append(ulong value)
        {
            if (CanAppend())
            {
                entry.builder.Append(value);
            }

            return this;
        }

        [JetBrains.Annotations.StringFormatMethod("format")]
        public StringBuilderEx AppendFormat(string format, object arg0)
        {
            if (CanAppend())
            {
                entry.builder.AppendFormat(format, arg0);
            }

            return this;
        }

        [JetBrains.Annotations.StringFormatMethod("format")]
        public StringBuilderEx AppendFormat(string format, object arg0, object arg1)
        {
            if (CanAppend())
            {
                entry.builder.AppendFormat(format, arg0, arg1);
            }

            return this;
        }

        [JetBrains.Annotations.StringFormatMethod("format")]
        public StringBuilderEx AppendFormat(string format, object arg0, object arg1, object arg2)
        {
            if (CanAppend())
            {
                entry.builder.AppendFormat(format, arg0, arg1, arg2);
            }

            return this;
        }

        [JetBrains.Annotations.StringFormatMethod("format")]
        public StringBuilderEx AppendFormat(string format, params object[] args)
        {
            if (CanAppend())
            {
                entry.builder.AppendFormat(format, args);
            }

            return this;
        }

        [JetBrains.Annotations.StringFormatMethod("format")]
        public StringBuilderEx AppendFormat(IFormatProvider provider, string format, object arg0)
        {
            if (CanAppend())
            {
                entry.builder.AppendFormat(provider, format, arg0);
            }

            return this;
        }

        [JetBrains.Annotations.StringFormatMethod("format")]
        public StringBuilderEx AppendFormat(IFormatProvider provider, string format, object arg0, object arg1)
        {
            if (CanAppend())
            {
                entry.builder.AppendFormat(provider, format, arg0, arg1);
            }

            return this;
        }

        [JetBrains.Annotations.StringFormatMethod("format")]
        public StringBuilderEx AppendFormat(IFormatProvider provider, string format, object arg0, object arg1, object arg2)
        {
            if (CanAppend())
            {
                entry.builder.AppendFormat(provider, format, arg0, arg1, arg2);
            }

            return this;
        }

        [JetBrains.Annotations.StringFormatMethod("format")]
        public StringBuilderEx AppendFormat(IFormatProvider provider, string format, params object[] args)
        {
            if (CanAppend())
            {
                entry.builder.AppendFormat(provider, format, args);
            }

            return this;
        }

        public StringBuilderEx AppendLine()
        {
            if (CanAppend())
            {
                entry.builder.AppendLine();
            }

            return this;
        }

        public StringBuilderEx AppendLine(string value)
        {
            if (CanAppend())
            {
                entry.builder.AppendLine(value);
            }

            return this;
        }

        public StringBuilderEx Clear()
        {
            if (IsCurrent())
            {
                entry.builder.Clear();
            }

            return this;
        }

        public void CopyTo(int sourceIndex, char[] destination, int destinationIndex, int count)
        {
            if (IsCurrent())
            {
                entry.builder.CopyTo(sourceIndex, destination, destinationIndex, count);
            }
        }

        public int EnsureCapacity(int capacity)
        {
            if (!IsCurrent())
            {
                return 0;
            }

            return entry.builder.EnsureCapacity(capacity);
        }

        public bool Equals(StringBuilder sb)
        {
            if (!IsCurrent())
            {
                return false;
            }

            return entry.builder.Equals(sb);
        }

        public StringBuilderEx Insert(int index, bool value)
        {
            if (IsCurrent())
            {
                entry.builder.Insert(index, value);
            }

            return this;
        }

        public StringBuilderEx Insert(int index, byte value)
        {
            if (IsCurrent())
            {
                entry.builder.Insert(index, value);
            }

            return this;
        }

        public StringBuilderEx Insert(int index, char value)
        {
            if (IsCurrent())
            {
                entry.builder.Insert(index, value);
            }

            return this;
        }

        public StringBuilderEx Insert(int index, char[] value)
        {
            if (IsCurrent())
            {
                entry.builder.Insert(index, value);
            }

            return this;
        }

        public StringBuilderEx Insert(int index, char[] value, int startIndex, int charCount)
        {
            if (IsCurrent())
            {
                entry.builder.Insert(index, value, startIndex, charCount);
            }

            return this;
        }

        public StringBuilderEx Insert(int index, decimal value)
        {
            if (IsCurrent())
            {
                entry.builder.Insert(index, value);
            }

            return this;
        }

        public StringBuilderEx Insert(int index, double value)
        {
            if (IsCurrent())
            {
                entry.builder.Insert(index, value);
            }

            return this;
        }

        public StringBuilderEx Insert(int index, short value)
        {
            if (IsCurrent())
            {
                entry.builder.Insert(index, value);
            }

            return this;
        }

        public StringBuilderEx Insert(int index, int value)
        {
            if (IsCurrent())
            {
                entry.builder.Insert(index, value);
            }

            return this;
        }

        public StringBuilderEx Insert(int index, long value)
        {
            if (IsCurrent())
            {
                entry.builder.Insert(index, value);
            }

            return this;
        }

        public StringBuilderEx Insert(int index, object value)
        {
            if (IsCurrent())
            {
                entry.builder.Insert(index, value);
            }

            return this;
        }

        public StringBuilderEx Insert(int index, sbyte value)
        {
            if (IsCurrent())
            {
                entry.builder.Insert(index, value);
            }

            return this;
        }

        public StringBuilderEx Insert(int index, float value)
        {
            if (IsCurrent())
            {
                entry.builder.Insert(index, value);
            }

            return this;
        }

        public StringBuilderEx Insert(int index, string value)
        {
            if (IsCurrent())
            {
                entry.builder.Insert(index, value);
            }

            return this;
        }

        public StringBuilderEx Insert(int index, string value, int count)
        {
            if (IsCurrent())
            {
                entry.builder.Insert(index, value, count);
            }

            return this;
        }

        public StringBuilderEx Insert(int index, ushort value)
        {
            if (IsCurrent())
            {
                entry.builder.Insert(index, value);
            }

            return this;
        }

        public StringBuilderEx Insert(int index, uint value)
        {
            if (IsCurrent())
            {
                entry.builder.Insert(index, value);
            }

            return this;
        }

        public StringBuilderEx Insert(int index, ulong value)
        {
            if (IsCurrent())
            {
                entry.builder.Insert(index, value);
            }

            return this;
        }

        public StringBuilderEx Remove(int startIndex, int length)
        {
            if (IsCurrent())
            {
                entry.builder.Remove(startIndex, length);
            }

            return this;
        }

        public StringBuilderEx Replace(char oldChar, char newChar)
        {
            if (IsCurrent())
            {
                entry.builder.Replace(oldChar, newChar);
            }

            return this;
        }

        public StringBuilderEx Replace(char oldChar, char newChar, int startIndex, int count)
        {
            if (IsCurrent())
            {
                entry.builder.Replace(oldChar, newChar, startIndex, count);
            }

            return this;
        }

        public StringBuilderEx Replace(string oldValue, string newValue)
        {
            if (IsCurrent())
            {
                entry.builder.Replace(oldValue, newValue);
            }

            return this;
        }

        public StringBuilderEx Replace(string oldValue, string newValue, int startIndex, int count)
        {
            if (IsCurrent())
            {
                entry.builder.Replace(oldValue, newValue, startIndex, count);
            }

            return this;
        }

        public override string ToString()
        {
            if (!IsCurrent())
            {
                return string.Empty;
            }

            return entry.builder.ToString();
        }

        public string ToString(int startIndex, int length)
        {
            if (!IsCurrent())
            {
                return string.Empty;
            }

            return entry.builder.ToString(startIndex, length);
        }

        public void Dispose()
        {
            if (entry == null)
            {
                return;
            }

            entry.Release(version);
        }

        private sealed class Entry : IReference
        {
            internal readonly StringBuilder builder;
            internal int version;
            internal bool isUsing;
            internal bool fromPool;

            public Entry()
            {
                builder = new StringBuilder();
            }

            public Entry(int capacity)
            {
                builder = new StringBuilder(capacity);
            }

            public Entry(string value)
            {
                builder = new StringBuilder(value);
            }

            public Entry(string value, int capacity)
            {
                builder = new StringBuilder(value, capacity);
            }

            public Entry(string value, int startIndex, int length, int capacity)
            {
                builder = new StringBuilder(value, startIndex, length, capacity);
            }

            public Entry(int capacity, int maxCapacity)
            {
                builder = new StringBuilder(capacity, maxCapacity);
            }

            public void Clear()
            {
                isUsing = false;
                builder.Clear();
            }

            internal bool IsCurrent(int currentVersion)
            {
                return isUsing && version == currentVersion;
            }

            public void Release(int releaseVersion)
            {
                if (!IsCurrent(releaseVersion))
                {
                    return;
                }

                isUsing = false;
                if (fromPool)
                {
                    // 容量超限时不回池：让 builder 连同被撑大的 chunk 一起被 GC 回收。
                    // 若照常回池，这些大 buffer 会常驻池中并被后续 Get 反复复用。
                    if (builder.Capacity > MaxPooledCapacity)
                    {
                        return;
                    }

                    ReferencePool.Release(this);
                }
                else
                {
                    builder.Clear();
                }
            }
        }
    }
}
