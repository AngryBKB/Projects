using Framework.GameplayAbilities;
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

        private ActiveGameplayEffect activeEffect;
        private bool showMask;

        public void InitFrom(ActiveGameplayEffect effect)
        {
            activeEffect = effect;

            var gameplayEffect = activeEffect.spec.GetGameplayEffect();
            showMask = gameplayEffect.durationPolicy == GameplayEffectDurationType.HasDuration;
            if (showMask)
            {
                mask.gameObject.SetActive(true);
                mask.fillAmount = 1;
            }
            else
            {
                mask.gameObject.SetActive(true);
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
        }

        public void OnUpdate(EffectUIContainer container, float deltaTime)
        {
            if (showMask)
            {
                var info = activeEffect.GetActiveGameplayEffectTimeInfo();
                if (info.duration > 0)
                {
                    mask.fillAmount = info.durationRemaining / info.duration;
                }
            }
        }

        public void Clear()
        {
            activeEffect = null;
        }

        public ActiveGameplayEffect GetActiveEffect()
        {
            return activeEffect;
        }
    }
}