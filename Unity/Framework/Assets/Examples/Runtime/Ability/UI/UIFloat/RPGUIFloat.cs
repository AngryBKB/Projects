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

        [SerializeField]
        private ShieldsUI shieldsUI;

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

            rpgUIFloatHealth.Init(character);
            rpgUIFloatStatus.Init(character);
            shieldsUI.OnCharacterChange(character);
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
            
            abilitySystemComponent.RegisterGenericGameplayTagEvent(GameplayTagEventType.NewOrRemoved, rpgUIFloatStatus.OnGameplayTagChange);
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
            
            abilitySystemComponent.UnregisterGenericGameplayTagEvent(GameplayTagEventType.NewOrRemoved, rpgUIFloatStatus.OnGameplayTagChange);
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