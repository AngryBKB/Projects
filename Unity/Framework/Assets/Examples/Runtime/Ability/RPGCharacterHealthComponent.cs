using Framework.Gameplay;
using Framework.GameplayAbilities;
using UnityEngine;

namespace Examples
{
    public delegate void OnCharacterHealthState();
    
    public class RPGCharacterHealthComponent : MonoBehaviour
    {
        private AbilitySystemComponent owner;
        private RPGCharacterHealthState state = RPGCharacterHealthState.Alive;

        public event OnCharacterHealthState onCharacterStartDeathEvent;
        public event OnCharacterHealthState onCharacterFinishDeathEvent;

        public void InitializeWithAbilitySystem(AbilitySystemComponent abilitySystemComponent)
        {
            state = RPGCharacterHealthState.Alive;
            owner = abilitySystemComponent;
            owner.RegisterGameplayAttributeValueChangedEvent(RPGAttributeSet.GetHealthAttribute(), GameplayAttributeValueChanged);
        }
        
        public void GameplayAttributeValueChanged(in GameplayAttributeValueChangedData data)
        {
            if (data.modData == null)
            {
                return;
            }
            
            if (data.newValue <= 0)
            {
                var modData = data.modData.Value;
                HandleOutOfHealth(in modData);
            }
        }

        private void HandleOutOfHealth(in GameplayEffectModCallbackData modData)
        {
            var eventTag = RPGGameplayTags.Event_Health_Out;

            var context = modData.spec.GetContext();
            var payload = new GameplayEventData(eventTag, context.GetInstigator(), owner.GetAbilityOwnerActor(), modData.evaluatedData.magnitude);
            owner.HandleGameplayEvent(in payload);
        }

        public void StartDeath(Actor instigator)
        {
            if (state == RPGCharacterHealthState.Death)
            {
                return;
            }
        
            state = RPGCharacterHealthState.Death;
            if (onCharacterStartDeathEvent != null)
            {
                onCharacterStartDeathEvent.Invoke();
            }

            var eventTag = RPGGameplayTags.Event_Death;
            var message = new RPGMessage(instigator, owner.GetAbilityOwnerActor());
            RPGSystemGlobals.Get().GetMessageSystem().BroadcastMessage(eventTag, in message);
        }

        public void FinishDeath()
        {
            if (state == RPGCharacterHealthState.Alive)
            {
                return;
            }

            state = RPGCharacterHealthState.Alive;
            if (onCharacterFinishDeathEvent != null)
            {
                onCharacterFinishDeathEvent.Invoke();
            }

            owner.SetAttributeBaseValue(RPGAttributeSet.GetHealthAttribute(), owner.GetAttributeValue(RPGAttributeSet.GetMaxHealthAttribute()));
            owner.SetAttributeBaseValue(RPGAttributeSet.GetManaAttribute(), owner.GetAttributeValue(RPGAttributeSet.GetMaxManaAttribute()));
            
            var message = new RPGMessage(owner.GetAbilityAvatarActor(), owner.GetAbilityOwnerActor());
            RPGSystemGlobals.Get().GetMessageSystem().BroadcastMessage(RPGGameplayTags.Event_Spawn, in message);
        }

        public RPGCharacterHealthState GetState()
        {
            return state;
        }
        
        private void OnDestroy()
        {
            if (owner != null)
            {
                owner.UnregisterGameplayAttributeValueChangedEvent(RPGAttributeSet.GetHealthAttribute(), GameplayAttributeValueChanged);
            }
        }
    }

    public enum RPGCharacterHealthState
    {
        Alive,
        Death,
    }
}