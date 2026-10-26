using System;
using System.Runtime.CompilerServices;
using Framework.Gameplay;
using Framework.GameplayTags;
using Framework.Pool;

namespace Framework.GameplayAbilities
{
    public class ActiveGameplayEffect : IDisposable, IResettable
    {
        public ActiveGameplayEffectHandle handle;
        public GameplayEffectSpec spec;

        private float tickedDuration;
        private float tickedPeriod;
        public bool isInhibited;
        public bool isPendingRemove;

        public ActiveGameplayEffectEvents events;

        public void Init(ActiveGameplayEffectHandle inHandle, GameplayEffectSpec inSpec)
        {
            handle = inHandle;
            spec = inSpec;
        }

        public void Tick(float deltaTime, out bool periodExecute, out bool durationExecute)
        {
            var period = spec.GetPeriod();
            if (period > GameplayEffect.NO_PERIOD)
            {
                tickedPeriod += deltaTime;
                periodExecute = tickedPeriod > period;
                if (periodExecute)
                {
                    tickedPeriod -= period;
                }
            }
            else
            {
                periodExecute = false;
            }

            tickedDuration += deltaTime;
            durationExecute = spec.gameplayEffect.durationPolicy == GameplayEffectDurationType.HasDuration && tickedDuration >= spec.GetDuration();
        }

        public void CheckOngoingTagRequirements(GameplayTagContainer ownerTags, ActiveGameplayEffectsContainer owningContainer, bool checkInhibitionPeriod = true, bool invokeGameplayCueEvents = false)
        {
            var shouldBeInhibited = !spec.gameplayEffect.ongoingTagRequirements.RequirementsMet(ownerTags);
            if (isInhibited != shouldBeInhibited)
            {
                // All OnDirty callbacks must be inhibited until we update this entire GameplayEffect.
                using var locker = new ScopeLocker(owningContainer);
                isInhibited = shouldBeInhibited;

                if (isInhibited)
                {
                    // Remove our ActiveGameplayEffects modifiers with our Attribute Aggregators
                    owningContainer.RemoveActiveGameplayEffectGrantedTagsAndModifiers(this, invokeGameplayCueEvents);
                }
                else
                {
                    owningContainer.AddActiveGameplayEffectGrantedTagsAndModifiers(this, checkInhibitionPeriod, invokeGameplayCueEvents);
                }

                if (!isPendingRemove)
                {
                    events.OnInhibitionChanged(this, isInhibited);
                    owningContainer.GetOwner().NotifyActiveGameplayEffectInhibitedChange(this, isInhibited);
                }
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

        public ActiveGameplayEffectTimeInfo GetActiveGameplayEffectTimeInfo()
        {
            var timeInfo = new ActiveGameplayEffectTimeInfo(handle, spec.GetDuration(), GetDurationRemaining(), spec.GetPeriod(), GetPeriodRemaining());
            return timeInfo;
        }
        
        public void GetActiveGameplayEffectTimeInfo(ref ActiveGameplayEffectTimeInfo timeInfo)
        {
            timeInfo.handle = handle;
            timeInfo.duration = spec.GetDuration();
            timeInfo.durationRemaining = GetDurationRemaining();
            timeInfo.period = GetPeriod();
            timeInfo.periodRemaining = GetPeriodRemaining();
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public float GetDuration()
        {
            return spec.GetDuration();
        }

        [MethodImpl((MethodImplOptions)256)]
        public void SetDuration(float duration)
        {
            spec.SetDuration(duration);
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public float GetDurationRemaining()
        {
            if (spec.gameplayEffect.durationPolicy == GameplayEffectDurationType.Infinite)
            {
                return GameplayEffect.INFINITE_DURATION;
            }
            
            return spec.GetDuration() - tickedDuration;
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public void ResetDuration()
        {
            tickedDuration = 0;
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public void SetDurationRemaining(float value)
        {
            if (spec.gameplayEffect.durationPolicy == GameplayEffectDurationType.HasDuration)
            {
                tickedDuration = spec.GetDuration() - value;
                if (tickedDuration < 0)
                {
                    tickedDuration = 0;
                }
            }
        }

        [MethodImpl((MethodImplOptions)256)]
        public float GetPeriod()
        {
            return spec.GetPeriod();
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public float GetPeriodRemaining()
        {
            return spec.GetPeriod() - tickedPeriod;
        }

        [MethodImpl((MethodImplOptions)256)]
        public void SetPeriodRemaining(float value)
        {
            tickedPeriod = spec.GetPeriod() - value;
            if (tickedPeriod < 0)
            {
                tickedPeriod = 0;
            }
        }

        [MethodImpl((MethodImplOptions)256)]
        public void ResetPeriod()
        {
            tickedPeriod = 0;
        }

        public void Reset()
        {
            handle = ActiveGameplayEffectHandle.empty;
            //AbilitySystemGlobals.Get().ReleaseGameplayEffectSpec(spec);
            ReferencePool<GameplayEffectSpec>.Release(spec);
            spec = null;
            tickedDuration = 0;
            tickedPeriod = 0;
            isInhibited = false;
            isPendingRemove = false;

            events.Clear();
        }
        
        public void Dispose()
        {
            Reset();
        }
    }
}