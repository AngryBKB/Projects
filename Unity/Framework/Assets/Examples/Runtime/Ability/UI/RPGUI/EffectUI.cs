using Framework.GameplayAbilities;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Examples
{
    public class EffectUI : MonoBehaviour
    {
        [SerializeField]
        private Image image;
        
        [SerializeField]
        private Image mask;

        [SerializeField]
        private TextMeshProUGUI stackText;

        private ActiveGameplayEffect activeEffect;
        private ActiveGameplayEffectTimeInfo timeInfo = new ActiveGameplayEffectTimeInfo();
        private bool showFill;

        public void InitFrom(ActiveGameplayEffect effect)
        {
            gameObject.SetActive(true);

            activeEffect = effect;

            var gameplayEffect = activeEffect.spec.GetGameplayEffect();
            showFill = gameplayEffect.durationPolicy == GameplayEffectDurationType.HasDuration;
            activeEffect.GetActiveGameplayEffectTimeInfo(ref timeInfo);
            if (timeInfo.durationRemaining < 0)
            {
                timeInfo.durationRemaining = timeInfo.duration;
            }

            if (timeInfo.periodRemaining < 0)
            {
                timeInfo.periodRemaining = timeInfo.period;
            }
            
            if (showFill && timeInfo.duration > 0)
            {
                mask.gameObject.SetActive(true);
                mask.fillAmount = 1;
            }
            else
            {
                mask.gameObject.SetActive(false);
            }

            var uiData = gameplayEffect.uiData as RPGGameplayEffectUIData;
            if (uiData != null)
            {
                image.sprite = uiData.sprite;
            }
            else
            {
                image.sprite = null;
            }

            if (stackText != null)
            {
                stackText.text = effect.spec.GetStackCount().ToString();
            }
        }

        public void OnUpdate(float deltaTime)
        {
            if (showFill)
            {
                timeInfo.ReduceDurationRemaining(deltaTime);
                mask.fillAmount = timeInfo.durationRemaining / timeInfo.duration;
            }
        }

        public void Clear()
        {
            activeEffect = null;
            gameObject.SetActive(false);
        }

        public ActiveGameplayEffect GetActiveEffect()
        {
            return activeEffect;
        }
    }
}