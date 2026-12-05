using Framework.Core;
using TMPro;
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
        private TextMeshProUGUI text;

        [SerializeField]
        private GameObject targetingGo;

        private RPGUnit unit;
        private GameplayAbilitySpec abilitySpec;
        private bool isOnCooldown;

        private void Awake()
        {
            mask.gameObject.SetActive(false);
        }

        public void InitFrom(RPGUnit newUnit, GameplayAbilitySpecHandle newHandle)
        {
            UnregisterEvent();

            if (newUnit == null || newHandle == GameplayAbilitySpecHandle.empty)
            {
                return;
            }

            unit = newUnit;
            abilitySpec = unit.GetAbilitySystemComponent().FindAbilitySpecFromHandle(newHandle);
            
            RegisterEvent();
            CheckGameplayAbilityOnCooldown();

            var ability = (RPGGameplayAbility)abilitySpec.ability;
            image.sprite = ability.sprite;

            if (targetingGo != null)
            {
                targetingGo.SetActive(false);
            }
        }

        private void RegisterEvent()
        {
            var abilitySystemComponent = (RPGAbilitySystemComponent)unit.GetAbilitySystemComponent();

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
            if (unit == null || abilitySpec == null)
            {
                return;
            }

            var abilitySystemComponent = (RPGAbilitySystemComponent)unit.GetAbilitySystemComponent();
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
            isOnCooldown = count > 0;
            mask.gameObject.SetActive(isOnCooldown);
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

        private void CheckGameplayAbilityOnCooldown()
        {
            var gameplayTag = abilitySpec.ability.GetCooldownTags().First;
            if (gameplayTag.IsValid)
            {
                isOnCooldown = unit.GetAbilitySystemComponent().GetTagCount(gameplayTag) > 0;
            }
            else
            {
                isOnCooldown = false;
            }

            mask.gameObject.SetActive(isOnCooldown);
        }
        
        public void OnUpdate(float deltaTime)
        {
            if (isOnCooldown)
            {
                var info = unit.GetAbilitySystemComponent().GetActiveGameplayEffectTimeInfo(abilitySpec.ability.cooldownGameplayEffect);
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
            // if (isOnCooldown)
            // {
            //     return;
            // }

            var ability = (RPGGameplayAbility)abilitySpec.ability;
            if (ability.activationPolicy == RPGAbilityActivationPolicy.OnSpawn)
            {
                return;
            }
            
            unit.TryActivateAbility(abilitySpec.handle);
        }

        public bool IsShowing()
        {
            return abilitySpec != null && abilitySpec.handle.isValid;
        }

        public void Clear()
        {
            UnregisterEvent();
            unit = null;
            abilitySpec = null;
        }
    }
}