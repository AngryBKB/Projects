using System;
using UnityEngine;

namespace Examples
{
    public class ShieldsUI : MonoBehaviour
    {
        [SerializeField]
        private ShieldUI physicalShield;
        
        [SerializeField]
        private ShieldUI magicalShield;
        
        private RPGCharacter character;

        public void OnCharacterChange(RPGCharacter newCharacter)
        {
            if (character == newCharacter)
            {
                return;
            }
            
            UnregisterEvent();

            character = newCharacter;
            RegisterEvent();

            if (character != null)
            {
                physicalShield.Init(character.GetPhysicalShield(), character.GetMaxPhysicalShield());
                magicalShield.Init(character.GetMagicalShield(), character.GetMaxMagicalShield());
            }
            else
            {
                physicalShield.Init(0, 0);
                magicalShield.Init(0, 0);
            }
        }
        
        private void RegisterEvent()
        {
            if (character == null)
            {
                return;
            }
            
            var abilitySystemComponent = character.GetAbilitySystemComponent();
            abilitySystemComponent.RegisterGameplayAttributeValueChangedEvent(RPGAttributeSet.GetPhysicalShieldAttribute(), physicalShield.OnGameplayAttributeShieldValueChanged);
            abilitySystemComponent.RegisterGameplayAttributeValueChangedEvent(RPGAttributeSet.GetMaxPhysicalShieldAttribute(), physicalShield.OnGameplayAttributeMaxShieldValueChanged);
            
            abilitySystemComponent.RegisterGameplayAttributeValueChangedEvent(RPGAttributeSet.GetMagicalShieldAttribute(), magicalShield.OnGameplayAttributeShieldValueChanged);
            abilitySystemComponent.RegisterGameplayAttributeValueChangedEvent(RPGAttributeSet.GetMaxMagicalShieldAttribute(), magicalShield.OnGameplayAttributeMaxShieldValueChanged);
        }

        private void UnregisterEvent()
        {
            if (character == null)
            {
                return;
            }
            
            var abilitySystemComponent = character.GetAbilitySystemComponent();
            abilitySystemComponent.UnregisterGameplayAttributeValueChangedEvent(RPGAttributeSet.GetPhysicalShieldAttribute(), physicalShield.OnGameplayAttributeShieldValueChanged);
            abilitySystemComponent.UnregisterGameplayAttributeValueChangedEvent(RPGAttributeSet.GetMaxPhysicalShieldAttribute(), physicalShield.OnGameplayAttributeMaxShieldValueChanged);
            
            abilitySystemComponent.UnregisterGameplayAttributeValueChangedEvent(RPGAttributeSet.GetMagicalShieldAttribute(), magicalShield.OnGameplayAttributeShieldValueChanged);
            abilitySystemComponent.UnregisterGameplayAttributeValueChangedEvent(RPGAttributeSet.GetMaxMagicalShieldAttribute(), magicalShield.OnGameplayAttributeMaxShieldValueChanged);
        }

        private void OnDestroy()
        {
            UnregisterEvent();
        }
    }
}