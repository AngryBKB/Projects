using System.Collections.Generic;

namespace Framework.Battle
{
    public class Property
    {
        public readonly Dictionary<int, Numeric> numerics = new Dictionary<int, Numeric>();

        public void Init()
        {
            numerics.Clear();
        }

        public void AddNumeric(int type, Numeric numeric)
        {
            numerics.Add(type, numeric);
        }

        public void RemoveNumeric(int type)
        {
            numerics.Remove(type);
        }

        public float GetValue(int type)
        {
            if (numerics.TryGetValue(type, out var numeric))
            {
                return numeric.totalValue;
            }

            return 0;
        }
//
//        public void SetValue(int type, float value)
//        {
//            var propertyType = (type >> 16) & 0xffff;
//            var numericType = type & 0xffff;
//            if (numerics.TryGetValue(propertyType, out var numeric))
//            {
//                numeric.SetValue(numericType, value);
//            }
//        }
        
        public void AddValue(int type, float value)
        {
            var propertyType = (type >> 16) & 0xffff;
            if (numerics.TryGetValue(propertyType, out var numeric))
            {
                var numericType = type & 0xffff;
                numeric.AddValue(numericType, value);
            }
        }
        
        public void RemoveValue(int type, float value)
        {
            var propertyType = (type >> 16) & 0xffff;
            if (numerics.TryGetValue(propertyType, out var numeric))
            {
                var numericType = type & 0xffff;
                numeric.RemoveValue(numericType, value);
            }
        }
    }
}