using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Framework.GameplayTags;
using Framework.Logger;

namespace Framework.GameplayAbilities
{
    public class GameplayEffectSpec
    {
        public readonly GameplayEffect gameplayEffect;
        private GameplayEffectContextHandle context;

        public int level = -1;
        public int stackCount = 1;
        private float duration;
        private float tickedDuration;
        private float period;
        private float tickedPeriod;
        private float chanceToApplyToTarget = 1;
        public TagContainerAggregator capturedSourceTags;
        public TagContainerAggregator capturedTargetTags;

        public GameplayTagContainer dynamicGrantedTags;
        public GameplayTagContainer dynamicAssetTags;
        
        private ModifierSpec[] modifiers;
        private List<GameplayEffectModifiedAttribute> modifiedAttributes;
        
        private Dictionary<GameplayTag, float> setByCallerTagMagnitudes;

        public GameplayEffectSpec()
        {
            
        }

        public GameplayEffectSpec(GameplayEffectSpec other)
        {
            gameplayEffect = other.gameplayEffect;
            duration = other.duration;
            tickedDuration = other.tickedDuration;
            period = other.period;
            tickedPeriod = other.tickedPeriod;
            chanceToApplyToTarget = other.chanceToApplyToTarget;
            capturedSourceTags = new TagContainerAggregator(other.capturedSourceTags);
            capturedTargetTags = new TagContainerAggregator(other.capturedTargetTags);
            
            dynamicGrantedTags = new GameplayTagContainer(other.dynamicGrantedTags);
            dynamicAssetTags = new GameplayTagContainer(other.dynamicAssetTags);

            if (other.modifiers != null && other.modifiers.Length > 0)
            {
                modifiers = new ModifierSpec[other.modifiers.Length];
                for (var i = 0; i < other.modifiers.Length; i++)
                {
                    modifiers[i] = other.modifiers[i];
                }
            }

            if (other.modifiedAttributes != null && other.modifiedAttributes.Count > 0)
            {
                modifiedAttributes = new List<GameplayEffectModifiedAttribute>(other.modifiedAttributes);
            }
            
            stackCount = other.stackCount;

            if (other.setByCallerTagMagnitudes != null && other.setByCallerTagMagnitudes.Count > 0)
            {
                setByCallerTagMagnitudes = new Dictionary<GameplayTag, float>(other.setByCallerTagMagnitudes);
            }
            
            context = other.context;
            level = other.level;
        }
        
        public GameplayEffectSpec(GameplayEffect gameplayEffect, GameplayEffectContextHandle context, int level)
        {
            this.gameplayEffect = gameplayEffect;
            this.context = context;
            SetLevel(level);
            
            Initialize();
        }

        private void Initialize()
        {
            modifiers = new ModifierSpec[gameplayEffect.modifiers.Length];
            capturedSourceTags.AddSpecTags(gameplayEffect.gameplayEffectTags);
        }

        public void Tick(float deltaTime, out bool periodExecute, out bool durationExecute)
        {
            if (period > GameplayEffect.NO_PERIOD)
            {
                tickedPeriod += deltaTime;
                periodExecute = tickedPeriod > period;
                if (periodExecute)
                {
                    tickedPeriod -= period;
                }
            }
            else
            {
                periodExecute = false;
            }

            tickedDuration += deltaTime;
            durationExecute = tickedDuration >= duration;
        }

        public void SetLevel(int newLevel)
        {
            level = newLevel;
            if (AttemptCalculateDurationFromDef(out var outDuration))
            {
                SetDuration(outDuration);
            }
            
            period = gameplayEffect.period.GetValueAtLevel(level);
            chanceToApplyToTarget = gameplayEffect.chanceToApplyToTarget.GetValueAtLevel(level);
        }

