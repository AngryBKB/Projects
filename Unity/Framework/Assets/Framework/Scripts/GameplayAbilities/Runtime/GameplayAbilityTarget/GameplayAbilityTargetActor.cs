using System;
using Framework.Gameplay;
using UnityEngine;

namespace Framework.GameplayAbilities
{
    public class GameplayAbilityTargetActor : Actor
    {
        [SerializeField]
        public bool destroyOnConfirmation = false;
        
        protected GameplayAbility ability;
        
        public Action<GameplayAbilityTargetDataHandle> onTargetDataReady;
        public Action onCanceled;

        public void StartTargeting(GameplayAbility inAbility)
        {
            ability = inAbility;
        }

        public void ConfirmTargeting()
        {
            
        }

        public void CancelTargeting()
        {
            
        }

        public void BindToConfirmCancelInputs()
        {
            var actorInfo = ability.GetCurrentActorInfo();
            var abilitySystemComponent = actorInfo.abilitySystemComponent;
            if (abilitySystemComponent != null)
            {
                
            }
        }

        public void UnBindToConfirmCancelInputs()
        {
            var actorInfo = ability.GetCurrentActorInfo();
            var abilitySystemComponent = actorInfo.abilitySystemComponent;
            if (abilitySystemComponent != null)
            {
                
            }
        }
        
        public virtual bool IsConfirmTargetingAllowed()
        {
            return true;
        }
    }
}