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
        
        private RPGUnit unit;

        public void OnUnitChange(RPGUnit newUnit)
        {
            if (unit == newUnit)
            {
                return;
            }
            
            UnregisterEvent();

            unit = newUnit;
            RegisterEvent();

            if (unit != null)
            {
                physicalShield.Init(unit.GetPhysicalShield(), unit.GetMaxPhysicalShield());
                magicalShield.Init(unit.GetMagicalShield(), unit.GetMaxMagicalShield());
            }
            else
            {
                physicalShield.Init(0, 0);
                magicalShield.Init(0, 0);
            }
        }
        
        private void RegisterEvent()
        {
            if (unit == null)
            {
                return;
            }
            
            var abilitySystemComponent = unit.GetAbilitySystemComponent();
            abilitySystemComponent.RegisterGameplayAttributeValueChangedEvent(RPGAttributeSet.GetPhysicalShieldAttribute(), physicalShield.OnGameplayAttributeShieldValueChanged);
            abilitySystemComponent.RegisterGameplayAttributeValueChangedEvent(RPGAttributeSet.GetMaxPhysicalShieldAttribute(), physicalShield.OnGameplayAttributeMaxShieldValueChanged);
            
            abilitySystemComponent.RegisterGameplayAttributeValueChangedEvent(RPGAttributeSet.GetMagicalShieldAttribute(), magicalShield.OnGameplayAttributeShieldValueChanged);
            abilitySystemComponent.RegisterGameplayAttributeValueChangedEvent(RPGAttributeSet.GetMaxMagicalShieldAttribute(), magicalShield.OnGameplayAttributeMaxShieldValueChanged);
        }

        private void UnregisterEvent()
        {
            if (unit == null)
            {
                return;
            }
            
            var abilitySystemComponent = unit.GetAbilitySystemComponent();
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