using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;

namespace BattleSystem
{ 
    public class CharacterSystem : MonoBehaviour
    {
        [ShowInInspector, ReadOnly]
        public CharacterScriptableObject character { get; private set; }
        
        public AttributeSystem attributeSystem { get; private set; }
        public AbilitySystem abilitySystem { get; private set; }
        public EffectSystem effectSystem { get; private set; }
        
        [ShowInInspector, ReadOnly]
        public int level { get; private set; }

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

        private bool add = true;
        public List<AttributeModifierDefinition> modifiers;
        
        private void Update()
        {
            abilitySystem.Tick();
            effectSystem.Tick();

            if (Input.GetKeyDown(KeyCode.K))
            {
                if (add)
                {
                    foreach (var modifier in modifiers)
                    {
                        attributeSystem.AddAttributeModifier(modifier);
                    }
                    add = false;
                }
                else
                {
                    foreach (var modifier in modifiers)
                    {
                        attributeSystem.RemoveAttributeModifier(modifier);
                    }
                    add = true;
                }
            }
        }
    }
}