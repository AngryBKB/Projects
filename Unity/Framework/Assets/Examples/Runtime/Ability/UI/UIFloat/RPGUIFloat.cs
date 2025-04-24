using Framework.GameplayAbilities;
using UnityEngine;

namespace Examples
{
    public class RPGUIFloat : UIFloat
    {
        [SerializeField]
        private RPGUIFloatHealth rpgUIFloatHealth;

        [SerializeField]
        private RPGUIFloatStatus rpgUIFloatStatus;

        private RPGCharacter character;

        public void InitCharacter(RPGCharacter newCharacter)
        {
            if (character == newCharacter)
            {
                return;
            }

            UnRegisterEvent();

            character = newCharacter;
            RegisterEvent();

            rpgUIFloatHealth.InitCharacter(character);
            rpgUIFloatStatus.InitCharacter(character);
        }

        private void RegisterEvent()
        {
            if (character == null)
            {
                return;
            }

            var abilitySystemComponent = character.GetAbilitySystemComponent();
            abilitySystemComponent.RegisterGameplayAttributeValueChangedEvent(RPGAttributeSet.GetHealthAttribute(), rpgUIFloatHealth.OnGameplayAttributeHealthValueChanged);
            abilitySystemComponent.RegisterGameplayAttributeValueChangedEvent(RPGAttributeSet.GetMaxHealthAttribute(), rpgUIFloatHealth.OnGameplayAttributeMaxHealthValueChanged);
            
            abilitySystemComponent.RegisterGameplayTagEvent(RPGGameplayTags.Status, GameplayTagEventType.NewOrRemoved, rpgUIFloatStatus.OnGameplayTag);
        }
        
        private void UnRegisterEvent()
        {
            if (character == null)
            {
                return;
            }

            var abilitySystemComponent = character.GetAbilitySystemComponent();
            abilitySystemComponent.UnregisterGameplayAttributeValueChangedEvent(RPGAttributeSet.GetHealthAttribute(), rpgUIFloatHealth.OnGameplayAttributeHealthValueChanged);
            abilitySystemComponent.UnregisterGameplayAttributeValueChangedEvent(RPGAttributeSet.GetMaxHealthAttribute(), rpgUIFloatHealth.OnGameplayAttributeMaxHealthValueChanged);
            
            abilitySystemComponent.UnregisterGameplayTagEvent(RPGGameplayTags.Status, GameplayTagEventType.NewOrRemoved, rpgUIFloatStatus.OnGameplayTag);
        }

        public override void OnUpdate()
        {
            base.OnUpdate();

            var deltaTime = Time.deltaTime;
            rpgUIFloatHealth.OnUpdate(deltaTime);
        }

        private void OnDestroy()
        {
            UnRegisterEvent();
        }
    }
}