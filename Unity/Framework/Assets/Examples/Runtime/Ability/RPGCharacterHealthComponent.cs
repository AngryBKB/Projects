using Framework.Gameplay;
using Framework.GameplayAbilities;
using Framework.Logger;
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
            var instigator = modData.spec.GetContext().GetInstigator();
            var target = owner.GetAbilityOwnerActor();
            
            var eventTag = RPGGameplayTags.Event_Health_Out;
            var payload = new GameplayEventData(eventTag, instigator, target, modData.evaluatedData.magnitude);
            owner.HandleGameplayEvent(in payload);
            
            var message = new RPGMessage(instigator, target);
            RPGSystemGlobals.Get().GetMessageSystem().BroadcastMessage(eventTag, in message);
        }

        public void PreDeath(Actor instigator)
        {
            if (state != RPGCharacterHealthState.Alive)
            {
                Log.Warning("Character already in death state!", gameObject);
            }

            var target = owner.GetAbilityOwnerActor();
            var eventTag = RPGGameplayTags.Event_Death_Pre;
            
            var payload = new GameplayEventData(eventTag, instigator, target);
            owner.HandleGameplayEvent(in payload);
            
            var message = new RPGMessage(instigator, target);
            RPGSystemGlobals.Get().GetMessageSystem().BroadcastMessage(eventTag, in message);
        }
        
        public void PostDeath(Actor instigator)
        {
            if (state == RPGCharacterHealthState.Death)
            {
                return;
            }
        
            state = RPGCharacterHealthState.Death;
            var target = owner.GetAbilityOwnerActor();
            var eventTag = RPGGameplayTags.Event_Death_Post;

            var payload = new GameplayEventData(eventTag, instigator, target);
            owner.HandleGameplayEvent(in payload);
            
            var message = new RPGMessage(instigator, target);
            RPGSystemGlobals.Get().GetMessageSystem().BroadcastMessage(eventTag, in message);
            
            if (onCharacterStartDeathEvent != null)
            {
                onCharacterStartDeathEvent.Invoke();
            }
        }

        public void FinishDeath()
        {
            if (state == RPGCharacterHealthState.Alive)
            {
                return;
            }

            var instigator = owner.GetAbilityOwnerActor();
            
            var eventTag = RPGGameplayTags.Event_Spawn_Pre;
            var payload = new GameplayEventData(eventTag, instigator, instigator);
            owner.HandleGameplayEvent(in payload);
                
            var message = new RPGMessage(instigator, instigator);
            RPGSystemGlobals.Get().GetMessageSystem().BroadcastMessage(eventTag, in message);
            
            state = RPGCharacterHealthState.Alive;

            owner.SetAttributeBaseValue(RPGAttributeSet.GetHealthAttribute(), owner.GetAttributeValue(RPGAttributeSet.GetMaxHealthAttribute()));
            owner.SetAttributeBaseValue(RPGAttributeSet.GetManaAttribute(), owner.GetAttributeValue(RPGAttributeSet.GetMaxManaAttribute()));
            
            eventTag = RPGGameplayTags.Event_Spawn_Post;
            payload = new GameplayEventData(eventTag, instigator, instigator);
            owner.HandleGameplayEvent(in payload);
                
            message = new RPGMessage(instigator, instigator);
            RPGSystemGlobals.Get().GetMessageSystem().BroadcastMessage(eventTag, in message);
            
            if (onCharacterFinishDeathEvent != null)
            {
                onCharacterFinishDeathEvent.Invoke();
            }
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