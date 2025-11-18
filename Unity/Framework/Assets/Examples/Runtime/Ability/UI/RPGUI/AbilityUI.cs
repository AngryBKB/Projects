using Framework.Core;
using Framework.GameplayAbilities;
using Framework.GameplayTags;
using Framework.Logger;
using UnityEngine;
using UnityEngine.UI;

namespace Examples
{
    public class AbilityUI : MonoBehaviour
    {
        [SerializeField]
        private Image image;
        
        [SerializeField]
        private Image mask;

        [SerializeField]
        private Text text;

        [SerializeField]
        private GameObject targetingGo;

        private RPGCharacter character;
        private GameplayAbilitySpec abilitySpec;
        private bool isCooldowning;

        private void Awake()
        {
            mask.gameObject.SetActive(false);
        }

        public void InitFrom(RPGCharacter newCharacter, GameplayAbilitySpecHandle newHandle)
        {
            UnregisterEvent();

            if (newCharacter == null || newHandle == GameplayAbilitySpecHandle.empty)
            {
                return;
            }

            character = newCharacter;
            abilitySpec = character.GetAbilitySystemComponent().FindAbilitySpecFromHandle(newHandle);
            
            RegisterEvent();
            CheckGameplayAbilityCooldowning();

            var ability = (RPGGameplayAbility)abilitySpec.ability;
            image.sprite = ability.sprite;

            if (targetingGo != null)
            {
                targetingGo.SetActive(false);
            }
        }

        private void RegisterEvent()
        {
            var abilitySystemComponent = (RPGAbilitySystemComponent)character.GetAbilitySystemComponent();

            var gameplayTag = abilitySpec.ability.GetCooldownTags().First;
            if (gameplayTag.IsValid)
            {
                abilitySystemComponent.RegisterGameplayTagEvent(gameplayTag, GameplayTagEventType.NewOrRemoved, OnGameplayEffectTagCountChanged);
            }
            
            abilitySystemComponent.RegisterGameplayAbilityTargetingStart(OnGameplayAbilityTargetingStart);
            abilitySystemComponent.RegisterGameplayAbilityTargetingEnd(OnGameplayAbilityTargetingEnd);
        }

        private void UnregisterEvent()
        {
            if (character == null || abilitySpec == null)
            {
                return;
            }

            var abilitySystemComponent = (RPGAbilitySystemComponent)character.GetAbilitySystemComponent();
            var gameplayTag = abilitySpec.ability.GetCooldownTags().First;
            if (gameplayTag.IsValid)
            {
                abilitySystemComponent.UnregisterGameplayTagEvent(gameplayTag, GameplayTagEventType.NewOrRemoved, OnGameplayEffectTagCountChanged);
            }
            
            abilitySystemComponent.UnregisterGameplayAbilityTargetingStart(OnGameplayAbilityTargetingStart);
            abilitySystemComponent.UnregisterGameplayAbilityTargetingEnd(OnGameplayAbilityTargetingEnd);
        }

        private void OnGameplayEffectTagCountChanged(GameplayTag gameplayTag, int count)
        {
            isCooldowning = count > 0;
            mask.gameObject.SetActive(isCooldowning);
        }

        private void OnGameplayAbilityTargetingStart(GameplayAbilitySpecHandle handle)
        {
            if (abilitySpec.handle == handle)
            {
                if (targetingGo != null)
                {
                    targetingGo.SetActive(true);
                }
                
                Log.DebugFormat("{0}_{1}:{2}", name, nameof(OnGameplayAbilityTargetingStart), handle);
            }
        }
        
        private void OnGameplayAbilityTargetingEnd(GameplayAbilitySpecHandle handle)
        {
            if (abilitySpec.handle == handle)
            {
                if (targetingGo != null)
                {
                    targetingGo.SetActive(false);
                }
                
                Log.DebugFormat("{0}_{1}:{2}", name, nameof(OnGameplayAbilityTargetingEnd), handle);
            }
        }

        private void CheckGameplayAbilityCooldowning()
        {
            var gameplayTag = abilitySpec.ability.GetCooldownTags().First;
            if (gameplayTag.IsValid)
            {
                isCooldowning = character.GetAbilitySystemComponent().GetTagCount(gameplayTag) > 0;
            }
            else
            {
                isCooldowning = false;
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
            // if (isCooldowning)
            // {
            //     return;
            // }

            var ability = (RPGGameplayAbility)abilitySpec.ability;
            if (ability.activationPolicy == RPGAbilityActivationPolicy.OnSpawn)
            {
                return;
            }
            
            character.TryActivateAbility(abilitySpec.handle);
        }

        public bool IsShowing()
        {
            return abilitySpec != null && abilitySpec.handle.isValid;
        }

        public void Clear()
        {
            UnregisterEvent();
            character = null;
            abilitySpec = null;
        }
    }
}