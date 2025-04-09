using System;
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

        [SerializeField]
        private AttributeUIFormatPolicy policy;

        public delegate void AttributeUICustomFormatDelegate(Text text, float value);

        public event AttributeUICustomFormatDelegate attributeUICustomFormatEvent;

        private RPGCharacter character;

        public void OnCharacterChange(RPGCharacter newCharacter)
        {
            if (!attribute.IsValid())
            {
                return;
            }

            UnregisterEvent();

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
            switch (policy)
            {
                case AttributeUIFormatPolicy.Float1:
                    text.text = value.ToString("F1");
                    break;
                case AttributeUIFormatPolicy.Float2:
                    text.text = value.ToString("F2");
                    break;
                case AttributeUIFormatPolicy.Float3:
                    text.text = value.ToString("F3");
                    break;
                case AttributeUIFormatPolicy.CeilToInt:
                    text.text = StringUtility.ToString(Mathf.CeilToInt(value));
                    break;
                case AttributeUIFormatPolicy.FloorToInt:
                    text.text = StringUtility.ToString(Mathf.FloorToInt(value));
                    break;
                case AttributeUIFormatPolicy.Custom:
                    if (attributeUICustomFormatEvent != null)
                    {
                        attributeUICustomFormatEvent.Invoke(text, value);
                    }
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        private void RegisterEvent()
        {
            if (character == null)
            {
                return;
            }

            character.GetAbilitySystemComponent().RegisterGameplayAttributeValueChangedEvent(attribute, OnGameplayAttributeValueChanged);
        }

        private void UnregisterEvent()
        {
            if (character == null)
            {
                return;
            }

            character.GetAbilitySystemComponent().UnregisterGameplayAttributeValueChangedEvent(attribute, OnGameplayAttributeValueChanged);
        }

        private void Clear()
        {
            UnregisterEvent();
            character = null;
        }

        private void OnDisable()
        {
            Clear();
        }
    }

    public enum AttributeUIFormatPolicy
    {
        CeilToInt,
        FloorToInt,
        Float1,
        Float2,
        Float3,
        Custom,
    }
}