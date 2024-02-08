using System.Runtime.CompilerServices;

namespace Framework.GameplayAbilities
{
    public readonly struct ActiveGameplayEffectHandle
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
        public static ActiveGameplayEffectHandle GenerateNew()
        {
            return new ActiveGameplayEffectHandle(HandleGenerator.GenerateNew());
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
    }
}