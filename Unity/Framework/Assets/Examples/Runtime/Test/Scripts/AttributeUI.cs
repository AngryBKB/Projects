using Framework.GameplayAbilities;
using UnityEngine;
using UnityEngine.UI;

namespace Examples
{
    public class AttributeUI : MonoBehaviour
    {
        public GameplayAttribute attribute;
        public AbilitySystemComponent abilitySystemComponent;

        [SerializeField]
        private Text text;

        private void Start()
        {
            abilitySystemComponent.RegisterGameplayAttributeValueChangedEvent(attribute, OnGameplayAttributeValueChanged);
        }
        
        public void OnGameplayAttributeValueChanged(in GameplayAttributeValueChangedData data)
        {
            text.text = data.newValue.ToString("F");
        }

        private void OnDestroy()
        {
            abilitySystemComponent.UnregisterGameplayAttributeValueChangedEvent(attribute, OnGameplayAttributeValueChanged);
        }
    }
}