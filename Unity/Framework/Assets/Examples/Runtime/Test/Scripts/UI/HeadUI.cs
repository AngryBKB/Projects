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
        public Text deathTimeTxt;
        
        private RPGCharacter character;
        private ActiveGameplayEffect deathCooldown;

        public event Action showDetailUIEvent;
        public event Action hideDetailUIEvent; 

        public void OnCharacterChange(RPGCharacter newCharacter)
        {
            UnReigsterEvent();

            character = newCharacter;
            RegisterEvent();
            CheckCharacterDeath();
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
        }

        private void OnCharacterStartDeath()
        {
            var abilitySystemComponent = character.GetAbilitySystemComponent();
            var handle = abilitySystemComponent.FindActiveGameplayEffectWithTag(RPGGameplayTags.Ability_Death_Cooldown);
            deathCooldown = abilitySystemComponent.GetActiveGameplayEffect(handle);
        }

        private void OnCharacterFinishDeath()
        {
            deathCooldown = null;
            deathTimeTxt.text = "";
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
        }

        private void CheckCharacterDeath()
        {
            OnCharacterFinishDeath();
            if (character == null)
            {
                return;
            }
   
            var healthComponent = character.GetHealthComponent();
            var state = healthComponent.GetState();
            if (state == RPGCharacterHealthState.Death)
            {
                OnCharacterStartDeath();
            }
        }

        public void OnUpdate(float deltaTime)
        {
            if (deathCooldown != null)
            {
                var info = deathCooldown.GetActiveGameplayEffectTimeInfo();
                var remaining = info.durationRemaining;
                if (remaining >= 1)
                {
                    deathTimeTxt.text = StringUtility.ToString(Mathf.CeilToInt(info.durationRemaining));
                }
                else
                {
                    deathTimeTxt.text = remaining.ToString("F1");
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