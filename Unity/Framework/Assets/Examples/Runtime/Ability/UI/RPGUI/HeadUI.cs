using System;
using TMPro;
using Framework.Core;
using Framework.GameplayAbilities;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Examples
{
    public class HeadUI : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        public TextMeshProUGUI lvTxt;
        public Slider expSlider;
        public TextMeshProUGUI expTxt;
        public TextMeshProUGUI deathTimeTxt;
        
        private RPGUnit unit;
        private ActiveGameplayEffectTimeInfo timeInfo;

        public event Action showDetailUIEvent;
        public event Action hideDetailUIEvent; 

        public void OnUnitChange(RPGUnit newUnit)
        {
            UnregisterEvent();

            unit = newUnit;
            RegisterEvent();
            CheckUnitAll();
        }

        private void RegisterEvent()
        {
            if (unit == null)
            {
                return;
            }

            var healthComponent = unit.GetHealthComponent();
            healthComponent.onUnitStartDeathEvent += OnUnitStartDeath;
            healthComponent.onUnitFinishDeathEvent += OnUnitFinishDeath;
            
            unit.RegisterUnitLevelChangedEvent(OnUnitLevelChanged);
            
            var abilitySystemComponent = unit.GetAbilitySystemComponent();
            abilitySystemComponent.RegisterGameplayAttributeValueChangedEvent(RPGAttributeSet.GetExpAttribute(), OnGameplayExpAttributeValueChanged);
        }

        private void UnregisterEvent()
        {
            if (unit == null)
            {
                return;
            }

            var healthComponent = unit.GetHealthComponent();
            healthComponent.onUnitStartDeathEvent -= OnUnitStartDeath;
            healthComponent.onUnitFinishDeathEvent -= OnUnitFinishDeath;
            
            unit.UnregisterUnitLevelChangedEvent(OnUnitLevelChanged);
            
            var abilitySystemComponent = unit.GetAbilitySystemComponent();
            abilitySystemComponent.UnregisterGameplayAttributeValueChangedEvent(RPGAttributeSet.GetExpAttribute(), OnGameplayExpAttributeValueChanged);
        }

        private void OnUnitLevelChanged(int newLevel, int oldLevel)
        {
            OnUnitLevelChanged(newLevel);
        }

        private void OnUnitLevelChanged(int level)
        {
            lvTxt.text = StringUtility.ToString(level);
        }

        private void OnUnitStartDeath()
        {
            var abilitySystemComponent = unit.GetAbilitySystemComponent();
            var handle = abilitySystemComponent.FindActiveGameplayEffectWithTag(RPGGameplayTags.Ability_Death_Cooldown);
            timeInfo = abilitySystemComponent.GetActiveGameplayEffectTimeInfo(handle);
        }

        private void OnUnitFinishDeath()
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
            RPGSystemGlobals.Get().GetExpUpgradeInfo(exp, out var nowExp, out var maxExp);
            OnGameplayExpAttributeValueChanged(Mathf.FloorToInt(nowExp), Mathf.CeilToInt(maxExp));
        }

        private void OnGameplayExpAttributeValueChanged(int nowExp, int maxExp)
        {
            expSlider.value = (float)nowExp / maxExp;
            expTxt.text = StringUtility.Format("{0}/{1}", nowExp, maxExp);
        }

        private void CheckUnitAll()
        {
            OnUnitFinishDeath();

            if (unit == null)
            {
                return;
            }
            
            CheckUnitLevel();
            CheckUnitExp();
            CheckUnitDeath();
        }

        private void CheckUnitLevel()
        {
            var level = unit.GetLevel();
            OnUnitLevelChanged(level);
        }

        private void CheckUnitExp()
        {
            var abilitySystemComponent = unit.GetAbilitySystemComponent();
            var exp = abilitySystemComponent.GetAttributeValue(RPGAttributeSet.GetExpAttribute());
            OnGameplayExpAttributeValueChanged(exp);
        }
        
        private void CheckUnitDeath()
        {
            var healthComponent = unit.GetHealthComponent();
            var state = healthComponent.GetState();
            if (state == RPGUnitHealthState.Death)
            {
                OnUnitStartDeath();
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