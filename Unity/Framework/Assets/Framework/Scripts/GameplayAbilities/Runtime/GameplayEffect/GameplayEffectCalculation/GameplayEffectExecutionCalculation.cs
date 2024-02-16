using UnityEngine;

namespace Framework.GameplayAbilities
{
    public abstract class GameplayEffectExecutionCalculation : GameplayEffectCalculation
    {
        public abstract void Execute(in GameplayEffectCustomExecutionParameters parameters, out GameplayEffectCustomExecutionOutput outExecutionOutput);
    }

    public struct GameplayEffectCustomExecutionParameters
    {
        
    }

    public struct GameplayEffectCustomExecutionOutput
    {
        
    }
}