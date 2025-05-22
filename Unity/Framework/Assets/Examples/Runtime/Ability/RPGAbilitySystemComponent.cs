using System.Collections.Generic;
using Framework.Gameplay;
using Framework.GameplayAbilities;
using Framework.Logger;

namespace Examples
{
    public delegate void GameplayAbilityTargetingDelegate(GameplayAbilitySpecHandle handle);

    public class RPGAbilitySystemComponent : AbilitySystemComponent, IGenericTeamInterface
    {
        private readonly HashSet<GameplayAbilitySpecHandle> targetingHandles = new HashSet<GameplayAbilitySpecHandle>(GameplayAbilitySpecHandle.comparer);
        private event GameplayAbilityTargetingDelegate onGameplayAbilityTargetingStartEvent;
        private event GameplayAbilityTargetingDelegate onGameplayAbilityTargetingEndEvent;

        public bool IsTargeting(GameplayAbilitySpecHandle handle)
        {
            return targetingHandles.Contains(handle);
        }
        
        public void NotifyGameplayAbilityTargetingStart(GameplayAbilitySpecHandle handle)
        {
            if (targetingHandles.Contains(handle))
            {
                Log.ErrorFormat("Targeting handle already exists. handle:{0}", handle);
                return;
            }

            targetingHandles.Add(handle);
            if (onGameplayAbilityTargetingStartEvent != null)
            {
                onGameplayAbilityTargetingStartEvent.Invoke(handle);
            }
        }
        
        public void NotifyGameplayAbilityTargetingEnd(GameplayAbilitySpecHandle handle)
        {
            if (!targetingHandles.Contains(handle))
            {
                return;
            }

            targetingHandles.Remove(handle);
            if (onGameplayAbilityTargetingEndEvent != null)
            {
                onGameplayAbilityTargetingEndEvent.Invoke(handle);
            }
        }

        public void RegisterGameplayAbilityTargetingStart(GameplayAbilityTargetingDelegate onGameplayAbilityTargetingStart)
        {
            onGameplayAbilityTargetingStartEvent += onGameplayAbilityTargetingStart;
        }
        
        public void UnregisterGameplayAbilityTargetingStart(GameplayAbilityTargetingDelegate onGameplayAbilityTargetingStart)
        {
            onGameplayAbilityTargetingStartEvent -= onGameplayAbilityTargetingStart;
        }
        
        public void RegisterGameplayAbilityTargetingEnd(GameplayAbilityTargetingDelegate onGameplayAbilityTargetingEnd)
        {
            onGameplayAbilityTargetingEndEvent += onGameplayAbilityTargetingEnd;
        }
        
        public void UnregisterGameplayAbilityTargetingEnd(GameplayAbilityTargetingDelegate onGameplayAbilityTargetingEnd)
        {
            onGameplayAbilityTargetingEndEvent -= onGameplayAbilityTargetingEnd;
        }

        public GenericTeamId GetGenericTeamId()
        {
            return ((IGenericTeamInterface)abilityActorInfo.ownerActor).GetGenericTeamId();
        }
    }
}