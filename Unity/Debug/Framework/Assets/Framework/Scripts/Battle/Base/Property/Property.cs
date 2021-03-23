using System.Collections.Generic;

namespace Framework.Battle
{
    public class Property
    {
        private readonly Dictionary<uint, Numeric> numerics = new Dictionary<uint, Numeric>();

        public void Init()
        {
            numerics.Clear();
        }

        public void AddNumeric(uint type, Numeric numeric)
        {
            numerics.Add(type, numeric);
        }

        public void RemoveNumeric(uint type)
        {
            numerics.Remove(type);
        }

        public float GetValue(uint type)
        {
            if (numerics.TryGetValue(type, out var numeric))
            {
                return numeric.total;
            }

            return 0;
        }
//
//        public void SetValue(uint type, float value)
//        {
//            var temp = type & 0xffff0000;
//            if (numerics.TryGetValue(temp, out var numeric))
//            {
//                temp = type & 0x0000ffff;
//                numeric.SetValue(temp, value);
//            }
//        }
        
        public void AddValue(uint type, float value)
        {
            var temp = type & 0xffff0000;
            if (numerics.TryGetValue(temp, out var numeric))
            {
                temp = type & 0x0000ffff;
                numeric.AddValue(temp, value);
            }
        }
        
        public void RemoveValue(uint type, float value)
        {
            var temp = type & 0xffff0000;
            if (numerics.TryGetValue(temp, out var numeric))
            {
                temp = type & 0x0000ffff;
                numeric.RemoveValue(temp, value);
            }
        }
    }
}