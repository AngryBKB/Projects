using System;
using System.Runtime.CompilerServices;

namespace Examples
{
    [Serializable]
    public partial struct LVector3
    {
        public LFloat x;
        public LFloat y;
        public LFloat z;

        private static readonly LVector3 zeroVector = new LVector3(0, 0, 0);
        private static readonly LVector3 oneVector = new LVector3(1, 1, 1);
        private static readonly LVector3 upVector = new LVector3(0, 1, 0);
        private static readonly LVector3 downVector = new LVector3(0, -1, 0);
        private static readonly LVector3 leftVector = new LVector3(-1, 0, 0);
        private static readonly LVector3 rightVector = new LVector3(1, 0, 0);
        private static readonly LVector3 forwardVector = new LVector3(0, 0, 1);
        private static readonly LVector3 backVector = new LVector3(0, 0, -1);

        public static LVector3 zero
        {
            [MethodImpl((MethodImplOptions)256)]
            get { return zeroVector; }
        }

        public static LVector3 one
        {
            [MethodImpl((MethodImplOptions)256)]
            get { return oneVector; }
        }

        public static LVector3 up
        {
            [MethodImpl((MethodImplOptions)256)]
            get { return upVector; }
        }

        public static LVector3 down
        {
            [MethodImpl((MethodImplOptions)256)]
            get { return downVector; }
        }

        public static LVector3 left
        {
            [MethodImpl((MethodImplOptions)256)]
            get { return leftVector; }
        }

        public static LVector3 right
        {
            [MethodImpl((MethodImplOptions)256)]
            get { return rightVector; }
        }

        public static LVector3 forward
        {
            [MethodImpl((MethodImplOptions)256)]
            get { return forwardVector; }
        }

        public static LVector3 back
        {
            [MethodImpl((MethodImplOptions)256)]
            get { return backVector; }
        }

        [MethodImpl((MethodImplOptions)256)]
        public LVector3(LFloat x)
        {
            this.x = x;
            y = 0;
            z = 0;
        }

        [MethodImpl((MethodImplOptions)256)]
        public LVector3(LFloat x, LFloat y)
        {
            this.x = x;
            this.y = y;
            z = 0;
        }

        [MethodImpl((MethodImplOptions)256)]
        public LVector3(LFloat x, LFloat y, LFloat z)
        {
            this.x = x;
            this.y = y;
            this.z = z;
        }

        [MethodImpl((MethodImplOptions)256)]
        public static LVector3 Lerp(LVector3 a, LVector3 b, LFloat t)
        {
            t = LMath.Clamp01(t);
            return new LVector3(a.x + (b.x - a.x) * t, a.y + (b.y - a.y) * t, a.z + (b.z - a.z) * t);
        }

        [MethodImpl((MethodImplOptions)256)]
        public static LVector3 LerpUnclamped(LVector3 a, LVector3 b, LFloat t)
        {
            return new LVector3(a.x + (b.x - a.x) * t, a.y + (b.y - a.y) * t, a.z + (b.z - a.z) * t);
        }

        [MethodImpl((MethodImplOptions)256)]
        public static LVector3 Normalize(LVector3 value)
        {
            var num = Magnitude(value);
            return num > LFloat.epsilon ? value / num : zero;
        }

        [MethodImpl((MethodImplOptions)256)]
        public void Normalize()
        {
            var num = Magnitude(this);
            if (num > LFloat.epsilon)
            {
                this /= num;
            }
            else
            {
                this = zero;
            }
        }

        public LVector3 normalized
        {
            [MethodImpl((MethodImplOptions)256)]
            get { return Normalize(this); }
        }

        [MethodImpl((MethodImplOptions)256)]
        public static LFloat Magnitude(LVector3 vector)
        {
            return LMath.Sqrt(vector.x * vector.x + vector.y * vector.y + vector.z * vector.z);
        }

        public LFloat magnitude
        {
            [MethodImpl((MethodImplOptions)256)]
            get { return LMath.Sqrt(x * x + y * y + z * z); }
        }

        [MethodImpl((MethodImplOptions)256)]
        public static LVector3 ClampMagnitude(LVector3 vector, LFloat maxLength)
        {
            var sqrMagnitude = vector.sqrMagnitude;
            if (sqrMagnitude <= maxLength * maxLength)
            {
                return vector;
            }
            
            var num1 = LMath.Sqrt(sqrMagnitude);
            var num2 = vector.x / num1;
            var num3 = vector.y / num1;
            var num4 = vector.z / num1;
            return new LVector3(num2 * maxLength, num3 * maxLength, num4 * maxLength);
        }

