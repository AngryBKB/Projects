using Framework.GameplayTags;

namespace Framework.GameplayAbilities
{
    public class ActiveGameplayEffect
    {
        public readonly ActiveGameplayEffectHandle handle;
        public GameplayEffectSpec spec;

        public bool isInhibited;
        public bool isPendingRemove;

        public ActiveGameplayEffectEvents events;
        
        public ActiveGameplayEffect(ActiveGameplayEffectHandle handle, GameplayEffectSpec spec)
        {
            this.handle = handle;
            this.spec = spec;
        }

        public void Tick(float deltaTime, out bool periodExecute, out bool durationExecute)
        {
            spec.Tick(deltaTime, out periodExecute, out durationExecute);
        }

        public void CheckOngoingTagRequirements(GameplayTagContainer ownerTags, ActiveGameplayEffectsContainer owningContainer, bool checkInbitionPeriod = true, bool invokeGameplayCueEvents = false)
        {
            var shouldBeInhibited = !spec.gameplayEffect.ongoingTagRequirements.RequirementsMet(ownerTags);
            if (isInhibited != shouldBeInhibited)
            {
                isInhibited = shouldBeInhibited;

                if (isInhibited)
                {
                    // Remove our ActiveGameplayEffects modifiers with our Attribute Aggregators
                    owningContainer.RemoveActiveGameplayEffectGrantedTagsAndModifiers(this, invokeGameplayCueEvents);
                }
                else
                {
                    owningContainer.AddActiveGameplayEffectGrantedTagsAndModifiers(this, checkInbitionPeriod, invokeGameplayCueEvents);
                }
                
                events.OnInhibitionChanged(this, isInhibited);
                owningContainer.GetOwner().NotifyActiveGameplayEffectInhibitedChange(this, isInhibited);
            }
        }

        public bool CheckRemovalTagRequirements(GameplayTagContainer ownerTags)
        {
            if (!spec.gameplayEffect.removalTagRequirements.IsEmpty())
            {
                return spec.gameplayEffect.removalTagRequirements.RequirementsMet(ownerTags);
            }
            
            return false;
        }

        public float GetDuration()
        {
            return spec.GetDuration();
        }

        public float GetPeriod()
        {
            return spec.GetPeriod();
        }
    }
    
    public struct ActiveGameplayEffectEvents
    {
        public event ActiveGameplayEffectRemovedWithInfoDelegate onEffectRemovedEvent;
        public event ActiveGameplayEffectStackChangedDelegate onStackChangedEvent;
        public event ActiveGameplayEffectTimeChangedDelegate onTimeChangedEvent;
        public event ActiveGameplayEffectInhibitionChangedDelegate onInhibitionChangedEvent;
        
        public void OnEffectRemoved(GameplayEffectRemovalInfo removalInfo)
        {
            if (onEffectRemovedEvent != null)
            {
                onEffectRemovedEvent.Invoke(removalInfo);
            }
        }
        
        public void OnInhibitionChanged(ActiveGameplayEffect activeEffect, bool isInhibited)
        {
            if (onInhibitionChangedEvent != null)
            {
                onInhibitionChangedEvent.Invoke(activeEffect, isInhibited);
            }
        }

        public void OnStackChanged(ActiveGameplayEffect activeEffect, int newCount, int previousCount)
        {
            if (onStackChangedEvent != null)
            {
                onStackChangedEvent.Invoke(activeEffect, newCount, previousCount);
            }
        }

        public void OnTimeChanged(ActiveGameplayEffect activeEffect, float duration, float leftDuration)
        {
            if (onTimeChangedEvent != null)
            {
                onTimeChangedEvent.Invoke(activeEffect, duration, leftDuration);
            }
        }
    };
}