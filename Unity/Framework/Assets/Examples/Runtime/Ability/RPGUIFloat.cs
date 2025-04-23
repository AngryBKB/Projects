using Framework.GameplayAbilities;
using UnityEngine;
using UnityEngine.UI;

namespace Examples
{
    public class RPGUIFloat : UIFloat
    {
        [SerializeField]
        private float speed = 2;
        
        [SerializeField]
        private Slider slider;

        [SerializeField]
        private Slider ghostSlider;
        
        private RPGCharacter character;
        private float health;
        private float maxHealth;

        private float currentValue;
        private float targetValue;
        private float deltaValue;
        
        public void InitCharacter(RPGCharacter newCharacter)
        {
            if (character == newCharacter)
            {
                return;
            }
            
            UnRegisterEvent();

            character = newCharacter;
            RegisterEvent();
            CheckHealthValue();
        }

        private void RegisterEvent()
        {
            if (character == null)
            {
                return;
            }

            var abilitySystemComponent = character.GetAbilitySystemComponent();
            abilitySystemComponent.RegisterGameplayAttributeValueChangedEvent(RPGAttributeSet.GetHealthAttribute(), OnGameplayAttributeHealthValueChanged);
            abilitySystemComponent.RegisterGameplayAttributeValueChangedEvent(RPGAttributeSet.GetMaxHealthAttribute(), OnGameplayAttributeMaxHealthValueChanged);
        }
        
        private void UnRegisterEvent()
        {
            if (character == null)
            {
                return;
            }

            var abilitySystemComponent = character.GetAbilitySystemComponent();
            abilitySystemComponent.UnregisterGameplayAttributeValueChangedEvent(RPGAttributeSet.GetHealthAttribute(), OnGameplayAttributeHealthValueChanged);
            abilitySystemComponent.UnregisterGameplayAttributeValueChangedEvent(RPGAttributeSet.GetMaxHealthAttribute(), OnGameplayAttributeMaxHealthValueChanged);
        }

        private void OnGameplayAttributeHealthValueChanged(in GameplayAttributeValueChangedData data)
        {
            health = data.newValue;
            OnHealthChange();
        }
        
        private void OnGameplayAttributeMaxHealthValueChanged(in GameplayAttributeValueChangedData data)
        {
            maxHealth = data.newValue;
            OnHealthChange();
        }

        private void CheckHealthValue()
        {
            if (character == null)
            {
                return;
            }

            health = character.GetHealth();
            maxHealth = character.GetMaxHealth();
            OnHealthChange(true);
        }

        private void OnHealthChange(bool isDirect = false)
        {
            targetValue = health / maxHealth;
            slider.value = targetValue;

            if (isDirect)
            {
                currentValue = targetValue;
                
                deltaValue = 0;
                ghostSlider.value = targetValue;
            }
            else
            {
                deltaValue = targetValue - currentValue;
            }
        }

        public override void OnUpdate()
        {
            base.OnUpdate();
            
            if (!Mathf.Approximately(currentValue, targetValue))
            {
                var changeValue = deltaValue * Time.deltaTime * speed;
                var maxValue = targetValue - currentValue;
                if (Mathf.Abs(changeValue) > Mathf.Abs(maxValue))
                {
                    currentValue = targetValue;
                }
                else
                {
                    currentValue += changeValue;
                }

                ghostSlider.value = currentValue;
            }
        }
    }
}