        [MethodImpl((MethodImplOptions)256)]
        public static LFloat SqrMagnitude(LVector3 vector)
        {
            return vector.x * vector.x + vector.y * vector.y + vector.z * vector.z;
        }

        public LFloat sqrMagnitude
        {
            [MethodImpl((MethodImplOptions)256)]
            get { return x * x + y * y + z * z; }
        }

        [MethodImpl((MethodImplOptions)256)]
        public static LFloat Distance(LVector3 a, LVector3 b)
        {
            var num1 = a.x - b.x;
            var num2 = a.y - b.y;
            var num3 = a.z - b.z;
            return LMath.Sqrt(num1 * num1 + num2 * num2 + num3 * num3);
        }

        [MethodImpl((MethodImplOptions)256)]
        public static LVector3 operator +(LVector3 a, LVector3 b)
        {
            return new LVector3(a.x + b.x, a.y + b.y, a.z + b.z);
        }

        [MethodImpl((MethodImplOptions)256)]
        public static LVector3 operator -(LVector3 a, LVector3 b)
        {
            return new LVector3(a.x - b.x, a.y - b.y, a.z - b.z);
        }

        [MethodImpl((MethodImplOptions)256)]
        public static LVector3 operator *(LVector3 a, LVector3 b)
        {
            return new LVector3(a.x * b.x, a.y * b.y, a.z * b.z);
        }

        [MethodImpl((MethodImplOptions)256)]
        public static LVector3 operator /(LVector3 a, LVector3 b)
        {
            return new LVector3(a.x / b.x, a.y / b.y, a.z / b.z);
        }

        [MethodImpl((MethodImplOptions)256)]
        public static LVector3 operator +(LVector3 a, LFloat b)
        {
            return new LVector3(a.x + b, a.y + b, a.z + b);
        }

        [MethodImpl((MethodImplOptions)256)]
        public static LVector3 operator -(LVector3 a, LFloat b)
        {
            return new LVector3(a.x - b, a.y - b, a.z - b);
        }

        [MethodImpl((MethodImplOptions)256)]
        public static LVector3 operator *(LVector3 a, LFloat b)
        {
            return new LVector3(a.x * b, a.y * b, a.z * b);
        }

        [MethodImpl((MethodImplOptions)256)]
        public static LVector3 operator /(LVector3 a, LFloat b)
        {
            return new LVector3(a.x / b, a.y / b, a.z / b);
        }

        [MethodImpl((MethodImplOptions)256)]
        public static LVector3 operator +(LVector3 a, int b)
        {
            return new LVector3(a.x + b, a.y + b, a.z + b);
        }

        [MethodImpl((MethodImplOptions)256)]
        public static LVector3 operator -(LVector3 a, int b)
        {
            return new LVector3(a.x - b, a.y - b, a.z - b);
        }

        [MethodImpl((MethodImplOptions)256)]
        public static LVector3 operator *(LVector3 a, int b)
        {
            return new LVector3(a.x * b, a.y * b, a.z * b);
        }

        [MethodImpl((MethodImplOptions)256)]
        public static LVector3 operator /(LVector3 a, int b)
        {
            return new LVector3(a.x / b, a.y / b, a.z / b);
        }

        [MethodImpl((MethodImplOptions)256)]
        public static bool operator ==(LVector3 lhs, LVector3 rhs)
        {
            var num1 = lhs.x - rhs.x;
            var num2 = lhs.y - rhs.y;
            var num3 = lhs.z - rhs.z;
            return num1 * num1 + num2 * num2 + num3 * num3 < LFloat.epsilon;
        }

        [MethodImpl((MethodImplOptions)256)]
        public static bool operator !=(LVector3 lhs, LVector3 rhs)
        {
            return !(lhs == rhs);
        }

        [MethodImpl((MethodImplOptions)256)]
        public bool Equals(LVector3 other)
        {
            return x == other.x && y == other.y && z == other.z;
        }

        [MethodImpl((MethodImplOptions)256)]
        public override bool Equals(object obj)
        {
            return obj is LVector3 other && Equals(other);
        }

        [MethodImpl((MethodImplOptions)256)]
        public override int GetHashCode()
        {
            return x.GetHashCode() ^ y.GetHashCode() << 2 ^ z.GetHashCode() >> 2;
        }

#if !Server
        [MethodImpl((MethodImplOptions)256)]
        public UnityEngine.Vector3 ToVector3()
        {
            return new UnityEngine.Vector3(x, y, z);
        }
#endif

        [MethodImpl((MethodImplOptions)256)]
        public override string ToString()
        {
            return string.Format("({0}, {1}, {2})", x, y, z);
        }
    }
}