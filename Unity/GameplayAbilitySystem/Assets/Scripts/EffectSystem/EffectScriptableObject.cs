using Sirenix.OdinInspector;
using UnityEngine;

namespace BattleSystem
{
    public abstract class EffectScriptableObject : ScriptableObject
    {
        public DurationType durationType;
        
        [ShowIf("durationType", DurationType.Duration)]
        public float duration;

        [ShowIf("@this.durationType != DurationType.Instant")]
        public EffectPeriod period;

        public abstract EffectSpec CreateEffectSpec(CharacterSystem source);
    }
}