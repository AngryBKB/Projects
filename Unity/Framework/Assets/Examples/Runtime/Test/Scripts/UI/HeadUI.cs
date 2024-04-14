using System;
using Framework.Core;
using Framework.GameplayAbilities;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Examples
{
    public class HeadUI : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        public Text lvTxt;
        public Slider expSlider;
        public Text expTxt;
        public Text deathTimeTxt;
        
        private RPGCharacter character;
        private ActiveGameplayEffectTimeInfo timeInfo;

        public event Action showDetailUIEvent;
        public event Action hideDetailUIEvent; 

        public void OnCharacterChange(RPGCharacter newCharacter)
        {
            UnReigsterEvent();

            character = newCharacter;
            RegisterEvent();
            CheckCharacterAll();
        }

        private void RegisterEvent()
        {
            if (character == null)
            {
                return;
            }

            var healthComponent = character.GetHealthComponent();
            healthComponent.onCharacterStartDeathEvent += OnCharacterStartDeath;
            healthComponent.onCharacterFinishDeathEvent += OnCharacterFinishDeath;
            
            character.RegisterCharacterLevelChangedEvent(OnCharacterLevelChanged);
            
            var abilitySystemComponent = character.GetAbilitySystemComponent();
            abilitySystemComponent.RegisterGameplayAttributeValueChangedEvent(RPGAttributeSet.GetExpAttribute(), OnGameplayExpAttributeValueChanged);
        }

        private void UnReigsterEvent()
        {
            if (character == null)
            {
                return;
            }

            var healthComponent = character.GetHealthComponent();
            healthComponent.onCharacterStartDeathEvent -= OnCharacterStartDeath;
            healthComponent.onCharacterFinishDeathEvent -= OnCharacterFinishDeath;
            
            character.UnregisterCharacterLevelChangedEvent(OnCharacterLevelChanged);
            
            var abilitySystemComponent = character.GetAbilitySystemComponent();
            abilitySystemComponent.RegisterGameplayAttributeValueChangedEvent(RPGAttributeSet.GetExpAttribute(), OnGameplayExpAttributeValueChanged);
        }

        private void OnCharacterLevelChanged(int newLevel, int oldLevel)
        {
            OnCharacterLevelChanged(newLevel);
        }

        private void OnCharacterLevelChanged(int level)
        {
            lvTxt.text = StringUtility.ToString(level);
        }

        private void OnCharacterStartDeath()
        {
            var abilitySystemComponent = character.GetAbilitySystemComponent();
            var handle = abilitySystemComponent.FindActiveGameplayEffectWithTag(RPGGameplayTags.Ability_Death_Cooldown);
            timeInfo = abilitySystemComponent.GetActiveGameplayEffectTimeInfo(handle);
        }

        private void OnCharacterFinishDeath()
        {
            timeInfo = ActiveGameplayEffectTimeInfo.empty;
            deathTimeTxt.text = "";
        }
        
        private void OnGameplayExpAttributeValueChanged(in GameplayAttributeValueChangedData data)
        {
            OnGameplayExpAttributeValueChanged(data.newValue);
        }

        private void OnGameplayExpAttributeValueChanged(float exp)
        {
            RPGSystemGlobals.Get().GetExpUpgradeInfo(exp, out float nowExp, out float maxExp);
            OnGameplayExpAttributeValueChanged(nowExp, maxExp);
        }

        private void OnGameplayExpAttributeValueChanged(float nowExp, float maxExp)
        {
            expSlider.maxValue = maxExp;
            expSlider.value = nowExp;
            expTxt.text = StringUtility.Format("{0}/{1}", nowExp, maxExp);
        }

        private void CheckCharacterAll()
        {
            OnCharacterFinishDeath();

            if (character == null)
            {
                return;
            }
            
            CheckCharacterLevel();
            CheckCharacterExp();
            CheckCharacterDeath();
        }

        private void CheckCharacterLevel()
        {
            var level = character.GetLevel();
            OnCharacterLevelChanged(level);
        }

        private void CheckCharacterExp()
        {
            var abilitySystemComponent = character.GetAbilitySystemComponent();
            var exp = abilitySystemComponent.GetAttributeValue(RPGAttributeSet.GetExpAttribute());
            OnGameplayExpAttributeValueChanged(exp);
        }
        
        private void CheckCharacterDeath()
        {
            var healthComponent = character.GetHealthComponent();
            var state = healthComponent.GetState();
            if (state == RPGCharacterHealthState.Death)
            {
                OnCharacterStartDeath();
            }
        }

        public void OnUpdate(float deltaTime)
        {
            if (timeInfo.isValid)
            {
                timeInfo.ReduceDurationRemaining(deltaTime);
                var remaining = timeInfo.durationRemaining;
                if (remaining >= 1)
                {
                    deathTimeTxt.text = StringUtility.ToString(Mathf.CeilToInt(remaining));
                }
                else if (remaining > 0)
                {
                    deathTimeTxt.text = remaining.ToString("F1");
                }
                else
                {
                    deathTimeTxt.text = StringUtility.ToString(0);
                }
            }
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (showDetailUIEvent != null)
            {
                showDetailUIEvent.Invoke();
            }
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            if (hideDetailUIEvent != null)
            {
                hideDetailUIEvent.Invoke();
            }
        }
    }
}