using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Framework.Gameplay;

namespace Framework.GameplayAbilities
{
    public readonly struct ActiveGameplayEffectHandle : IEquatable<ActiveGameplayEffectHandle>
    {
        public readonly int handle;

        public bool isValid
        {
            [MethodImpl((MethodImplOptions)256)]
            get
            {
                return handle != 0;
            }
        }

        public static readonly Comparer comparer = new Comparer();
        private static readonly Dictionary<int, AbilitySystemComponent> map = new Dictionary<int, AbilitySystemComponent>(32);
        private static readonly ActiveGameplayEffectHandle emptyHandle = new ActiveGameplayEffectHandle();

        public static ActiveGameplayEffectHandle empty
        {
            [MethodImpl((MethodImplOptions)256)]
            get
            {
                return emptyHandle;
            }
        }

        [MethodImpl((MethodImplOptions)256)]
        public ActiveGameplayEffectHandle(int handle)
        {
            this.handle = handle;
        }

        [MethodImpl((MethodImplOptions)256)]
        public static ActiveGameplayEffectHandle GenerateNew(AbilitySystemComponent abilitySystemComponent = null)
        {
            var handle = new ActiveGameplayEffectHandle(HandleGenerator.GenerateNew());
            if (abilitySystemComponent != null)
            {
                map.Add(handle.handle, abilitySystemComponent);
            }

            return handle;
        }

        [MethodImpl((MethodImplOptions)256)]
        public AbilitySystemComponent GetOwningAbilitySystemComponent()
        {
            map.TryGetValue(handle, out var abilitySystemComponent);
            return abilitySystemComponent;
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public bool TryGetOwningAbilitySystemComponent(out AbilitySystemComponent abilitySystemComponent)
        {
            return map.TryGetValue(handle, out abilitySystemComponent);
        }

        [MethodImpl((MethodImplOptions)256)]
        public void Clear()
        {
            map.Remove(handle);
        }

        [MethodImpl((MethodImplOptions)256)]
        public override bool Equals(object obj)
        {
            return obj is ActiveGameplayEffectHandle specHandle && Equals(specHandle);
        }

        [MethodImpl((MethodImplOptions)256)]
        public bool Equals(ActiveGameplayEffectHandle other)
        {
            return handle == other.handle;
        }

        [MethodImpl((MethodImplOptions)256)]
        public static bool operator ==(ActiveGameplayEffectHandle left, ActiveGameplayEffectHandle right)
        {
            return left.handle == right.handle;
        }

        [MethodImpl((MethodImplOptions)256)]
        public static bool operator !=(ActiveGameplayEffectHandle left, ActiveGameplayEffectHandle right)
        {
            return !(left == right);
        }

        [MethodImpl((MethodImplOptions)256)]
        public override int GetHashCode()
        {
            return handle;
        }

        [MethodImpl((MethodImplOptions)256)]
        public override string ToString()
        {
            return handle.ToString();
        }

        public class Comparer : IEqualityComparer<ActiveGameplayEffectHandle>
        {
            public bool Equals(ActiveGameplayEffectHandle x, ActiveGameplayEffectHandle y)
            {
                return x.handle == y.handle;
            }

            public int GetHashCode(ActiveGameplayEffectHandle handle)
            {
                return handle.GetHashCode();
            }
        }
    }
}