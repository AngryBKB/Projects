using System;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;

namespace BattleSystem
{
    public class AbilitySystem : MonoBehaviour
    {
        private CharacterSystem characterSystem;
        
        [SerializeField, ReadOnly]
        private List<AbilitySpec> abilities = new List<AbilitySpec>();

        private void Awake()
        {
            characterSystem = GetComponent<CharacterSystem>();
        }

        public void Initialise()
        {
            foreach (var ability in characterSystem.character.abilities)
            {
                var abilitySpec = ability.CreateAbilitySpec(characterSystem);
                abilities.Add(abilitySpec);
            }
        }

        public void SpellAbility(int i)
        {
            var ability = abilities[i];
            StartCoroutine(ability.TryActivate());
        }

        public void Tick()
        {
            
        }

        private void OnDestroy()
        {
            StopAllCoroutines();
        }
    }
}