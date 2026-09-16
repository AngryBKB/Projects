using Framework.Gameplay;
using Framework.GameplayAbilities;
using Framework.Logger;
using UnityEngine;

namespace Examples
{
    public delegate void OnUnitHealthState();
    
    public class RPGUnitHealthComponent : MonoBehaviour
    {
        private AbilitySystemComponent owner;
        private RPGUnitHealthState state = RPGUnitHealthState.Alive;

        public event OnUnitHealthState onUnitStartDeathEvent;
        public event OnUnitHealthState onUnitFinishDeathEvent;

        public void InitializeWithAbilitySystem(AbilitySystemComponent abilitySystemComponent)
        {
            state = RPGUnitHealthState.Alive;
            owner = abilitySystemComponent;
            owner.RegisterGameplayEventExplicityEvent(RPGGameplayTags.Event_Health_Out, HandleOutOfHealth);
        }

        private void HandleOutOfHealth(in GameplayEventData eventData)
        {
            Log.Debug("Health is 0!", this);
        }

        public void PreDeath(Actor instigator, RPGHealthOutData data)
        {
            if (state != RPGUnitHealthState.Alive)
            {
                Log.Warning("Unit already in death state!", this);
            }

            var target = owner.GetAbilityOwnerActor();
            var eventTag = RPGGameplayTags.Event_Death_Dying;

            var payload = new GameplayEventData(eventTag, instigator, target, 0, data);
            owner.HandleGameplayEvent(in payload);
            
            var message = new RPGMessage(instigator, target, data);
            RPGSystemGlobals.Get().GetMessageSystem().BroadcastMessage(eventTag, in message);
        }
        
        public void PostDeath(Actor instigator, RPGHealthOutData data)
        {
            if (state == RPGUnitHealthState.Death)
            {
                return;
            }
        
            state = RPGUnitHealthState.Death;
            var target = owner.GetAbilityOwnerActor();
            var eventTag = RPGGameplayTags.Event_Death_Died;

            var payload = new GameplayEventData(eventTag, instigator, target, 0, data);
            owner.HandleGameplayEvent(in payload);
            
            var message = new RPGMessage(instigator, target, data);
            RPGSystemGlobals.Get().GetMessageSystem().BroadcastMessage(eventTag, in message);
            
            if (onUnitStartDeathEvent != null)
            {
                onUnitStartDeathEvent.Invoke();
            }
        }

        public void FinishDeath()
        {
            if (state == RPGUnitHealthState.Alive)
            {
                return;
            }

            var instigator = owner.GetAbilityOwnerActor();
            
            var eventTag = RPGGameplayTags.Event_Spawn_Spawning;
            var payload = new GameplayEventData(eventTag, instigator, instigator);
            owner.HandleGameplayEvent(in payload);
                
            var message = new RPGMessage(instigator, instigator);
            RPGSystemGlobals.Get().GetMessageSystem().BroadcastMessage(eventTag, in message);
            
            state = RPGUnitHealthState.Alive;

            owner.SetAttributeBaseValue(RPGAttributeSet.GetHealthAttribute(), owner.GetAttributeValue(RPGAttributeSet.GetMaxHealthAttribute()));
            owner.SetAttributeBaseValue(RPGAttributeSet.GetManaAttribute(), owner.GetAttributeValue(RPGAttributeSet.GetMaxManaAttribute()));
            
            eventTag = RPGGameplayTags.Event_Spawn_Spawned;
            payload = new GameplayEventData(eventTag, instigator, instigator);
            owner.HandleGameplayEvent(in payload);
                
            message = new RPGMessage(instigator, instigator);
            RPGSystemGlobals.Get().GetMessageSystem().BroadcastMessage(eventTag, in message);
            
            if (onUnitFinishDeathEvent != null)
            {
                onUnitFinishDeathEvent.Invoke();
            }
        }

        public RPGUnitHealthState GetState()
        {
            return state;
        }
        
        private void OnDestroy()
        {
            if (owner != null)
            {
                owner.UnregisterGameplayEventExplicityEvent(RPGGameplayTags.Event_Health_Out, HandleOutOfHealth);
            }
        }
    }

    public enum RPGUnitHealthState
    {
        Alive,
        Death,
    }
}