using System;
using System.Runtime.CompilerServices;

namespace Examples
{
    [Serializable]
    public partial struct LVector2
    {
        public LFloat x;
        public LFloat y;

        private static readonly LVector2 zeroVector = new LVector2(0, 0);
        private static readonly LVector2 oneVector = new LVector2(1, 1);
        private static readonly LVector2 upVector = new LVector2(0, 1);
        private static readonly LVector2 downVector = new LVector2(0, -1);
        private static readonly LVector2 leftVector = new LVector2(-1, 0);
        private static readonly LVector2 rightVector = new LVector2(1, 0);

        public static LVector2 zero
        {
            [MethodImpl((MethodImplOptions)256)]
            get { return zeroVector; }
        }

        public static LVector2 one
        {
            [MethodImpl((MethodImplOptions)256)]
            get { return oneVector; }
        }

        public static LVector2 up
        {
            [MethodImpl((MethodImplOptions)256)]
            get { return upVector; }
        }

        public static LVector2 down
        {
            [MethodImpl((MethodImplOptions)256)]
            get { return downVector; }
        }

        public static LVector2 left
        {
            [MethodImpl((MethodImplOptions)256)]
            get { return leftVector; }
        }

        public static LVector2 right
        {
            [MethodImpl((MethodImplOptions)256)]
            get { return rightVector; }
        }

        [MethodImpl((MethodImplOptions)256)]
        public LVector2(LFloat x)
        {
            this.x = x;
            y = 0;
        }

        [MethodImpl((MethodImplOptions)256)]
        public LVector2(LFloat x, LFloat y)
        {
            this.x = x;
            this.y = y;
        }
  

        [MethodImpl((MethodImplOptions)256)]
        public static LVector2 Lerp(LVector2 a, LVector2 b, LFloat t)
        {
            t = LMath.Clamp01(t);
            return new LVector2(a.x + (b.x - a.x) * t, a.y + (b.y - a.y) * t);
        }

        [MethodImpl((MethodImplOptions)256)]
        public static LVector2 LerpUnclamped(LVector2 a, LVector2 b, LFloat t)
        {
            return new LVector2(a.x + (b.x - a.x) * t, a.y + (b.y - a.y) * t);
        }

        [MethodImpl((MethodImplOptions)256)]
        public static LVector2 Normalize(LVector2 value)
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

        public LVector2 normalized
        {
            [MethodImpl((MethodImplOptions)256)]
            get { return Normalize(this); }
        }

        [MethodImpl((MethodImplOptions)256)]
        public static LFloat Magnitude(LVector2 vector)
        {
            return LMath.Sqrt(vector.x * vector.x + vector.y * vector.y);
        }

        public LFloat magnitude
        {
            [MethodImpl((MethodImplOptions)256)]
            get { return LMath.Sqrt(x * x + y * y); }
        }

        [MethodImpl((MethodImplOptions)256)]
        public static LVector2 ClampMagnitude(LVector2 vector, LFloat maxLength)
        {
            var sqrMagnitude = vector.sqrMagnitude;
            if (sqrMagnitude <= maxLength * maxLength)
            {
                return vector;
            }
            
            var num1 = LMath.Sqrt(sqrMagnitude);
            var num2 = vector.x / num1;
            var num3 = vector.y / num1;
            return new LVector2(num2 * maxLength, num3 * maxLength);
        }

        [MethodImpl((MethodImplOptions)256)]
        public static LFloat SqrMagnitude(LVector2 vector)
        {
            return vector.x * vector.x + vector.y * vector.y;
        }

        public LFloat sqrMagnitude
        {
            [MethodImpl((MethodImplOptions)256)]
            get { return x * x + y * y; }
        }

        [MethodImpl((MethodImplOptions)256)]
        public static LFloat Distance(LVector2 a, LVector2 b)
        {
            var num1 = a.x - b.x;
            var num2 = a.y - b.y;
            return LMath.Sqrt(num1 * num1 + num2 * num2);
        }

        [MethodImpl((MethodImplOptions)256)]
        public static LVector2 operator +(LVector2 a, LVector2 b)
        {
            return new LVector2(a.x + b.x, a.y + b.y);
        }

        [MethodImpl((MethodImplOptions)256)]
        public static LVector2 operator -(LVector2 a, LVector2 b)
        {
            return new LVector2(a.x - b.x, a.y - b.y);
        }

        [MethodImpl((MethodImplOptions)256)]
        public static LVector2 operator *(LVector2 a, LVector2 b)
        {
            return new LVector2(a.x * b.x, a.y * b.y);
        }

        [MethodImpl((MethodImplOptions)256)]
        public static LVector2 operator /(LVector2 a, LVector2 b)
        {
            return new LVector2(a.x / b.x, a.y / b.y);
        }

        [MethodImpl((MethodImplOptions)256)]
        public static LVector2 operator +(LVector2 a, LFloat b)
        {
            return new LVector2(a.x + b, a.y + b);
        }

        [MethodImpl((MethodImplOptions)256)]
        public static LVector2 operator -(LVector2 a, LFloat b)
        {
            return new LVector2(a.x - b, a.y - b);
        }

        [MethodImpl((MethodImplOptions)256)]
        public static LVector2 operator *(LVector2 a, LFloat b)
        {
            return new LVector2(a.x * b, a.y * b);
        }

        [MethodImpl((MethodImplOptions)256)]
        public static LVector2 operator /(LVector2 a, LFloat b)
        {
            return new LVector2(a.x / b, a.y / b);
        }

        [MethodImpl((MethodImplOptions)256)]
        public static LVector2 operator +(LVector2 a, int b)
        {
            return new LVector2(a.x + b, a.y + b);
        }

        [MethodImpl((MethodImplOptions)256)]
        public static LVector2 operator -(LVector2 a, int b)
        {
            return new LVector2(a.x - b, a.y - b);
        }

        [MethodImpl((MethodImplOptions)256)]
        public static LVector2 operator *(LVector2 a, int b)
        {
            return new LVector2(a.x * b, a.y * b);
        }

        [MethodImpl((MethodImplOptions)256)]
        public static LVector2 operator /(LVector2 a, int b)
        {
            return new LVector2(a.x / b, a.y / b);
        }

        [MethodImpl((MethodImplOptions)256)]
        public static bool operator ==(LVector2 lhs, LVector2 rhs)
        {
            var num1 = lhs.x - rhs.x;
            var num2 = lhs.y - rhs.y;
            return num1 * num1 + num2 * num2 < LFloat.epsilon;
        }

        [MethodImpl((MethodImplOptions)256)]
        public static bool operator !=(LVector2 lhs, LVector2 rhs)
        {
            return !(lhs == rhs);
        }

        [MethodImpl((MethodImplOptions)256)]
        public bool Equals(LVector2 other)
        {
            return x == other.x && y == other.y;
        }

        [MethodImpl((MethodImplOptions)256)]
        public override bool Equals(object obj)
        {
            return obj is LVector2 other && Equals(other);
        }

        [MethodImpl((MethodImplOptions)256)]
        public override int GetHashCode()
        {
            return x.GetHashCode() ^ y.GetHashCode() << 2;
        }
        
#if !Server
        public UnityEngine.Vector2 ToVector2()
        {
            return new UnityEngine.Vector2(x, y);
        }
#endif
        
        [MethodImpl((MethodImplOptions)256)]
        public override string ToString()
        {
            return string.Format("({0}, {1})", x, y);
        }
    }
}