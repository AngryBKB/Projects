using Framework.Core;
using Framework.GameplayAbilities;
using Framework.GameplayTags;
using UnityEngine;
using UnityEngine.UI;

namespace Examples
{
    public class SkillUI : MonoBehaviour
    {
        public GameplayAbility gameplayAbility;
        public AbilitySystemComponent abilitySystemComponent;

        [SerializeField]
        private Image mask;

        [SerializeField]
        private Text text;

        private GameplayAbilitySpecHandle handle;
        private bool isCooldowning;

        private void Start()
        {
            var gameplayTag = gameplayAbility.GetCooldownTags().First;
            if (gameplayTag.IsValid)
            {
                abilitySystemComponent.RegisterGameplayTagEvent(gameplayTag, GameplayTagEventType.NewOrRemoved, OnGameplayEffectTagCountChanged);
            }

            handle = abilitySystemComponent.FindAbilitySpecHandleFromClass(gameplayAbility);

            var btn = GetComponent<Button>();
            btn.onClick.AddListener(OnSkillClicked);

            mask.gameObject.SetActive(false);
        }

        public void OnGameplayEffectTagCountChanged(GameplayTag gameplayTag, int count)
        {
            if (count > 0)
            {
                isCooldowning = true;
                mask.gameObject.SetActive(true);
            }
            else
            {
                mask.gameObject.SetActive(false);
                isCooldowning = false;
            }
        }
        
        private void Update()
        {
            if (isCooldowning)
            {
                var info = abilitySystemComponent.GetActiveGameplayEffectTimeInfo(gameplayAbility.cooldownGameplayEffect);
                mask.fillAmount = info.durationRemaining / info.duration;

                var remaining = info.durationRemaining;
                if (remaining >= 1)
                {
                    text.text = StringUtility.ToString(Mathf.CeilToInt(info.durationRemaining));
                }
                else
                {
                    text.text = remaining.ToString("F1");
                }
            }
        }

        private void OnSkillClicked()
        {
            if (isCooldowning)
            {
                return;
            }

            abilitySystemComponent.TryActivateAbility(handle);
        }

        private void OnDestroy()
        {
            var gameplayTag = gameplayAbility.GetCooldownTags().First;
            if (gameplayTag.IsValid)
            {
                abilitySystemComponent.UnregisterGameplayTagEvent(gameplayTag, GameplayTagEventType.NewOrRemoved, OnGameplayEffectTagCountChanged);
            }
        }
    }
}