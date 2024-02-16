using System.Runtime.CompilerServices;

namespace Framework.GameplayAbilities
{
    public struct GameplayAttributeData
    {
        private float baseValue;
        private float currentValue;

        private static readonly GameplayAttributeData zeroData = new GameplayAttributeData();

        public static GameplayAttributeData zero
        {
            [MethodImpl((MethodImplOptions)256)]
            get
            {
                return zeroData;
            }
        }

        public readonly float GetBaseValue()
        {
            return baseValue;
        }

        internal void SetBaseValue(float value)
        {
            baseValue = value;
        }

        public readonly float GetCurrentValue()
        {
            return currentValue;
        }

        internal void SetCurrentValue(float value)
        {
            currentValue = value;
        }
    }
}