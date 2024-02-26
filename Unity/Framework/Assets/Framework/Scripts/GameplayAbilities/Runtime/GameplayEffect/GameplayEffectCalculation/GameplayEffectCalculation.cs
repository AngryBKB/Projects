using System;
using System.Collections.Generic;
using Framework.Pool;
using UnityEngine;

namespace Framework.GameplayAbilities
{
    public abstract class GameplayEffectCalculation : ScriptableObject
    {
        [NonSerialized]
        private List<GameplayEffectAttributeCaptureDefinition> relevantAttributesToCapture;

        protected virtual void OnEnable()
        {
            
        }

        protected void AddAttributeCaptureDefinition(in GameplayEffectAttributeCaptureDefinition definition)
        {
            if (relevantAttributesToCapture == null)
            {
                //new List<GameplayEffectAttributeCaptureDefinition>(8);
                relevantAttributesToCapture = ListPool<GameplayEffectAttributeCaptureDefinition>.Get();
            }

            if (!relevantAttributesToCapture.Contains(definition))
            {
                relevantAttributesToCapture.Add(definition);
            }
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
        
        protected virtual void OnDestroy()
        {
            ListPool<GameplayEffectAttributeCaptureDefinition>.Release(relevantAttributesToCapture);
        }
    }
}