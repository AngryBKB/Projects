using System;
using UnityEngine.Serialization;

namespace BattleSystem
{
    [Serializable]
    public class AttributeModifier
    {
        public ModifierType type;
        public float value;
    }
}