using System;
using Framework.Gameplay;
using UnityEngine;

namespace Framework.GameplayAbilities
{
    public abstract class GameplayAbilityTargetActor : Actor
    {
        [SerializeField]
        public bool destroyOnConfirmation;

        protected GameplayAbility ability;
        
        public Action<GameplayAbilityTargetDataHandle> onTargetDataReady;
        public Action onCanceled;

        internal GameplayAbilityTargetActorPoolState poolState = GameplayAbilityTargetActorPoolState.None;

        public virtual void StartTargeting(GameplayAbility inAbility)
        {
            ability = inAbility;
        }

        public virtual void ConfirmTargeting(bool checkAllowed = true)
        {
            if (!checkAllowed || IsConfirmTargetingAllowed())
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
                if (poolState == GameplayAbilityTargetActorPoolState.Using)
                {
                    GameplayAbilityTargetActorPool.GetInstance().Release(this);
                }
                else
                {
                    Destroy(gameObject);
                }
            }
        }

        public virtual void Clear()
        {
            ability = null;
            onTargetDataReady = null;
            onCanceled = null;
        }

        // il post will generate return value
        protected internal virtual uint GetCode()
        {
            throw new NotImplementedException();
        }
    }
}