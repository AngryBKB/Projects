using System;
using System.Runtime.CompilerServices;
using Framework.Gameplay;

using Framework.GameplayTags;
using UnityEngine;

namespace Framework.GameplayAbilities
{
    /// <summary>
    /// Data structure that stores an instigator and related data, such as positions and targets
    /// Games can subclass this structure and add game-specific information
    /// It is passed throughout effect execution so it is a great place to track transient information about an execution
    /// </summary>
    public class GameplayEffectContext : IDisposable
    {
        private Actor instigator;
        private Actor effectCauser;
        private GameplayAbility ability;
        private int abilityLevel;
        private object source;
        private AbilitySystemComponent instigatorAbilitySystemComponent;
        
        public void CopyFrom(GameplayEffectContext other)
        {
            instigator = other.instigator;
            effectCauser = other.effectCauser;
            ability = other.ability;
            abilityLevel = other.abilityLevel;
            source = other.source;
            instigatorAbilitySystemComponent = other.instigatorAbilitySystemComponent;
        }

        public void AddInstigator(Actor inInstigator, Actor inEffectCauser)
        {
            instigator = inInstigator;
            effectCauser = inEffectCauser;
            if (instigator is IAbilitySystemInterface abilitySystemInterface)
            {
                instigatorAbilitySystemComponent = abilitySystemInterface.GetAbilitySystemComponent();
            }
            else
            {
                instigatorAbilitySystemComponent = null;
            }
        }

        [MethodImpl((MethodImplOptions)256)]
        public Actor GetInstigator()
        {
            return instigator;
        }

        [MethodImpl((MethodImplOptions)256)]
        public void SetEffectCauser(Actor inEffectCauser)
        {
            effectCauser = inEffectCauser;
        }

        [MethodImpl((MethodImplOptions)256)]
        public Actor GetEffectCauser()
        {
            return effectCauser;
        }

        [MethodImpl((MethodImplOptions)256)]
        public AbilitySystemComponent GetInstigatorAbilitySystemComponent()
        {
            return instigatorAbilitySystemComponent;
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public void SetAbility(GameplayAbility inAbility)
        {
            ability = inAbility;
            if (ability != null)
            {
                abilityLevel = ability.GetAbilityLevel();
            }
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public GameplayAbility GetAbility()
        {
            return ability;
        }

        [MethodImpl((MethodImplOptions)256)]
        public int GetAbilityLevel()
        {
            return abilityLevel;
        }

        [MethodImpl((MethodImplOptions)256)]
        public void SetSource(object inSource)
        {
            source = inSource;
        }

        [MethodImpl((MethodImplOptions)256)]
        public object GetSource()
        {
            return source;
        }

        public void AddOrigin(Vector3 origin)
        {
            
        }

        public void AddHitResult(RaycastHit hitResult)
        {
            
        }

        public void AddEndPoint(Vector3 endPoint)
        {
            
        }
        
        public void GetOwnedGameplayTags(ref GameplayTagContainer tagContainer)
        {
            if (instigator is IGameplayTagAssetInterface tagInterface)
            {
                tagInterface.GetOwnedGameplayTags(ref tagContainer);
            }
            else if (instigatorAbilitySystemComponent != null)
            {
                instigatorAbilitySystemComponent.GetOwnedGameplayTags(ref tagContainer);
            }
        }

        public void Dispose()
        {
            instigator = null;
            effectCauser = null;
            ability = null;
            abilityLevel = 0;
            source = null;
            instigatorAbilitySystemComponent = null;
        }

        public override string ToString()
        {
            if (instigator != null)
            {
                return instigator.name;
            }
            
            return "none";
        }
    }
}