using System;
using System.Globalization;
using UnityEngine;

namespace Examples
{
    [Serializable]
    public struct Bounds2D : IEquatable<Bounds2D>, IFormattable
    {
        [SerializeField]
        private Vector2 center;
        
        [SerializeField]
        private Vector2 extents;

        public Vector2 Center
        {
            get
            {
                return center;
            }
            set
            {
                center = value;
            }
        }

        public Vector2 Size
        {
            get
            {
                return extents * 2f;
            }
            set
            {
                extents = value * 0.5f;
            }
        }

        public Vector2 Extents
        {
            get
            {
                return extents;
            }
            set
            {
                extents = value;
            }
        }

        public Vector2 Min
        {
            get
            {
                return center - extents;
            }
            set
            {
                SetMin(value);
            }
        }

        public Vector2 Max
        {
            get
            {
                return center + extents;
            }
            set
            {
                SetMax(value);
            }
        }

        public void SetMin(Vector2 min)
        {
            SetMinMax(min, Max);
        }

        public void SetMax(Vector2 max)
        {
            SetMinMax(Min, max);
        }

        public void SetMinMax(Vector2 min, Vector2 max)
        {
            extents = (max - min) * 0.5f;
            center = min + extents;
        }

        public bool Intersects(Bounds2D bounds)
        {
            var min = Min;
            var max = Max;
            var boundsMin = bounds.Min;
            var boundsMax = bounds.Max;
            if (min.x <= boundsMax.x && max.x >= boundsMin.x && min.y <= boundsMax.y && max.y >= boundsMin.y)
            {
                return true;
            }

            return false;
        }

        public bool Contains(Vector2 point)
        {
            var min = Min;
            var max = Max;
            return point.x >= min.x && point.x <= max.x && point.y >= min.y && point.y <= max.y;
        }

        public bool Contains(Bounds2D bounds)
        {
            var min = Min;
            var max = Max;
            var boundsMin = bounds.Min;
            var boundsMax = bounds.Max;
            if (boundsMin.x >= min.x && boundsMax.x <= max.x && boundsMin.y >= min.y && boundsMax.y <= max.y)
            {
                return true;
            }

            return false;
        }

        public Bounds2D(Vector2 center, Vector2 size)
        {
            this.center = center;
            extents = size * 0.5f;
        }

        public override bool Equals(object obj)
        {
            return obj is Bounds2D bounds2D && Equals(bounds2D);
        }

        public override int GetHashCode()
        {
            var hashCode = center.GetHashCode();
            var num = extents.GetHashCode() << 2;
            return hashCode ^ num;
        }

        public bool Equals(Bounds2D other)
        {
            return center.Equals(other.center) && extents.Equals(other.extents);
        }

        public static bool operator ==(Bounds2D left, Bounds2D right)
        {
            return left.Equals(right);
        }

        public static bool operator !=(Bounds2D left, Bounds2D right)
        {
            return !(left == right);
        }

        public override string ToString()
        {
            return ToString(null, null);
        }

        public string ToString(string format)
        {
            return ToString(format, null);
        }

        public string ToString(string format, IFormatProvider formatProvider)
        {
            if (format == null)
            {
                format = "F2";
            }

            if (formatProvider == null)
            {
                formatProvider = CultureInfo.InvariantCulture.NumberFormat;
            }

            return string.Format("Center: {0}, Extents: {1}", center.ToString(format, formatProvider), extents.ToString(format, formatProvider));
        }
    }
}