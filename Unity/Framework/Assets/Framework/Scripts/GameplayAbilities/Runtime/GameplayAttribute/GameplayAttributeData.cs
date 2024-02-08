namespace Framework.GameplayAbilities
{
    public struct GameplayAttributeData
    {
        private float baseValue;
        private float currentValue;

        public GameplayAttributeData(float baseValue, float currentValue)
        {
            this.baseValue = baseValue;
            this.currentValue = currentValue;
        }

        public float GetBaseValue()
        {
            return baseValue;
        }

        public void SetBaseValue(float value)
        {
            baseValue = value;
        }

        public float GetCurrentValue()
        {
            return currentValue;
        }

        public void SetCurrentValue(float value)
        {
            currentValue = value;
        }
    }
}