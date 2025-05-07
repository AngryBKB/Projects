using Framework.GameplayAbilities;
using UnityEngine;
using UnityEngine.UI;

namespace Examples
{
    public class ShieldUI : MonoBehaviour
    {
        [SerializeField]
        private Slider slider;

        private float shield;
        private float maxShield;

        public void Init(float value, float maxValue)
        {
            shield = value;
            maxShield = maxValue;
            OnShieldChange();
        }
        
        public void OnGameplayAttributeShieldValueChanged(in GameplayAttributeValueChangedData data)
        {
            shield = data.newValue;
            OnShieldChange();
        }
        
        public void OnGameplayAttributeMaxShieldValueChanged(in GameplayAttributeValueChangedData data)
        {
            maxShield = data.newValue;
            OnShieldChange();
        }

        private void OnShieldChange()
        {
            if (maxShield > 0)
            {
                gameObject.SetActive(true);
                slider.value = shield / maxShield;
            }
            else
            {
                gameObject.SetActive(false);
            }
        }
    }
}