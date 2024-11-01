using Framework.Core;
using Framework.GameplayAbilities;
using Framework.GameplayTags;
using UnityEngine;
using UnityEngine.UI;

namespace Examples
{
    public class AbilityUI : MonoBehaviour
    {
        [SerializeField]
        private Image mask;

        [SerializeField]
        private Text text;

        private RPGCharacter character;
        private GameplayAbilitySpec abilitySpec;
        private bool isCooldowning;

        private void Awake()
        {
            mask.gameObject.SetActive(false);
        }

        public void InitFrom(RPGCharacter newCharacter, GameplayAbilitySpec newSpec)
        {
            UnregisterEvent();

            if (newCharacter == null || newSpec == null)
            {
                return;
            }

            character = newCharacter;
            abilitySpec = newSpec;
            
            RegisterEvent();
            CheckGameplayEffectCooldowning();
        }

        private void RegisterEvent()
        {
            var gameplayTag = abilitySpec.ability.GetCooldownTags().First;
            if (gameplayTag.IsValid)
            {
                character.GetAbilitySystemComponent().RegisterGameplayTagEvent(gameplayTag, GameplayTagEventType.NewOrRemoved, OnGameplayEffectTagCountChanged);
            }
        }

        private void UnregisterEvent()
        {
            if (character == null || abilitySpec == null)
            {
                return;
            }
            
            var gameplayTag = abilitySpec.ability.GetCooldownTags().First;
            if (gameplayTag.IsValid)
            {
                character.GetAbilitySystemComponent().UnregisterGameplayTagEvent(gameplayTag, GameplayTagEventType.NewOrRemoved, OnGameplayEffectTagCountChanged);
            }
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

        private void CheckGameplayEffectCooldowning()
        {
            isCooldowning = false;
            var gameplayTag = abilitySpec.ability.GetCooldownTags().First;
            if (gameplayTag.IsValid)
            {
                isCooldowning = character.GetAbilitySystemComponent().GetTagCount(gameplayTag) > 0;
            }

            mask.gameObject.SetActive(isCooldowning);
        }
        
        public void OnUpdate(float deltaTime)
        {
            if (isCooldowning)
            {
                var info = character.GetAbilitySystemComponent().GetActiveGameplayEffectTimeInfo(abilitySpec.ability.cooldownGameplayEffect);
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

        public void OnAbilityClicked()
        {
            if (isCooldowning)
            {
                return;
            }

            character.GetAbilitySystemComponent().TryActivateAbility(abilitySpec.handle);
        }

        public bool IsShowing()
        {
            return abilitySpec != null;
        }

        public void Clear()
        {
            UnregisterEvent();
            character = null;
            abilitySpec = null;
        }
    }
}