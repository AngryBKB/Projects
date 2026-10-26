using System;

namespace Examples
{
    public class LRandom
    {
        private readonly Random random;

        public LRandom(int seed)
        {
            random = new Random(seed);
        }
        
        public int Next()
        {
            return random.Next();
        }

        public int Next(int minValue, int maxValue)
        {
            return random.Next(minValue, maxValue);
        }

        public bool NextBool()
        {
            return random.Next(2) == 1;
        }

        public LFloat NextFloat01()
        {
            return new LFloat(random.Next(0, 1001));
        }
        
        public LFloat NextFloat()
        {
            var n = random.Next(0, int.MaxValue / LFloat.Precision);
            return new LFloat(n * LFloat.Precision);
        }

        public LVector3 InSphere()
        {
            LVector3 pos = new LVector3
            {
                x = new LFloat(random.Next(-1000, 1001)),
                y = new LFloat(random.Next(-1000, 1001)),
                z = new LFloat(random.Next(-1000, 1001))
            };

            return pos;
        }
        
        public LVector2 InCircle()
        {
            LVector2 pos;
            pos.x = new LFloat(random.Next(-1000, 1001));
            pos.y = new LFloat(random.Next(-1000, 1001));

            return pos;
        }
    }
}