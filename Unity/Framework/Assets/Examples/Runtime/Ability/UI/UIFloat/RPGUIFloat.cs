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

        private RPGUnit unit;

        public void InitUnity(RPGUnit newUnit)
        {
            if (unit == newUnit)
            {
                return;
            }

            UnRegisterEvent();

            unit = newUnit;
            RegisterEvent();

            rpgUIFloatHealth.Init(unit);
            rpgUIFloatStatus.Init(unit);
            shieldsUI.OnUnitChange(unit);
        }

        private void RegisterEvent()
        {
            if (unit == null)
            {
                return;
            }

            var abilitySystemComponent = unit.GetAbilitySystemComponent();
            abilitySystemComponent.RegisterGameplayAttributeValueChangedEvent(RPGAttributeSet.GetHealthAttribute(), rpgUIFloatHealth.OnGameplayAttributeHealthValueChanged);
            abilitySystemComponent.RegisterGameplayAttributeValueChangedEvent(RPGAttributeSet.GetMaxHealthAttribute(), rpgUIFloatHealth.OnGameplayAttributeMaxHealthValueChanged);
            
            abilitySystemComponent.RegisterGenericGameplayTagEvent(GameplayTagEventType.NewOrRemoved, rpgUIFloatStatus.OnGameplayTagChange);
        }
        
        private void UnRegisterEvent()
        {
            if (unit == null)
            {
                return;
            }

            var abilitySystemComponent = unit.GetAbilitySystemComponent();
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