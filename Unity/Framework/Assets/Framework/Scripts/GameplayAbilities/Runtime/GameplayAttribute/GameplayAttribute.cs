using System;
using System.Runtime.CompilerServices;
using Framework.Property;
using UnityEngine;

namespace Framework.GameplayAbilities
{
    [CreateAssetMenu(menuName = "GameplayAbilities/GameplayAttribute", fileName = nameof(GameplayAttribute))]
    public class GameplayAttribute : ScriptableObject
    {
        [SerializeField, ReadOnly]
        private AttributeSet attributeSet;

        private AttributeSetClass attributeSetClass = AttributeSetClass.empty;

        private void OnEnable()
        {
            if (attributeSet != null)
            {
                attributeSetClass = new AttributeSetClass(attributeSet.GetType());
            }
        }

        public AttributeSetClass GetAttributeSetClass()
        {
            return attributeSetClass;
        }

#if UNITY_EDITOR
        public void SetAttributeSet(AttributeSet set)
        {
            attributeSet = set;
        }
#endif
    }

    public readonly struct AttributeSetClass
    {
        private readonly Type type;

        private static readonly AttributeSetClass emptyClass = new AttributeSetClass();

        public static AttributeSetClass empty
        {
            [MethodImpl((MethodImplOptions)256)]
            get
            {
                return emptyClass;
            }
        }
        
        public AttributeSetClass(Type type)
        {
            this.type = type;
        }

        [MethodImpl((MethodImplOptions)256)]
        public override bool Equals(object obj)
        {
            return obj is AttributeSetClass attributeSetClass && Equals(attributeSetClass);
        }

        [MethodImpl((MethodImplOptions)256)]
        public override int GetHashCode()
        {
            return type != null ? type.GetHashCode() : 0;
        }

        [MethodImpl((MethodImplOptions)256)]
        public bool Equals(AttributeSetClass other)
        {
            return type == other.type;
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public static bool operator ==(AttributeSetClass left, AttributeSetClass right)
        {
            return left.type == right.type;
        }

        [MethodImpl((MethodImplOptions)256)]
        public static bool operator !=(AttributeSetClass left, AttributeSetClass right)
        {
            return !(left == right);
        }

        [MethodImpl((MethodImplOptions)256)]
        public override string ToString()
        {
            return type != null ? type.FullName : "null";
        }
    }
}