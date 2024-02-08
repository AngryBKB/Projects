using System.Runtime.CompilerServices;

namespace Examples
{
    public class LMath
    {
        [MethodImpl((MethodImplOptions)256)]
        public static LFloat Clamp01(LFloat f)
        {
            if (f < LFloat.zero)
            {
                return LFloat.zero;
            }

            if (f > LFloat.one)
            {
                return LFloat.one;
            }
            
            return f;
        }

        [MethodImpl((MethodImplOptions)256)]
        public static LFloat Sqrt(LFloat f)
        {
            var raw = f.GetRaw();
            if (raw <= 0)
            {
                return LFloat.zero;
            }

            return new LFloat(Sqrt((long)raw * LFloat.Precision));
        }
        
        public static int Sqrt(long a)
        {
            if (a <= 0)
            {
                return 0;
            }

            if (a <= 0xffffffffu)
            {
                return (int) Sqrt32((uint) a);
            }

            return (int) Sqrt64((ulong) a);
        }
        
        public static uint Sqrt32(uint a)
        {
            var num = 0u;
            var num2 = 0u;
            for (int i = 0; i < 16; i++)
            {
                num2 <<= 1;
                num <<= 2;
                num += a >> 30;
                a <<= 2;
                if (num2 < num)
                {
                    num2 += 1u;
                    num -= num2;
                    num2 += 1u;
                }
            }

            return num2 >> 1 & 65535u;
        }

        public static ulong Sqrt64(ulong a)
        {
            var num = 0uL;
            var num2 = 0uL;
            for (int i = 0; i < 32; i++)
            {
                num2 <<= 1;
                num <<= 2;
                num += a >> 62;
                a <<= 2;
                if (num2 < num)
                {
                    num2 += 1uL;
                    num -= num2;
                    num2 += 1uL;
                }
            }

            return num2 >> 1 & 0xffffffffu;
        }

        [MethodImpl((MethodImplOptions)256)]
        public static int Max(int a, int b)
        {
            if (a > b)
            {
                return a;
            }

            return b;
        }

        [MethodImpl((MethodImplOptions)256)]
        public static int Min(int a, int b)
        {
            if (a < b)
            {
                return a;
            }

            return b;
        }

        [MethodImpl((MethodImplOptions)256)]
        public static LFloat Max(LFloat a, LFloat b)
        {
            if (a > b)
            {
                return a;
            }
            
            return b;
        }

        [MethodImpl((MethodImplOptions)256)]
        public static LFloat Abs(LFloat a)
        {
            return LFloat.Abs(a);
        }

        [MethodImpl((MethodImplOptions)256)]
        public static LFloat AbsMax(LFloat a, LFloat b)
        {
            if (Abs(a) > Abs(b))
            {
                return a;
            }
            
            return b;
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public static LFloat AbsMin(LFloat a, LFloat b)
        {
            if (Abs(a) < Abs(b))
            {
                return a;
            }
            
            return b;
        }
    }
}