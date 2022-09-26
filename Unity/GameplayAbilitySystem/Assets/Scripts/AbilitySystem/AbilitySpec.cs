using System;
using System.Collections;
using Sirenix.OdinInspector;
using UnityEngine;

namespace BattleSystem
{
    [Serializable]
    public class AbilitySpec
    {
        public AbilityScriptableObject ability;
        public CharacterSystem owner;

        [SerializeField, ReadOnly]
        private int level;
        
        public AbilitySpec(AbilityScriptableObject ability, CharacterSystem owner)
        {
            this.ability = ability;
            this.owner = owner;
        }

        public IEnumerator TryActivate()
        {
            yield return null;
        }
    }
}