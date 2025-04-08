using Framework.Core;
using Framework.GameplayAbilities;
using UnityEngine;
using UnityEngine.UI;

namespace Examples
{
    public class AttributeUIBar : MonoBehaviour
    {
        [SerializeField]
        private GameplayAttribute attribute;
        
        [SerializeField]
        private GameplayAttribute maxAttribute;

        [SerializeField]
        private Slider slider;

        [SerializeField]
        private Text text;

        [SerializeField]
        private float slideSpeed = 10;

        private RPGCharacter character;
        private float attributeValue;
        private float attributeMaxValue;

        public void OnCharacterChange(RPGCharacter newCharacter)
        {
            if (!attribute.IsValid() || !maxAttribute.IsValid())
            {
                return;
            }
            
            UnReigsterEvent();

            character = newCharacter;
            RegisterEvent();
            
            CheckCharacterAll();
            UpdateSlider(-1);
        }

        private void RegisterEvent()
        {
            if (character == null)
            {
                return;
            }
            
            var abilitySystemComponent = character.GetAbilitySystemComponent();
            abilitySystemComponent.RegisterGameplayAttributeValueChangedEvent(attribute, OnGameplayAttributeValueChanged);
            abilitySystemComponent.RegisterGameplayAttributeValueChangedEvent(maxAttribute, OnGameplayAttributeMaxValueChanged);
        }

        private void UnReigsterEvent()
        {
            if (character == null)
            {
                return;
            }
            
            var abilitySystemComponent = character.GetAbilitySystemComponent();
            abilitySystemComponent.UnregisterGameplayAttributeValueChangedEvent(maxAttribute, OnGameplayAttributeMaxValueChanged);
            abilitySystemComponent.UnregisterGameplayAttributeValueChangedEvent(attribute, OnGameplayAttributeValueChanged);
        }

        private void CheckCharacterAll()
        {
            var abilitySystemComponent = character.GetAbilitySystemComponent();

            var maxValue = abilitySystemComponent.GetAttributeValue(maxAttribute);
            OnGameplayAttributeMaxValueChanged(maxValue);
            
            var value = abilitySystemComponent.GetAttributeValue(attribute);
            OnGameplayAttributeValueChanged(value);
        }

        private void OnGameplayAttributeValueChanged(in GameplayAttributeValueChangedData data)
        {
            OnGameplayAttributeValueChanged(data.newValue);
        }
        
        private void OnGameplayAttributeMaxValueChanged(in GameplayAttributeValueChangedData data)
        {
            OnGameplayAttributeMaxValueChanged(data.newValue);
        }

        private void OnGameplayAttributeValueChanged(float value)
        {
            attributeValue = value;
            text.text = StringUtility.Format("{0:D}/{1:D}", (int)attributeValue, (int)attributeMaxValue);
        }
        
        private void OnGameplayAttributeMaxValueChanged(float value)
        {
            attributeMaxValue = value;
            slider.maxValue = attributeMaxValue;
            text.text = StringUtility.Format("{0:D}/{1:D}", (int)attributeValue, (int)attributeMaxValue);
        }

        public void OnUpdate(float deltaTime)
        {
            UpdateSlider(deltaTime);
        }

        private void UpdateSlider(float deltaTime)
        {
            var currValue = slider.value;
            if (Mathf.Approximately(currValue, attributeValue))
            {
                return;
            }

            if (deltaTime >= 0)
            {
                currValue += (attributeValue - currValue) * slideSpeed * deltaTime;
                currValue = Mathf.Clamp(currValue, 0, attributeMaxValue);
                if (Mathf.Abs(currValue - attributeValue) <= 1)
                {
                    currValue = attributeValue;
                }
            }
            else
            {
                currValue = attributeValue;
            }
            
            slider.value = currValue;
        }
    }
}