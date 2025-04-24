using System;
using Framework.Core;
using Framework.GameplayAbilities;
using UnityEngine;
using UnityEngine.UI;

namespace Examples
{
    public delegate string AttributeUICustomFormatDelegate(float value);

    public class AttributeUI : MonoBehaviour
    {
        [SerializeField]
        private GameplayAttribute attribute;

        [SerializeField]
        private Text nameText;
        
        [SerializeField]
        private Text numText;

        [SerializeField]
        private AttributeUIFormatPolicy policy;

        public event AttributeUICustomFormatDelegate attributeUICustomFormatEvent;

        private RPGCharacter character;

        private void Start()
        {
            if (nameText != null && attribute.IsValid())
            {
                var attributeUI = RPGSystemGlobals.Get().GetAttributeUI(attribute);
                nameText.text = string.Format("{0}:", attributeUI.name);
            }
        }

        public void OnCharacterChange(RPGCharacter newCharacter)
        {
            if (!attribute.IsValid())
            {
                return;
            }

            UnregisterEvent();

            character = newCharacter;
            RegisterEvent();

            if (character != null)
            {
                var abilitySystemComponent = character.GetAbilitySystemComponent();
                var value = abilitySystemComponent.GetAttributeValue(attribute);
                OnGameplayAttributeValueChanged(value);
            }
        }

        private void OnGameplayAttributeValueChanged(in GameplayAttributeValueChangedData data)
        {
            OnGameplayAttributeValueChanged(data.newValue);
        }

        private void OnGameplayAttributeValueChanged(float value)
        {
            var valueStr = "";
            switch (policy)
            {
                case AttributeUIFormatPolicy.Float1:
                    valueStr = value.ToString("F1");
                    break;
                case AttributeUIFormatPolicy.Float2:
                    valueStr = value.ToString("F2");
                    break;
                case AttributeUIFormatPolicy.Percent0:
                    valueStr = value.ToString("P0");
                    break;
                case AttributeUIFormatPolicy.Percent1:
                    valueStr = value.ToString("P1");
                    break;
                case AttributeUIFormatPolicy.Percent2:
                    valueStr = value.ToString("P2");
                    break;
                case AttributeUIFormatPolicy.CeilToInt:
                    valueStr = StringUtility.ToString(Mathf.CeilToInt(value));
                    break;
                case AttributeUIFormatPolicy.FloorToInt:
                    valueStr = StringUtility.ToString(Mathf.FloorToInt(value));
                    break;
                case AttributeUIFormatPolicy.Custom:
                    if (attributeUICustomFormatEvent != null)
                    {
                        valueStr = attributeUICustomFormatEvent.Invoke(value);
                    }
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }

            numText.text = valueStr;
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
        Percent0,
        Percent1,
        Percent2,
        Custom,
    }
}