namespace Framework.GameplayAbilities
{
    public abstract class GameplayModMagnitudeCalculation : GameplayEffectCalculation
    {
        public abstract float CalculateBaseMagnitude(GameplayEffectSpec spec);
    }
}