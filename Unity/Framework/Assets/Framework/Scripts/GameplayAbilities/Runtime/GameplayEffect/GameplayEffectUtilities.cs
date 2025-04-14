namespace Framework.GameplayAbilities
{
    public static class GameplayEffectUtilities
    {
        private static readonly float[] modifierOpBiases = new float[4] {0, 1, 1, 0};

        public static float GetModifierBiasByModifierOp(GameplayModOp modOp)
        {
            if (modOp >= GameplayModOp.Add && modOp < GameplayModOp.Max)
            {
                return modifierOpBiases[(int) modOp];
            }
            
            return 0;
        }

        public static float ComputeStackedModifierMagnitude(float magnitude, int stackCount, GameplayModOp modOp)
        {
            if (modOp != GameplayModOp.Override)
            {
                var bias = GetModifierBiasByModifierOp(modOp);
                magnitude -= bias;
                magnitude *= stackCount;
                magnitude += bias;
            }
            
            return magnitude;
        }
    }
}