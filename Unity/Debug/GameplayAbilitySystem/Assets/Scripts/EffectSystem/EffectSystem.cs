using System;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;

namespace BattleSystem
{
    public class EffectSystem : MonoBehaviour
    {
        private CharacterSystem characterSystem;
        
        [SerializeField, ReadOnly]
        private List<EffectSpec> appliedEffects = new List<EffectSpec>();

        private void Awake()
        {
            characterSystem = GetComponent<CharacterSystem>();
        }

        public void Initialise()
        {
            // foreach (var effect in characterSystem.character.effects)
            // {
            //     var effectSpec = characterSystem.MakeOutgoingSpec(effect);
            //     ApplyEffect(effectSpec);
            // }
        }
        
        public void ApplyEffect(EffectSpec effectSpec)
        {
            switch (effectSpec.effect.durationType)
            {
                case DurationType.Instant:
                    ApplyInstantEffect(effectSpec);
                    break;
                case DurationType.Infinite:
                case DurationType.Duration:
                    ApplyDurationalEffect(effectSpec);
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        public void ApplyInstantEffect(EffectSpec effectSpec)
        {
            effectSpec.OnStart();
            effectSpec.OnEnd();
        }

        public void ApplyDurationalEffect(EffectSpec effectSpec)
        {
            appliedEffects.Add(effectSpec);
        }

        public void Tick()
        {
            foreach (var effect in appliedEffects)
            {
                effect.Tick();
            }
        }
    }
}