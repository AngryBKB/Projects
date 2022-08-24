using System.Collections.Generic;
using UnityEngine;

namespace BattleSystem
{
    [CreateAssetMenu(menuName = "Battle/Character")]
    public class CharacterScriptableObject : ScriptableObject
    {
        public string Name;
        public Sprite icon;
        public GameObject model;
        public List<AttributeModifierDefinition> attributes;

        public List<AbilityScriptableObject> abilities;
        //public List<EffectScriptableObject> effects;
    }
}