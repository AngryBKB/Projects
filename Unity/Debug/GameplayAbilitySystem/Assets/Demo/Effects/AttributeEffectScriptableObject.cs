using System.Collections.Generic;
using UnityEngine;

namespace BattleSystem
{
    [CreateAssetMenu(menuName = "Battle/Attribute Effect")]
    public class AttributeEffectScriptableObject : EffectScriptableObject
    {
        public List<AttributeModifierDefinition> modifiers;
        public bool removeOnEnd;

        [SerializeField]
        public Dictionary<string, string> dic = new Dictionary<string, string>();
        
        public override EffectSpec CreateEffectSpec(CharacterSystem source)
        {
            return new AttributeEffectSpec(this, source);
        }
    }
}