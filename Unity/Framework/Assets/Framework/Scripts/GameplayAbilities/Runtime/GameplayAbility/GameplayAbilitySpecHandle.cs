using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Framework.Gameplay;

namespace Framework.GameplayAbilities
{
    public readonly struct GameplayAbilitySpecHandle : IEquatable<GameplayAbilitySpecHandle>
    {
        private readonly int handle;

        public bool isValid
        {
            [MethodImpl((MethodImplOptions)256)]
            get
            {
                return handle != 0;
            }
        }

        private static readonly GameplayAbilitySpecHandle emptyHandle = new GameplayAbilitySpecHandle();

        public static GameplayAbilitySpecHandle empty
        {
            [MethodImpl((MethodImplOptions)256)]
            get
            {
                return emptyHandle;
            }
        }

        [MethodImpl((MethodImplOptions)256)]
        public GameplayAbilitySpecHandle(int handle)
        {
            this.handle = handle;
        }

        [MethodImpl((MethodImplOptions)256)]
        public static GameplayAbilitySpecHandle GenerateNew()
        {
            return new GameplayAbilitySpecHandle(HandleGenerator.GenerateNew());
        }

        [MethodImpl((MethodImplOptions)256)]
        public override bool Equals(object obj)
        {
            return obj is GameplayAbilitySpecHandle specHandle && Equals(specHandle);
        }

        [MethodImpl((MethodImplOptions)256)]
        public bool Equals(GameplayAbilitySpecHandle other)
        {
            return handle == other.handle;
        }

        [MethodImpl((MethodImplOptions)256)]
        public static bool operator ==(GameplayAbilitySpecHandle left, GameplayAbilitySpecHandle right)
        {
            return left.handle == right.handle;
        }

        [MethodImpl((MethodImplOptions)256)]
        public static bool operator !=(GameplayAbilitySpecHandle left, GameplayAbilitySpecHandle right)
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
        
                
        public static readonly Comparer comparer = new Comparer();
        public class Comparer : IEqualityComparer<GameplayAbilitySpecHandle>
        {
            public bool Equals(GameplayAbilitySpecHandle x, GameplayAbilitySpecHandle y)
            {
                return x.Equals(y);
            }

            public int GetHashCode(GameplayAbilitySpecHandle gameplayTag)
            {
                return gameplayTag.GetHashCode();
            }
        }
    }
}