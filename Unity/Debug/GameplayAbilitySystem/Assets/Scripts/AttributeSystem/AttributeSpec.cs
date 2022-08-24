using System;
using System.Collections.Generic;
using UnityEngine;

namespace BattleSystem
{
    [Serializable]
    public class AttributeSpec
    {
        [HideInInspector]
        public AttributeSystem attributeSystem;
        public AttributeScriptableObject attribute;

        public float baseValue;
        public float otherValue;
        public float currentValue;

        public List<AttributeModifier> modifiers = new List<AttributeModifier>();
        
        public readonly AttributeEvent beforeCalculate = new AttributeEvent();
        public readonly AttributeEvent afterCalculate = new AttributeEvent();

        public virtual void Init(AttributeSystem system, AttributeScriptableObject source)
        {
            attributeSystem = system;
            attribute = source;
        }

        public void AddModifier(AttributeModifier other)
        {
            modifiers.Add(other);
            CalculateCurrentValue();
        }

        public void RemoveModifier(AttributeModifier other)
        {
            if (modifiers.Remove(other))
            {
                CalculateCurrentValue();
            }
        }

        public void ReplaceModifier(AttributeModifier before, AttributeModifier after)
        {
            modifiers.Remove(before);
            modifiers.Add(after);
            CalculateCurrentValue();
        }

        protected virtual void CalculateCurrentValue()
        {
            beforeCalculate.Invoke(this);
            InternalCalculateCurrentValue(out _, out _);
            afterCalculate.Invoke(this);
        }

        protected void InternalCalculateCurrentValue(out bool baseOverride, out bool otherOverride)
        {
            var baseAddValue = 0f;
            var baseMulValue = 0f;

            var otherAddValue = 0f;
            var otherMulValue = 0f;

            baseOverride = false;
            otherOverride = false;
            
            foreach (var modifier in modifiers)
            {
                switch (modifier.type)
                {
                    case ModifierType.BaseAdd:
                        if (!baseOverride)
                        {
                            baseAddValue += modifier.value;
                        }
                        break;
                    case ModifierType.OtherAdd:
                        if (!otherOverride)
                        {
                            otherAddValue += modifier.value;
                        }
                        break;
                    case ModifierType.BaseMultiply:
                        if (!baseOverride)
                        {
                            baseMulValue += modifier.value;
                        }
                        break;
                    case ModifierType.OtherMultiply:
                        if (!otherOverride)
                        {
                            otherMulValue += modifier.value;
                        }
                        break;
                    case ModifierType.BaseOverride:
                        if (!baseOverride)
                        {
                            baseAddValue = modifier.value;
                            baseMulValue = 0;
                            baseOverride = true;
                        }
                        break;
                    case ModifierType.OtherOverride :
                        if (!otherOverride)
                        {
                            otherAddValue = modifier.value;
                            otherMulValue = 0f;
                            otherOverride = true;
                        }
                        break;
                    default:
                        throw new ArgumentOutOfRangeException();
                }
            }

            baseValue = baseAddValue * (baseMulValue + 1);
            otherValue = otherAddValue * (otherMulValue + 1);
            currentValue = baseValue + otherValue;
        }

        public virtual void Destroy()
        {
            attribute = null;
            baseValue = 0;
            otherValue = 0;
            currentValue = 0;
            modifiers.Clear();
        }
    }
}