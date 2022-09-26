using Sirenix.OdinInspector;
using UnityEngine;

namespace BattleSystem
{
    [CreateAssetMenu(menuName = "Battle/Ability")]
    public class AbilityScriptableObject : ScriptableObject
    {
        public string Name;
        public Sprite icon;
        public bool isPassive;
        public float cooldown;
        
        public virtual AbilitySpec CreateAbilitySpec(CharacterSystem source)
        {
            return new AbilitySpec(this, source);
        }
    }
}