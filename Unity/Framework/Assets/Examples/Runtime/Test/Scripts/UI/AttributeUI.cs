using Framework.Core;
using Framework.GameplayAbilities;
using UnityEngine;
using UnityEngine.UI;

namespace Examples
{
    public class AttributeUI : MonoBehaviour
    {
        [SerializeField]
        private GameplayAttribute attribute;

        [SerializeField]
        private Text text;
        
        private RPGCharacter character;

        public void OnCharacterChange(RPGCharacter newCharacter)
        {
            if (!attribute.IsValid())
            {
                return;
            }
            
            UnReigsterEvent();

            character = newCharacter;
            RegisterEvent();
            
            var abilitySystemComponent = character.GetAbilitySystemComponent();
            var value = abilitySystemComponent.GetAttributeValue(attribute);
            OnGameplayAttributeValueChanged(value);
        }
        
        public void OnGameplayAttributeValueChanged(in GameplayAttributeValueChangedData data)
        {
            OnGameplayAttributeValueChanged(data.newValue);
        }

        private void OnGameplayAttributeValueChanged(float value)
        {
            //value.ToString("F");
            text.text = StringUtility.ToString((int)value);
        }

        private void RegisterEvent()
        {
            if (character == null)
            {
                return;
            }
            
            character.GetAbilitySystemComponent().RegisterGameplayAttributeValueChangedEvent(attribute, OnGameplayAttributeValueChanged);
        }
        
        private void UnReigsterEvent()
        {
            if (character == null)
            {
                return;
            }
            
            character.GetAbilitySystemComponent().UnregisterGameplayAttributeValueChangedEvent(attribute, OnGameplayAttributeValueChanged);
        }

        private void Clear()
        {
            UnReigsterEvent();
            character = null;
        }

        private void OnDisable()
        {
            Clear();
        }
    }
}