using System.Runtime.CompilerServices;
using Framework.Gameplay;
using Framework.GameplayTags;
using UnityEngine;

namespace Framework.GameplayAbilities
{
    public readonly struct GameplayEffectContextHandle
    {
        private readonly GameplayEffectContext context;
        
        private static readonly GameplayEffectContextHandle emptyHandle = new GameplayEffectContextHandle();

        public static GameplayEffectContextHandle empty
        {
            [MethodImpl((MethodImplOptions)256)]
            get
            {
                return emptyHandle;
            }
        }

        public GameplayEffectContext Get()
        {
            return context;
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public GameplayEffectContextHandle(GameplayEffectContext context)
        {
            this.context = context;
        }

        [MethodImpl((MethodImplOptions)256)]
        public bool IsValid()
        {
            return context != null;
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public void AddInstigator(Actor inInstigator, Actor inEffectCauser)
        {
            if (IsValid())
            {
                context.AddInstigator(inInstigator, inEffectCauser);
            }
        }

        [MethodImpl((MethodImplOptions)256)]
        public Actor GetInstigator()
        {
            if (IsValid())
            {
                return context.GetInstigator();
            }
            
            return null;
        }

        [MethodImpl((MethodImplOptions)256)]
        public void SetEffectCauser(Actor inEffectCauser)
        {
            if (IsValid())
            {
                context.SetEffectCauser(inEffectCauser);
            }
        }

        [MethodImpl((MethodImplOptions)256)]
        public Actor GetEffectCauser()
        {
            if (IsValid())
            {
                return context.GetEffectCauser();
            }
            
            return null;
        }

        [MethodImpl((MethodImplOptions)256)]
        public AbilitySystemComponent GetInstigatorAbilitySystemComponent()
        {
            if (IsValid())
            {
                return context.GetInstigatorAbilitySystemComponent();
            }
            
            return null;
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public void SetAbility(GameplayAbility inAbility)
        {
            if (IsValid())
            {
                context.SetAbility(inAbility);
            }
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public GameplayAbility GetAbility()
        {
            if (IsValid())
            {
                return context.GetAbility();
            }
            
            return null;
        }

        [MethodImpl((MethodImplOptions)256)]
        public int GetAbilityLevel()
        {
            if (IsValid())
            {
                return context.GetAbilityLevel();
            }
            
            return 0;
        }

        [MethodImpl((MethodImplOptions)256)]
        public void SetSource(Actor inSource)
        {
            if (IsValid())
            {
                context.SetSource(inSource);
            }
        }

        [MethodImpl((MethodImplOptions)256)]
        public object GetSource()
        {
            if (IsValid())
            {
                return context.GetSource();
            }

            return null;
        }

        public void AddOrigin(Vector3 origin)
        {
            if (IsValid())
            {
                context.AddOrigin(origin);
            }
        }

        public void AddHitResult(RaycastHit hitResult)
        {
            if (IsValid())
            {
                context.AddHitResult(hitResult);
            }
        }

        public void AddEndPoint(Vector3 endPoint)
        {
            if (IsValid())
            {
                context.AddEndPoint(endPoint);
            }
        }

        [MethodImpl((MethodImplOptions)256)]
        public void GetOwnedGameplayTags(ref GameplayTagContainer tagContainer)
        {
            if (IsValid())
            {
                context.GetOwnedGameplayTags(ref tagContainer);
            }
        }

        public GameplayEffectContextHandle Duplicate()
        {
            if (IsValid())
            {
                var newContext = AbilitySystemGlobals.Get().AllocGameplayEffectContext();
                newContext.CopyFrom(context);
                return new GameplayEffectContextHandle(newContext);
            }

            return empty;
        }

        [MethodImpl((MethodImplOptions)256)]
        public override bool Equals(object obj)
        {
            return obj is GameplayEffectContextHandle handle && Equals(handle);
        }

        [MethodImpl((MethodImplOptions)256)]
        public bool Equals(GameplayEffectContextHandle other)
        {
            return context == other.context;
        }

        [MethodImpl((MethodImplOptions)256)]
        public override int GetHashCode()
        {
            if (context == null)
            {
                return 0;
            }

            return context.GetHashCode();
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public static bool operator ==(GameplayEffectContextHandle left, GameplayEffectContextHandle right)
        {
            return left.context == right.context;
        }

        [MethodImpl((MethodImplOptions)256)]
        public static bool operator !=(GameplayEffectContextHandle left, GameplayEffectContextHandle right)
        {
            return !(left == right);
        }

        [MethodImpl((MethodImplOptions)256)]
        public override string ToString()
        {
            if (IsValid())
            {
                return context.ToString();
            }

            return "none";
        }
    }
}