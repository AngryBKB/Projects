using System;
using System.Runtime.CompilerServices;

namespace Examples
{
    [Serializable]
    public partial struct LFloat : IEquatable<LFloat>, IComparable<LFloat>
    {
#if !Server
        [UnityEngine.SerializeField]
#endif
        private int value;

        public const int Precision = 1000;
        public const float PrecisionFactor = 0.001f;
        private static readonly LFloat epsilonLFloat = new LFloat(1);
        private static readonly LFloat zeroLFloat = new LFloat(0);
        private static readonly LFloat oneLFloat = new LFloat(1000);

        public static LFloat epsilon
        {
            [MethodImpl((MethodImplOptions)256)]
            get
            {
                return epsilonLFloat;
            }
        }

        public static LFloat zero
        {
            [MethodImpl((MethodImplOptions)256)]
            get
            {
                return zeroLFloat;
            }
        }

        public static LFloat one
        {
            [MethodImpl((MethodImplOptions)256)]
            get
            {
                return oneLFloat;
            }
        }

        [MethodImpl((MethodImplOptions)256)]
        public LFloat(int value)
        {
            this.value = value;
        }

        public LFloat abs
        {
            [MethodImpl((MethodImplOptions)256)]
            get
            {
                var v = value >= 0 ? value : -value;
                return new LFloat(v);
            }
        }

        [MethodImpl((MethodImplOptions)256)]
        public static LFloat Abs(LFloat f)
        {
            var v = f.value >= 0 ? f.value : -f.value;
            return new LFloat(v);
        }

        [MethodImpl((MethodImplOptions)256)]
        public int GetRaw()
        {
            return value;
        }

        [MethodImpl((MethodImplOptions)256)]
        public static LFloat operator +(LFloat left, LFloat right)
        {
            return new LFloat(left.value + right.value);
        }

        [MethodImpl((MethodImplOptions)256)]
        public static LFloat operator -(LFloat left, LFloat right)
        {
            return new LFloat(left.value - right.value);
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public static LFloat operator *(LFloat left, LFloat right)
        {
            var temp = (long)left.value * right.value;
            return new LFloat((int)(temp / Precision));
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public static LFloat operator /(LFloat left, LFloat right)
        {
            var temp = (long)left.value * Precision / right.value;
            return new LFloat((int)temp);
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public static bool operator <(LFloat left, LFloat right)
        {
            return left.value < right.value;
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public static bool operator >(LFloat left, LFloat right)
        {
            return left.value > right.value;
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public static bool operator <=(LFloat left, LFloat right)
        {
            return left.value <= right.value;
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public static bool operator >=(LFloat left, LFloat right)
        {
            return left.value >= right.value;
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public static bool operator ==(LFloat left, LFloat right)
        {
            return left.value == right.value;
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public static bool operator !=(LFloat left, LFloat right)
        {
            return left.value != right.value;
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public static LFloat operator +(LFloat left, int right)
        {
            return new LFloat(left.value + right * Precision);
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public static LFloat operator -(LFloat left, int right)
        {
            return new LFloat(left.value - right * Precision);
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public static LFloat operator *(LFloat left, int right)
        {
            var temp = (long)left.value * (right * Precision);
            return new LFloat((int)(temp / Precision));
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public static LFloat operator /(LFloat left, int right)
        {
            var temp = (long)left.value * Precision / (right * Precision);
            return new LFloat((int)temp);
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public static bool operator <(LFloat left, int right)
        {
            return left.value < right * Precision;
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public static bool operator >(LFloat left, int right)
        {
            return left.value > right * Precision;
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public static bool operator <=(LFloat left, int right)
        {
            return left.value <= right * Precision;
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public static bool operator >=(LFloat left, int right)
        {
            return left.value >= right * Precision;
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public static bool operator ==(LFloat left, int right)
        {
            return left.value == right * Precision;
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public static bool operator !=(LFloat left, int right)
        {
            return left.value != right * Precision;
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public static LFloat operator +(int left, LFloat right)
        {
            return new LFloat(left * Precision + right.value);
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public static LFloat operator -(int left, LFloat right)
        {
            return new LFloat(left * Precision - right.value);
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public static LFloat operator *(int left, LFloat right)
        {
            var temp = (long)left * Precision * right.value;
            return new LFloat((int)(temp / Precision));
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public static LFloat operator /(int left, LFloat right)
        {
            var temp = (long)left * Precision * Precision / right.value;
            return new LFloat((int)temp);
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public static bool operator <(int left, LFloat right)
        {
            return left * Precision < right.value;
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public static bool operator >(int left, LFloat right)
        {
            return left * Precision > right.value;
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public static bool operator <=(int left, LFloat right)
        {
            return left * Precision <= right.value;
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public static bool operator >=(int left, LFloat right)
        {
            return left * Precision >= right.value;
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public static bool operator ==(int left, LFloat right)
        {
            return left * Precision == right.value;
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public static bool operator !=(int left, LFloat right)
        {
            return left * Precision != right.value;
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public static implicit operator LFloat(short value)
        {
            return new LFloat(value * Precision);
        }

        [MethodImpl((MethodImplOptions)256)]
        public static implicit operator LFloat(int value)
        {
            return new LFloat(value * Precision);
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public static implicit operator int(LFloat value)
        {
            return value.value / Precision;
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public static implicit operator LFloat(float value)
        {
            return new LFloat((int)(value * Precision));
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public static implicit operator LFloat(double value)
        {
            return new LFloat((int)(value * Precision));
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public static implicit operator float(LFloat value)
        {
            return value.value * PrecisionFactor;
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public static implicit operator double(LFloat value)
        {
            return value.value * PrecisionFactor;
        }

        [MethodImpl((MethodImplOptions)256)]
        public override bool Equals(object obj)
        {
            return obj is LFloat f && f.value == value;
        }

        [MethodImpl((MethodImplOptions)256)]
        public bool Equals(LFloat other)
        {
            return other.value == value;
        }

        [MethodImpl((MethodImplOptions)256)]
        public int CompareTo(LFloat other)
        {
            return value.CompareTo(other.value);
        }

        [MethodImpl((MethodImplOptions)256)]
        public override int GetHashCode()
        {
            return value;
        }

        [MethodImpl((MethodImplOptions)256)]
        public readonly float ToFloat()
        {
            return value * PrecisionFactor;
        }

        [MethodImpl((MethodImplOptions)256)]
        public override string ToString()
        {
            return ToFloat().ToString(System.Globalization.CultureInfo.InvariantCulture);
        }
    }
}