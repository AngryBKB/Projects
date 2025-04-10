using System;
using Framework.Gameplay;
using UnityEngine;

namespace Framework.GameplayAbilities
{
    public class GameplayAbilityTargetActor : Actor
    {
        [SerializeField]
        public bool destroyOnConfirmation;
        
        protected GameplayAbility ability;
        
        public Action<GameplayAbilityTargetDataHandle> onTargetDataReady;
        public Action onCanceled;

        public virtual void StartTargeting(GameplayAbility inAbility)
        {
            ability = inAbility;
        }

        public virtual void ConfirmTargeting()
        {
            if (IsConfirmTargetingAllowed())
            {
                ConfirmTargetingAndContinue();
                if (destroyOnConfirmation)
                {
                    Destroy();
                }
            }
        }

        public virtual void ConfirmTargetingAndContinue()
        {
            
        }
        
        public virtual void CancelTargeting()
        {
            if (onCanceled != null)
            {
                onCanceled.Invoke();
            }
            
            Destroy();
        }
        
        public virtual bool IsConfirmTargetingAllowed()
        {
            return true;
        }

        public void Destroy()
        {
            if (this != null)
            {
                Destroy(gameObject);
            }
        }
    }
}