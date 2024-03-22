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
            var context = modData.spec.GetContext();
            var payload = new GameplayEventData(RPGGameplayTags.Event_Death, context.GetInstigator(), context.GetEffectCauser(), modData.evaluatedData.magnitude);
            owner.HandleGameplayEvent(in payload);

            var message = new RPGMessage(owner);
            RPGSystemGlobals.Get().GetMessageSystem().BroadcastMessage(RPGGameplayTags.Event_Death, in message);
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