namespace Framework.GameplayAbilities
{
    public abstract class GameplayModMagnitudeCalculation : GameplayEffectCalculation
    {
        public abstract float CalculateBaseMagnitude(GameplayEffectSpec spec);

        protected bool GetCapturedAttributeMagnitude(GameplayEffectSpec spec, in GameplayEffectAttributeCaptureDefinition definition, in AggregatorEvaluateParameters parameters, out float magnitude)
        {
            magnitude = 0;

            var captureSpec = spec.capturedRelevantAttributes.FindCaptureSpecByDefinition(in definition);
            if (!captureSpec.isValid)
            {
                if (AbilitySystemLog.IsErrorAllowed())
                {
                    AbilitySystemLog.Error("GetCapturedAttributeMagnitude unable to get capture spec.");
                }

                return false;
            }

            if (!captureSpec.AttemptCalculateAttributeMagnitude(in parameters, out magnitude))
            {
                if (AbilitySystemLog.IsErrorAllowed())
                {
                    AbilitySystemLog.Error("GetCapturedAttributeMagnitude unable to calculate attribute magnitude.");
                }

                return false;
            }

            return true;
        }
    }
}