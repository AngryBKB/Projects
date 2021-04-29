using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

namespace BattleSystem
{
    [Serializable]
    public class AttributeSpec
    {
        public AttributeScriptableObject attribute;

        public float initValue;
        public float otherValue;
        public float currentValue;
        
        protected bool dirty;
        public List<AttributeModifier> modifiers = new List<AttributeModifier>();

        public AttributeSpec(AttributeScriptableObject attribute)
        {
            this.attribute = attribute;
            MarkDirty();
        }

        public void MarkDirty()
        {
            dirty = true;
        }

        public void AddModifier(AttributeModifier modifier)
        {
            modifiers.Add(modifier);
            MarkDirty();
        }

        public void RemoveModifier(AttributeModifier modifier)
        {
            modifiers.Remove(modifier);
            MarkDirty();
        }
        
        public virtual void Init()
        {
            
        }

        public virtual void CalculateCurrentValue()
        {
            if (!dirty)
            {
                return;
            }

            attribute.beforeCalculate.Invoke(this);
            InternalCalculateCurrentValue();
            attribute.afterCalculate.Invoke(this);
            
            dirty = false;
        }

        protected virtual void InternalCalculateCurrentValue()
        {
            otherValue = 0;
            foreach (var modifier in modifiers)
            {
                modifier.CalculateCombine(this);
                if (!modifier.canCombine)
                {
                    break;
                }
            }

            currentValue = initValue + otherValue;
        }

        public virtual void Destroy()
        {
            attribute = null;
            currentValue = 0;
            otherValue = 0;
            modifiers.Clear();
        }
    }
}