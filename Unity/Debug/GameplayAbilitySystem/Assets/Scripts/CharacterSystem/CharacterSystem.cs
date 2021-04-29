using Sirenix.OdinInspector;
using UnityEngine;

namespace BattleSystem
{ 
    public class CharacterSystem : MonoBehaviour
    {
        [ShowInInspector]
        public CharacterScriptableObject character { get; private set; }
        
        public AttributeSystem attributeSystem { get; private set; }
        public AbilitySystem abilitySystem { get; private set; }
        public EffectSystem effectSystem { get; private set; }

        public void Initialise(CharacterScriptableObject source)
        {
            character = source;
            attributeSystem = gameObject.GetComponent<AttributeSystem>();
            abilitySystem = gameObject.GetComponent<AbilitySystem>();
            effectSystem = gameObject.GetComponent<EffectSystem>();

            attributeSystem.Initialise();
            abilitySystem.Initialise();
            effectSystem.Initialise();
        }

        public EffectSpec MakeOutgoingSpec(EffectScriptableObject effect)
        {
            return effect.CreateEffectSpec(this);
        }

        private void Update()
        {
            abilitySystem.Tick();
            effectSystem.Tick();
        }

        private void LateUpdate()
        {
            attributeSystem.UpdateAttributeCurrentValues();
        }
    }
}