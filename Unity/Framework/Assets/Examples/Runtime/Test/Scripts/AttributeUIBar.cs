using Framework.GameplayAbilities;
using UnityEngine;
using UnityEngine.UI;

namespace Examples
{
    public class AttributeUIBar : MonoBehaviour
    {
        public GameplayAttribute attribute;
        public GameplayAttribute maxAttribute;
        public AbilitySystemComponent abilitySystemComponent;

        [SerializeField]
        private Slider slider;

        [SerializeField]
        private float slideSpeed;

        private float targetCurrValue;

        private void Start()
        {
            abilitySystemComponent.RegisterGameplayAttributeValueChangedEvent(attribute, OnGameplayAttributeValueChanged);
            abilitySystemComponent.RegisterGameplayAttributeValueChangedEvent(maxAttribute, OnGameplayAttributeValueChanged);
            
            UpdateSlider(abilitySystemComponent.GetAttributeValue(attribute), abilitySystemComponent.GetAttributeValue(maxAttribute));
        }

        private void OnGameplayAttributeValueChanged(in GameplayAttributeValueChangedData data)
        {
            float currValue;
            float maxValue;

            if (data.attribute == attribute)
            {
                currValue = data.newValue;
                maxValue = abilitySystemComponent.GetAttributeValue(maxAttribute);
            }
            else if (data.attribute == maxAttribute)
            {
                currValue = abilitySystemComponent.GetAttributeValue(attribute);
                maxValue = data.newValue;
            }
            else
            {
                return;
            }

            UpdateSlider(currValue, maxValue);
        }

        private void UpdateSlider(float currValue, float maxValue)
        {
            slider.maxValue = maxValue;
            //slider.value = currValue;

            targetCurrValue = currValue;
        }

        private void Update()
        {
            var currValue = slider.value;
            if (Mathf.Approximately(currValue, targetCurrValue))
            {
                return;
            }
            
            currValue += (targetCurrValue - currValue) * slideSpeed * Time.deltaTime;
            if (Mathf.Abs(currValue - targetCurrValue) <= 1)
            {
                currValue = targetCurrValue;
            }
            
            slider.value = currValue;
        }

        private void OnDestroy()
        {
            abilitySystemComponent.UnregisterGameplayAttributeValueChangedEvent(maxAttribute, OnGameplayAttributeValueChanged);
            abilitySystemComponent.UnregisterGameplayAttributeValueChangedEvent(attribute, OnGameplayAttributeValueChanged);
        }
    }
}