        public bool AttemptCalculateDurationFromDef(out float outDuration)
        {
            bool calculatedDuration = true;

            var durType = gameplayEffect.durationPolicy;
            if (durType == GameplayEffectDurationType.Infinite)
            {
                outDuration = GameplayEffect.INFINITE_DURATION;
            }
            else if (durType == GameplayEffectDurationType.Instant)
            {
                outDuration = GameplayEffect.INSTANT_APPLICATION;
            }
            else
            {
                // The last parameters (false, 1.f) are so that if SetByCaller hasn't been set yet, we don't warn and default
                // to 1.f. This is so that the rest of the system doesn't treat the effect as an instant effect. 1.f is arbitrary
                // and this makes it illegal to SetByCaller something into an instant effect.
                calculatedDuration = gameplayEffect.durationMagnitude.AttemptCalculateMagnitude(this, out outDuration, false, 1);
            }

            return calculatedDuration;
        }
        
        public void CalculateModifierMagnitudes()
        {
            if (modifiers == null)
            {
                return;
            }

            for (var i = 0; i < modifiers.Length; i++)
            {
                var mod = gameplayEffect.modifiers[i];
                ModifierSpec modSpec;
                if (mod.modifierMagnitude.AttemptCalculateMagnitude(this, out var magnitude))
                {
                    modSpec = new ModifierSpec(magnitude);
                }
                else
                {
                    modSpec = new ModifierSpec();
                }

                modifiers[i] = modSpec;
            }
        }

        public float CalculateModifiedDuration()
        {
            return duration;
        }

        public GameplayEffectContextHandle GetContext()
        {
            return context;
        }

        public void SetContext(GameplayEffectContextHandle newContext)
        {
            context = newContext;
        }
        
        public float GetDuration()
        {
            return duration;
        }

        public void SetDuration(float value)
        {
            duration = value;
        }

        public float GetLeftDuration()
        {
            return duration - tickedDuration;
        }

        public void SetLeftDuration(float value)
        {
            tickedDuration = duration - value;
        }

        public void ResetDuration()
        {
            tickedDuration = 0;
        }

        public float GetPeriod()
        {
            return period;
        }

        public float GetLeftPeriod()
        {
            return period - tickedPeriod;
        }

        public void SetLeftPeriod(float value)
        {
            tickedPeriod = period - value;
        }

        public void ResetPeriod()
        {
            tickedPeriod = 0;
        }

        public float GetChanceToApplyToTarget()
        {
            return chanceToApplyToTarget;
        }

        public float GetModifireMagnitude(int index)
        {
            if ( index >= 0 && modifiers != null && index < modifiers.Length)
            {
                return modifiers[index].GetEvaluatedMagnitude();
            }
            
            return 0;
        }

        public int NumModifiers()
        {
            return modifiers == null ? 0 : modifiers.Length;
        }

        public void ClearModifiedAttributes()
        {
            if (modifiedAttributes != null)
            {
                modifiedAttributes.Clear();
            }
        }

        public void AddModifiedAttributeMagnitude(GameplayAttribute attribute, float magnitude)
        {
            if (modifiedAttributes == null)
            {
                modifiedAttributes = new List<GameplayEffectModifiedAttribute>();
            }

            for (var i = 0; i < modifiedAttributes.Count; i++)
            {
                var modifiedAttribute = modifiedAttributes[i];
                if (modifiedAttribute.attribute == attribute)
                {
                    modifiedAttribute.totalMagnitude += magnitude;
                    modifiedAttributes[i] = modifiedAttribute;
                    return;
                }
            }

            {
                var modifiedAttribute = new GameplayEffectModifiedAttribute
                {
                    attribute = attribute,
                    totalMagnitude = magnitude
                };
                
                modifiedAttributes.Add(modifiedAttribute);
            }
        }
        
        public Dictionary<GameplayTag, float> GetSetByCallerTagMagnitudes()
        {
            return setByCallerTagMagnitudes;
        }

        public float GetSetByCallerTagMagnitude(GameplayTag gameplayTag, bool warnIfNotFound = true, float defaultIfNotFound = 0)
        {
            float magnitude;
            if (setByCallerTagMagnitudes != null && setByCallerTagMagnitudes.TryGetValue(gameplayTag, out var value))
            {
                magnitude = value;
            }
            else
            {
                magnitude = defaultIfNotFound;
                if (warnIfNotFound)
                {
                    Log.Error("FGameplayEffectSpec::GetMagnitude called for Data {0} on Def {1} when magnitude had not yet been set by caller.", gameplayTag.ToString(), gameplayEffect.name);
                }
            }
            
            return magnitude;
        }
        
