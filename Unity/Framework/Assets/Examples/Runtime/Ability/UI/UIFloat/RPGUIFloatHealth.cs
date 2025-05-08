using Framework.GameplayAbilities;
using UnityEngine;
using UnityEngine.UI;

namespace Examples
{
    public class RPGUIFloatHealth : MonoBehaviour
    {
        [SerializeField, Min(0)]
        private float ghostSpeed = 3;

        [SerializeField, Min(0)]
        private float threshold = 0.02f;
        
        [SerializeField]
        private Slider slider;

        [SerializeField]
        private Slider ghostSlider;
        
        private float health;
        private float maxHealth = 1;

        private float currentValue;
        private float targetValue;
        private float deltaValue;

        public void Init(RPGCharacter character)
        {
            Clear();
            if (character != null)
            {
                health = character.GetHealth();
                maxHealth = character.GetMaxHealth();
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
                
                deltaValue = 0;
                ghostSlider.value = targetValue;
            }
            else
            {
                deltaValue = targetValue - currentValue;
                if (deltaValue > 0)
                {
                    deltaValue = Mathf.Max(deltaValue, threshold);
                }
                else
                {
                    currentValue = targetValue;
                    ghostSlider.value = currentValue;
                }
            }
        }

        public void OnUpdate(float deltaTime)
        {
            if (!Mathf.Approximately(currentValue, targetValue))
            {
                var changeValue = deltaValue * deltaTime * ghostSpeed;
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

        private void Clear()
        {
            health = 0;
            maxHealth = 1;
            currentValue = 0;
            targetValue = 0;
            deltaValue = 0;
        }
    }
}