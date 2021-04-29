using System;
using UnityEngine;

namespace BattleSystem
{
    [Serializable]
    public class AttributeModifier
    {
        public ModifierType type;
        public AnimationCurve values;

        [NonSerialized]
        public int level;
        
        public bool canCombine
        {
            get { return type == ModifierType.Add || type == ModifierType.Multiply; }
        }

        public void CalculateCombine(AttributeSpec other)
        {
            var value = values.Evaluate(level);
            switch (type)
            {
                case ModifierType.Add:
                    other.otherValue += value;
                    break;
                case ModifierType.Multiply:
                    other.otherValue *= value + 1;
                    break;
                case ModifierType.Override:
                    other.otherValue = value;
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }
    }
}