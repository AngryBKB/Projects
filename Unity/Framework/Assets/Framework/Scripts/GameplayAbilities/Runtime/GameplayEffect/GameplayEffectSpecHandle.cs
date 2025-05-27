using System;
using System.Runtime.CompilerServices;
using Framework.GameplayTags;

namespace Framework.GameplayAbilities
{
    public readonly struct GameplayEffectSpecHandle : IEquatable<GameplayEffectSpecHandle>
    {
        private readonly GameplayEffectSpec spec;
        
        private static readonly GameplayEffectSpecHandle emptyHandle = new GameplayEffectSpecHandle();

        public static GameplayEffectSpecHandle empty
        {
            [MethodImpl((MethodImplOptions)256)]
            get
            {
                return emptyHandle;
            }
        }

        [MethodImpl((MethodImplOptions)256)]
        public GameplayEffectSpec Get()
        {
            return spec;
        }

        [MethodImpl((MethodImplOptions)256)]
        public GameplayEffectSpecHandle(GameplayEffectSpec spec)
        {
            this.spec = spec;
        }

        [MethodImpl((MethodImplOptions)256)]
        public bool IsValid()
        {
            return spec != null;
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public void SetSetByCallerTagMagnitude(GameplayTag gameplayTag, float magnitude)
        {
            if (IsValid())
            {
                spec.SetSetByCallerTagMagnitude(gameplayTag, magnitude);
            }
        }

        [MethodImpl((MethodImplOptions)256)]
        public override bool Equals(object obj)
        {
            return obj is GameplayEffectSpecHandle handle && Equals(handle);
        }

        [MethodImpl((MethodImplOptions)256)]
        public bool Equals(GameplayEffectSpecHandle other)
        {
            return spec == other.spec;
        }

        [MethodImpl((MethodImplOptions)256)]
        public override int GetHashCode()
        {
            if (spec == null)
            {
                return 0;
            }

            return spec.GetHashCode();
        }

        [MethodImpl((MethodImplOptions)256)]
        public static bool operator ==(GameplayEffectSpecHandle left, GameplayEffectSpecHandle right)
        {
            return left.spec == right.spec;
        }

        [MethodImpl((MethodImplOptions)256)]
        public static bool operator !=(GameplayEffectSpecHandle left, GameplayEffectSpecHandle right)
        {
            return !(left == right);
        }
    }
}