        public void MergeSetByCallerMagnitudes(Dictionary<GameplayTag, float> magnitudes)
        {
            if (magnitudes == null)
            {
                return;
            }

            if (setByCallerTagMagnitudes == null)
            {
                setByCallerTagMagnitudes = new Dictionary<GameplayTag, float>();
            }

            foreach (var magnitude in magnitudes)
            {
                if (!setByCallerTagMagnitudes.ContainsKey(magnitude.Key))
                {
                    setByCallerTagMagnitudes[magnitude.Key] = magnitude.Value;
                }
            }
        }
        
        public void SetSetByCallerTagMagnitude(GameplayTag gameplayTag, float magnitude)
        {
            if (setByCallerTagMagnitudes == null)
            {
                setByCallerTagMagnitudes = new Dictionary<GameplayTag, float>();
            }

            setByCallerTagMagnitudes[gameplayTag] = magnitude;
        }

        public void RemoveSetByCallerTagMagnitude(GameplayTag gameplayTag)
        {
            if (setByCallerTagMagnitudes != null)
            {
                setByCallerTagMagnitudes.Remove(gameplayTag);
            }
        }
    }

    public struct TagContainerAggregator
    {
        private GameplayTagContainer capturedActorTags;
        private GameplayTagContainer capturedSpecTags;
        private GameplayTagContainer cachedAggregator;
        private bool cacheIsValid;

        public TagContainerAggregator(TagContainerAggregator other)
        {
            capturedActorTags = new GameplayTagContainer(other.cachedAggregator);
            capturedSpecTags = new GameplayTagContainer(other.capturedSpecTags);
            cachedAggregator = new GameplayTagContainer(other.cachedAggregator);
            cacheIsValid = other.cacheIsValid;
        }

        public void AddActorTags(GameplayTagContainer gameplayTags)
        {
            cacheIsValid = false;
            capturedActorTags.AddTags(gameplayTags);
        }

        public void ClearActorTags()
        {
            cacheIsValid = false;
            capturedActorTags.Clear();
        }

        public void AddSpecTags(GameplayTagContainer gameplayTags)
        {
            cacheIsValid = false;
            capturedSpecTags.AddTags(gameplayTags);
        }

        public void ClearSpecTags()
        {
            cacheIsValid = false;
            capturedSpecTags.Clear();
        }

        public GameplayTagContainer GetActorTags()
        {
            return capturedActorTags;
        }

        public GameplayTagContainer GetSpecTags()
        {
            return capturedSpecTags;
        }

        public GameplayTagContainer GetAggregatedTags()
        {
            if (!cacheIsValid)
            {
                cacheIsValid = true;
                cachedAggregator.Clear();
                cachedAggregator.AddTags(capturedActorTags);
                cachedAggregator.AddTags(capturedSpecTags);
            }
            
            return cachedAggregator;
        }

        public override string ToString()
        {
            var builder = new StringBuilder();
            ToString(builder);
            return builder.ToString();
        }

        public void ToString(StringBuilder builder)
        {
            builder.Append("ActorTags:");
            capturedActorTags.ToString(builder);
            builder.Append("   ");
            
            builder.Append("SpecTags:");
            capturedSpecTags.ToString(builder);
        }
    }

    public readonly struct ModifierSpec
    {
        /** In the event that the modifier spec requires custom magnitude calculations, this is the authoritative, last evaluated value of the magnitude */
        private readonly float evaluatedMagnitude;

        private static readonly ModifierSpec emptySpec = new ModifierSpec();

        public static ModifierSpec empty
        {
            [MethodImpl((MethodImplOptions)256)]
            get
            {
                return emptySpec;
            }
        }

        public ModifierSpec(float evaluatedMagnitude)
        {
            this.evaluatedMagnitude = evaluatedMagnitude;
        }
        
        public float GetEvaluatedMagnitude()
        {
            return evaluatedMagnitude;
        }
    };

    public struct GameplayEffectModifiedAttribute
    {
        /** The attribute that has been modified */
        public GameplayAttribute attribute;

        /** Total magnitude applied to that attribute */
        public float totalMagnitude;
    };
}