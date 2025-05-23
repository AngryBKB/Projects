using Framework.GameplayAbilities;
using UnityEngine;
using UnityEngine.UI;

namespace Examples
{
    public class RPGUIFloatHealth : MonoBehaviour
    {
        [SerializeField, Min(0)]
        private float ghostSpeed = 3;
        
        [SerializeField]
        private Slider slider;

        [SerializeField]
        private Image image;

        [SerializeField]
        private Slider ghostSlider;
        
        private float health;
        private float maxHealth = 1;

        private float currentValue;
        private float targetValue;

        public void Init(RPGCharacter character)
        {
            Clear();
            if (character != null)
            {
                health = character.GetHealth();
                maxHealth = character.GetMaxHealth();

                var color = RPGSystemGlobals.Get().GetTeamColor(character.GetGenericTeamId());
                image.color = color;
            }

            OnHealthChange(true);
        }
        
        public void OnGameplayAttributeHealthValueChanged(in GameplayAttributeValueChangedData data)
        {
            health = data.newValue;
            OnHealthChange();
        }
        
        public void OnGameplayAttributeMaxHealthValueChanged(in GameplayAttributeValueChangedData data)
        {
            maxHealth = data.newValue;
            OnHealthChange();
        }
        
        private void OnHealthChange(bool isDirect = false)
        {
            targetValue = health / maxHealth;
            slider.value = targetValue;

            if (isDirect)
            {
                currentValue = targetValue;
                ghostSlider.value = targetValue;
            }
        }

        public void OnUpdate(float deltaTime)
        {
            if (!Mathf.Approximately(currentValue, targetValue))
            {
                var maxValue = targetValue - currentValue;
                var changeValue = Mathf.Sign(maxValue) * deltaTime * ghostSpeed;
                if (Mathf.Abs(changeValue) >= Mathf.Abs(maxValue))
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

        private void Clear()
        {
            health = 0;
            maxHealth = 1;
            currentValue = 0;
            targetValue = 0;
        }
    }
}