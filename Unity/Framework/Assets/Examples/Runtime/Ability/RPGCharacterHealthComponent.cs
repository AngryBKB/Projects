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
            var eventTag = RPGGameplayTags.Event_Death;

            var context = modData.spec.GetContext();
            var payload = new GameplayEventData(eventTag, context.GetInstigator(), owner.GetAbilityOwnerActor(), modData.evaluatedData.magnitude);
            owner.HandleGameplayEvent(in payload);

            var message = new RPGMessage(context.GetInstigatorAbilitySystemComponent(), owner.GetAbilityOwnerActor());
            RPGSystemGlobals.Get().GetMessageSystem().BroadcastMessage(eventTag, in message);
        }

        public void StartDeath()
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
            
            var actor = owner.GetAbilityOwnerActor();
            var message = new RPGMessage(actor, actor);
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