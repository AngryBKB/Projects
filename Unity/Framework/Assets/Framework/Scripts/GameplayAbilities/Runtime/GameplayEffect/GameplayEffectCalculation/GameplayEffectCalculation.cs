using System.Collections.Generic;
using UnityEngine;

namespace Framework.GameplayAbilities
{
    public abstract class GameplayEffectCalculation : ScriptableObject
    {
        public List<GameplayEffectAttributeCaptureDefinition> GetAttributeCaptureDefinitions()
        {
            var outCaptureDefinitions = new List<GameplayEffectAttributeCaptureDefinition>();
            GetAttributeCaptureDefinitions(outCaptureDefinitions);
            
            return outCaptureDefinitions;
        }
        
        public virtual void GetAttributeCaptureDefinitions(List<GameplayEffectAttributeCaptureDefinition> outCaptureDefinitions)
        {
            
        }
    }
}