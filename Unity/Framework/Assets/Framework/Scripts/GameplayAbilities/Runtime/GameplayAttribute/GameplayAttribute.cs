using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Framework.GameplayAbilities
{
    [Serializable]
    public struct GameplayAttribute : IEquatable<GameplayAttribute>
    {
        [SerializeField]
        private string attributeSetClass;

        [SerializeField]
        private string attribute;

        private static readonly GameplayAttribute emptyAttribute = new GameplayAttribute();

        public static GameplayAttribute empty
        {
            [MethodImpl((MethodImplOptions)256)]
            get
            {
                return emptyAttribute;
            }
        }
       
        public GameplayAttribute(string attributeSetClass, string attribute)
        {
            this.attributeSetClass = attributeSetClass;
            this.attribute = attribute;
        }

        [MethodImpl((MethodImplOptions)256)]
        public readonly bool IsValid()
        {
            return !string.IsNullOrEmpty(attributeSetClass) && !string.IsNullOrEmpty(attribute);
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public readonly string GetAttributeSetClass()
        {
            return attributeSetClass;
        }

        [MethodImpl((MethodImplOptions)256)]
        public readonly string GetAttribute()
        {
            return attribute;
        }

        [MethodImpl((MethodImplOptions)256)]
        public readonly string GetName()
        {
            if (IsValid())
            {
                return string.Format("{0}.{1}", attributeSetClass, attribute);
            }
            
            return "None";
        }

        [MethodImpl((MethodImplOptions)256)]
        public readonly override bool Equals(object obj)
        {
            return obj is GameplayAttribute other && Equals(other);
        }

        [MethodImpl((MethodImplOptions)256)]
        public readonly bool Equals(GameplayAttribute other)
        {
            return string.Equals(attributeSetClass, other.attributeSetClass, StringComparison.CurrentCulture) && string.Equals(attribute, other.attribute, StringComparison.CurrentCulture);
        }

        [MethodImpl((MethodImplOptions)256)]
        public static bool operator ==(GameplayAttribute left, GameplayAttribute right)
        {
            return string.Equals(left.attributeSetClass, right.attributeSetClass, StringComparison.CurrentCulture) && string.Equals(left.attribute, right.attribute, StringComparison.CurrentCulture);
        }

        [MethodImpl((MethodImplOptions)256)]
        public static bool operator !=(GameplayAttribute left, GameplayAttribute right)
        {
            return !(left == right);
        }

        public readonly override int GetHashCode()
        {
            var isNull1 = string.IsNullOrEmpty(attributeSetClass);
            var isNull2 = string.IsNullOrEmpty(attribute);
            if (isNull1 && isNull2)
            {
                return 0;
            }

            if (isNull1)
            {
                return attribute.GetHashCode();
            }

            if (isNull2)
            {
                return attributeSetClass.GetHashCode();
            }

            return HashCode.Combine(attributeSetClass.GetHashCode(), attribute.GetHashCode());
        }

        [MethodImpl((MethodImplOptions)256)]
        public readonly override string ToString()
        {
            return GetName();
        }

        public static readonly Comparer comparer = new Comparer();
        public class Comparer : IEqualityComparer<GameplayAttribute>
        {
            public bool Equals(GameplayAttribute x, GameplayAttribute y)
            {
                return x.Equals(y);
            }

            public int GetHashCode(GameplayAttribute attribute)
            {
                return attribute.GetHashCode();
            }
        }
    }
}