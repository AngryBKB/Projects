using System.Collections.Generic;
using UnityEngine;

namespace Framework.GameplayAbilities
{
    public abstract class GameplayEffectCalculation : ScriptableObject
    {
        private List<GameplayEffectAttributeCaptureDefinition> relevantAttributesToCapture;

        protected void AddAttributeCaptureDefinition(in GameplayEffectAttributeCaptureDefinition definition)
        {
            if (relevantAttributesToCapture == null)
            {
                relevantAttributesToCapture = new List<GameplayEffectAttributeCaptureDefinition>(8);
            }

            relevantAttributesToCapture.Add(definition);
        }

        public List<GameplayEffectAttributeCaptureDefinition> GetAttributeCaptureDefinitions()
        {
            return relevantAttributesToCapture;
        }

        public void GetAttributeCaptureDefinitions(List<GameplayEffectAttributeCaptureDefinition> outCaptureDefinitions)
        {
            if (outCaptureDefinitions != null && relevantAttributesToCapture != null)
            {
                outCaptureDefinitions.AddRange(relevantAttributesToCapture);
            }
        }
    }
}