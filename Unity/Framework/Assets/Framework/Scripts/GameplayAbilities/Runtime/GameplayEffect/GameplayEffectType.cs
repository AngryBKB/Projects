using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Framework.Gameplay;
using Framework.GameplayTags;
using Framework.Pool;
using UnityEngine;

namespace Framework.GameplayAbilities
{
    /// <summary>
    /// Gameplay effect duration policies
    /// </summary>
    public enum GameplayEffectDurationType
    {
        /** This effect applies instantly */
        Instant,

        /** This effect lasts forever */
        Infinite,
        
        /** The duration of this effect will be specified by a magnitude */
        HasDuration
    }
    
    /// <summary>
    /// Enumeration of policies for dealing with the period of a gameplay effect when inhibition is removed
    /// </summary>
    public enum GameplayEffectPeriodInhibitionRemovedPolicy
    {
        /** Does not reset. The period timing will continue as if the inhibition hadn't occurred. */
        NeverReset,

        /** Resets the period. The next execution will occur one full period from when inhibition is removed. */
        ResetPeriod,

        /** Executes immediately and resets the period. */
        ExecuteAndResetPeriod,
    }

    /// <summary>
    /// Enumeration outlining the possible gameplay effect magnitude calculation policies.
    /// </summary>
    public enum GameplayEffectMagnitudeCalculation
    {
        /** Use a simple, scalable float for the calculation. */
        ScalableFloat,
        
        /** Perform a calculation based upon an attribute. */
        AttributeBased,
        
        /** Perform a custom calculation, capable of capturing and acting on multiple attributes, in either BP or native. */
        CustomCalculationClass,
        
        /** This magnitude will be set explicitly by the code/blueprint that creates the spec. */
        SetByCaller,
    }
    
    /// <summary>
    /// Enumeration for ways a single GameplayEffect asset can stack.
    /// </summary>
    public enum GameplayEffectStackingType
    {
        /** No stacking. Multiple applications of this GameplayEffect are treated as separate instances. */
        None,
        
        /** Each caster has its own stack. */
        AggregateBySource,
        
        /** Each target has its own stack. */
        AggregateByTarget,
    }
    
    /// <summary>
    /// Enumeration of policies for dealing with duration of a gameplay effect while stacking
    /// </summary>
    public enum GameplayEffectStackingDurationPolicy
    {
        /** The duration of the effect will be refreshed from any successful stack application */
        RefreshOnSuccessfulApplication,

        /** The duration of the effect will never be refreshed */
        NeverRefresh,
    }

    /// <summary>
    /// Enumeration of policies for dealing with the period of a gameplay effect while stacking
    /// </summary>
    public enum GameplayEffectStackingPeriodPolicy
    {
        /** Any progress toward the next tick of a periodic effect is discarded upon any successful stack application */
        ResetOnSuccessfulApplication,

        /** The progress toward the next tick of a periodic effect will never be reset, regardless of stack applications */
        NeverReset,
    }
    
    /// <summary>
    /// Enumeration of policies for dealing gameplay effect stacks that expire (in duration based effects).
    /// </summary>
    public enum GameplayEffectStackingExpirationPolicy
    {
        /** The entire stack is cleared when the active gameplay effect expires  */
        ClearEntireStack,

        /** The current stack count will be decremented by 1 and the duration refreshed. The GE is not "reapplied", just continues to exist with one less stacks. */
        RemoveSingleStackAndRefreshDuration,

        /** The duration of the gameplay effect is refreshed. This essentially makes the effect infinite in duration. This can be used to manually handle stack decrements via OnStackCountChange callback */
        RefreshDuration,
    }
    
    /// <summary>
    /// Defines the ways that mods will modify attributes. Numeric ones operate on the existing value, override ignores it
    /// </summary>
    public enum GameplayModOp
    {
        /** Numeric. */
        Add = 0,

        /** Numeric. */
        Multiply,

        /** Numeric. */
        Divide,

        /** Other. */
        Override, // This should always be the first non numeric ModOp

        // This must always be at the end.
        Max
    }
    
    /// <summary>
    /// Valid gameplay modifier evaluation channels; Displayed and renamed via game-specific aliases and options
    /// </summary>
    [Serializable]
    public enum GameplayModifierEvaluationChannel
    {
        Channel0,
        Channel1,
        Channel2,
        Channel3,
        Channel4,
        Channel5,
        Channel6,
        Channel7,
        Channel8,
        Channel9,
        
        End,
    }

    /// <summary>
    /// Struct representing the magnitude of a gameplay effect modifier, potentially calculated in numerous different ways
    /// </summary>
    [Serializable]
    public class GameplayEffectModifierMagnitude
    {
        [SerializeField]
        public GameplayEffectMagnitudeCalculation magnitudeCalculationType = GameplayEffectMagnitudeCalculation.ScalableFloat;

        [SerializeField]
        public ScalableFloat scalableMagnitude = new ScalableFloat();

        [SerializeField]
        public AttributeBasedFloat attributeBasedMagnitude = new AttributeBasedFloat() { coefficient = new ScalableFloat(1) };

        [SerializeField]
        public CustomCalculationBasedFloat customCalculationBasedMagnitude = new CustomCalculationBasedFloat() { coefficient = new ScalableFloat(1) };

        [SerializeField]
        public SetByCallerFloat setByCallerMagnitude = new SetByCallerFloat();

        public bool AttemptCalculateMagnitude(GameplayEffectSpec spec, out float calculatedMagnitude, bool warnIfSetByCallerFail = true, float defaultSetByCaller = 0)
        {
            var canCalc = CanCalculateMagnitude(spec);
            if (canCalc)
            {
                switch (magnitudeCalculationType)
                {
                    case GameplayEffectMagnitudeCalculation.ScalableFloat:
                        calculatedMagnitude = scalableMagnitude.GetValueAtLevel(spec.GetLevel());
                        break;
                    case GameplayEffectMagnitudeCalculation.AttributeBased:
                        calculatedMagnitude = attributeBasedMagnitude.CalculateMagnitude(spec);
                        break;
                    case GameplayEffectMagnitudeCalculation.CustomCalculationClass:
                        calculatedMagnitude = customCalculationBasedMagnitude.CalculateMagnitude(spec);
                        break;
                    case GameplayEffectMagnitudeCalculation.SetByCaller:
                        calculatedMagnitude = spec.GetSetByCallerTagMagnitude(setByCallerMagnitude.tag, warnIfSetByCallerFail, defaultSetByCaller);
                        break;
                    default:
                        calculatedMagnitude = 0;
                        break;
                }
            }
            else
            {
                calculatedMagnitude = 0;
            }

            return canCalc;
        }

        public void GetAttributeCaptureDefinitions(List<GameplayEffectAttributeCaptureDefinition> outCaptureDefinitions)
        {
            switch (magnitudeCalculationType)
            {
                case GameplayEffectMagnitudeCalculation.AttributeBased:
                    if (outCaptureDefinitions != null)
                    {
                        outCaptureDefinitions.Add(attributeBasedMagnitude.backingAttribute);
                    }

                    break;
                case GameplayEffectMagnitudeCalculation.CustomCalculationClass:
                {
                    if (customCalculationBasedMagnitude.calculationClassMagnitude != null)
                    {
                        customCalculationBasedMagnitude.calculationClassMagnitude.GetAttributeCaptureDefinitions(outCaptureDefinitions);
                    }
                }
                    break;
            }
        }

        public bool CanCalculateMagnitude(GameplayEffectSpec spec)
        {
            var captureDefinitions = ListPool<GameplayEffectAttributeCaptureDefinition>.Get();

            GetAttributeCaptureDefinitions(captureDefinitions);
            var valid = spec.HasValidCapturedAttributes(captureDefinitions);

            ListPool<GameplayEffectAttributeCaptureDefinition>.Release(captureDefinitions);
            return valid;
        }

        public GameplayEffectMagnitudeCalculation GetMagnitudeCalculationType()
        {
            return magnitudeCalculationType;
        }

        public bool AttemptRecalculateMagnitudeFromDependentAggregatorChange(GameplayEffectSpec spec, out float magnitude, Aggregator aggregator)
        {
            var captureDefinitions = ListPool<GameplayEffectAttributeCaptureDefinition>.Get();
            GetAttributeCaptureDefinitions(captureDefinitions);

            var isValid = false;
            magnitude = 0;
            foreach (var definition in captureDefinitions)
            {
                if (!definition.snapshot)
                {
                    var captureSpec = spec.capturedRelevantAttributes.FindCaptureSpecByDefinition(definition);
                    if (captureSpec.isValid && captureSpec.ShouldRefreshLinkedAggregator(aggregator))
                    {
                        isValid = AttemptCalculateMagnitude(spec, out magnitude);
                        break;
                    }
                }
            }

            ListPool<GameplayEffectAttributeCaptureDefinition>.Release(captureDefinitions);
            return isValid;
        }
    }

    /// <summary>
    /// Encapsulate require and ignore tags
    /// </summary>
    [Serializable]
    public struct GameplayTagRequirements
    {
        /** All of these tags must be present */
        public GameplayTagContainer requireTags;

        /** None of these tags may be present */
        public GameplayTagContainer ignoreTags;

        public static readonly GameplayTagRequirements emptyRequirements = new GameplayTagRequirements();

        public static GameplayTagRequirements empty
        {
            [MethodImpl((MethodImplOptions)256)]
            get
            {
                return emptyRequirements;
            }
        }

        /** True if all required tags and no ignore tags found */
        public bool RequirementsMet(in GameplayTagContainer container)
        {
            var hasRequireTags = container.HasAll(requireTags);
            var hasIgnoreTags = container.HasAny(ignoreTags);
            return hasRequireTags && !hasIgnoreTags;
        }

        /** True if neither RequireTags or IgnoreTags has any tags */
        public bool IsEmpty()
        {
            return requireTags.IsEmpty && ignoreTags.IsEmpty;
        }
    }

    /// <summary>
    /// Tells us "Who/What we" modify
    /// Does not tell us how exactly
    /// </summary>
    [Serializable]
    public struct GameplayModifierInfo
    {
        /** The Attribute we modify or the GE we modify modifies. */
        public GameplayAttribute attribute;

        /** The numeric operation of this modifier: Override, Add, Multiply, etc  */
        public GameplayModOp modifierOp;
        
        public GameplayModifierEvaluationChannel modifierEvaluationChannel;

        /** Magnitude of the modifier */
        public GameplayEffectModifierMagnitude modifierMagnitude;

        public GameplayTagRequirements sourceTags;

        public GameplayTagRequirements targetTags;

        public GameplayModifierEvaluationChannel GetModifierEvaluationChannel()
        {
            if (AbilitySystemGlobals.Get().ShouldAllowGameplayModEvaluationChannels())
            {
                return modifierEvaluationChannel;
            }

            return GameplayModifierEvaluationChannel.Channel0;
        }
    }
    
    /// <summary>
    /// Struct representing the definition of a custom execution for a gameplay effect.
    /// Custom executions run special logic from an outside class each time the gameplay effect executes.
    /// </summary>
    [Serializable]
    public struct GameplayEffectExecutionDefinition
    {
        public GameplayEffectExecutionCalculation calculationClass;

        public GameplayTagContainer passedInTags;
        
        [NonSerialized]
        public GameplayEffectExecutionScopedModifierInfo[] calculationModifiers;

        public ConditionalGameplayEffect[] conditionalGameplayEffect;
        
        public void GetAttributeCaptureDefinitions(List<GameplayEffectAttributeCaptureDefinition> outCaptureDefinitions)
        {
            if (calculationClass != null)
            {
                calculationClass.GetAttributeCaptureDefinitions(outCaptureDefinitions);
            }

            if (calculationModifiers != null)
            {
                foreach (var modifierInfo in calculationModifiers)
                {
                    modifierInfo.modifierMagnitude.GetAttributeCaptureDefinitions(outCaptureDefinitions);
                }
            }
        }
    }

    [Serializable]
    public struct GameplayEffectExecutionScopedModifierInfo
    {
        public GameplayEffectAttributeCaptureDefinition capturedAttribute;

        public GameplayModOp modifierOp;
        
        public GameplayEffectModifierMagnitude modifierMagnitude;

        public GameplayModifierEvaluationChannel modifierChannel;

        public GameplayTagRequirements sourceTags;

        public GameplayTagRequirements targetTags;
    }

    public enum ConditionalGameplayEffectCreatePolicy
    {
        Create,
        Application,
    }
    
    [Serializable]
    public struct ConditionalGameplayEffect
    {
        public GameplayEffect gameplayEffect;
        public ConditionalGameplayEffectCreatePolicy createPolicy;
        public GameplayTagContainer requireSourceTags;
        
        public readonly bool CanApply(in GameplayTagContainer sourceTags, int level)
        {
            return sourceTags.HasAll(requireSourceTags);
        }

        public readonly GameplayEffectSpecHandle CreateSpec(GameplayEffectContextHandle context, int level)
        {
            if (gameplayEffect != null)
            {
                var spec = ReferencePool<GameplayEffectSpec>.Get();
                spec.Initialize(gameplayEffect, context, level);
                return new GameplayEffectSpecHandle(spec);
            }
            
            return GameplayEffectSpecHandle.empty;
        }
    }
    
    public enum GameplayEffectAttributeCaptureSource
    {
        Source,
        Target,
    }

    [Serializable]
    public struct GameplayEffectAttributeCaptureDefinition : IEquatable<GameplayEffectAttributeCaptureDefinition>
    {
        public GameplayAttribute attributeToCapture;
        public GameplayEffectAttributeCaptureSource attributeSource;
        public bool snapshot;

        private static readonly GameplayEffectAttributeCaptureDefinition emptyDefinition = new GameplayEffectAttributeCaptureDefinition();

        public static GameplayEffectAttributeCaptureDefinition empty
        {
            [MethodImpl((MethodImplOptions) 256)] get { return emptyDefinition; }
        }

        public GameplayEffectAttributeCaptureDefinition(in GameplayAttribute attributeToCapture, GameplayEffectAttributeCaptureSource attributeSource, bool snapshot)
        {
            this.attributeToCapture = attributeToCapture;
            this.attributeSource = attributeSource;
            this.snapshot = snapshot;
        }

        public readonly override bool Equals(object obj)
        {
            return obj is GameplayEffectAttributeCaptureDefinition other && Equals(other);
        }

        public readonly bool Equals(GameplayEffectAttributeCaptureDefinition other)
        {
            return attributeToCapture == other.attributeToCapture && attributeSource == other.attributeSource && snapshot == other.snapshot;
        }

        public static bool operator ==(GameplayEffectAttributeCaptureDefinition left, GameplayEffectAttributeCaptureDefinition right)
        {
            return left.attributeToCapture == right.attributeToCapture && left.attributeSource == right.attributeSource && left.snapshot == right.snapshot;
        }

        public static bool operator !=(GameplayEffectAttributeCaptureDefinition left, GameplayEffectAttributeCaptureDefinition right)
        {
            return !(left == right);
        }

        public readonly override int GetHashCode()
        {
            return HashCode.Combine(attributeToCapture.GetHashCode(), (int)attributeSource, snapshot);
        }

        public readonly override string ToString()
        {
            return string.Format("Attribute:{0}, Capture:{1}, Snapshot:{2}", attributeToCapture.ToString(), attributeSource, snapshot);
        }

        public static readonly Comparer comparer = new Comparer();

        public class Comparer : IEqualityComparer<GameplayEffectAttributeCaptureDefinition>
        {
            public bool Equals(GameplayEffectAttributeCaptureDefinition x, GameplayEffectAttributeCaptureDefinition y)
            {
                return x.Equals(y);
            }

            public int GetHashCode(GameplayEffectAttributeCaptureDefinition definition)
            {
                return definition.GetHashCode();
            }
        }
    }

    /** Struct used to hold the result of a gameplay attribute capture; Initially seeded by definition data, but then populated by ability system component when appropriate */
    [Serializable]
    public struct GameplayEffectAttributeCaptureSpec
    {
        public readonly GameplayEffectAttributeCaptureDefinition backingDefinition;
        private Aggregator attributeAggregator;

        private static readonly GameplayEffectAttributeCaptureSpec emptySpec = new GameplayEffectAttributeCaptureSpec();

        public static GameplayEffectAttributeCaptureSpec empty
        {
            [MethodImpl((MethodImplOptions) 256)] get { return emptySpec; }
        }

        public readonly bool isValid
        {
            [MethodImpl((MethodImplOptions) 256)] get { return backingDefinition != GameplayEffectAttributeCaptureDefinition.empty; }
        }

        public GameplayEffectAttributeCaptureSpec(in GameplayEffectAttributeCaptureDefinition backingDefinition)
        {
            this.backingDefinition = backingDefinition;
            attributeAggregator = null;
        }

        public readonly bool HasValidCapture()
        {
            return attributeAggregator != null;
        }

        public readonly bool AttemptCalculateAttributeBaseValue(out float value)
        {
            if (attributeAggregator != null)
            {
                value = attributeAggregator.GetBaseValue();
                return true;
            }

            value = 0;
            return false;
        }

        public readonly bool AttemptCalculateAttributeMagnitude(in AggregatorEvaluateParameters parameters, out float value)
        {
            if (attributeAggregator != null)
            {
                value = attributeAggregator.Evaluate(in parameters);
                return true;
            }

            value = 0;
            return false;
        }

        public readonly bool AttemptCalculateAttributeMagnitudeWithBase(in AggregatorEvaluateParameters parameters, float baseValue, out float value)
        {
            if (attributeAggregator != null)
            {
                value = attributeAggregator.EvaluateWithBase(baseValue, in parameters);
                return true;
            }

            value = 0;
            return false;
        }

        public readonly bool AttemptCalculateAttributeBonusMagnitude(in AggregatorEvaluateParameters parameters, out float value)
        {
            if (attributeAggregator != null)
            {
                value = attributeAggregator.EvaluateBonus(in parameters);
                return true;
            }

            value = 0;
            return false;
        }

        public readonly bool AttemptCalculateAttributeMagnitudeUpToChannel(in AggregatorEvaluateParameters parameters, GameplayModifierEvaluationChannel finalChannel, out float value)
        {
            if (attributeAggregator != null)
            {
                value = attributeAggregator.EvaluateToChannel(in parameters, finalChannel);
                return true;
            }

            value = 0;
            return false;
        }

        public readonly bool AttemptGetAttributeAggregatorSnapshot(out Aggregator aggregator)
        {
            if (attributeAggregator != null)
            {
                aggregator = attributeAggregator.TakeSnapshotOf();
                return true;
            }

            aggregator = null;
            return false;
        }
        
        public readonly bool AttemptAttributeAggregatorSnapshot(ref Aggregator aggregator)
        {
            if (attributeAggregator != null)
            {
                attributeAggregator.TakeSnapshotOf(aggregator);
                return true;
            }

            aggregator = null;
            return false;
        }

        public readonly bool AttemptGatherAttributeMods(in AggregatorEvaluateParameters parameters, ref Dictionary<GameplayModifierEvaluationChannel, Dictionary<GameplayModOp, List<AggregatorMod>>> outModMap)
        {
            if (attributeAggregator != null)
            {
                attributeAggregator.EvaluateQualificationForAllMods(in parameters);
                attributeAggregator.GetAllAggregatorMods(ref outModMap);
                return true;
            }

            return false;
        }

        public readonly bool ForEachQualifiedAttributeMod(in AggregatorEvaluateParameters parameters, AggregatorForEachDelegate action)
        {
            if (attributeAggregator != null)
            {
                attributeAggregator.EvaluateQualificationForAllMods(in parameters);
                attributeAggregator.ForEachQualifiedAttributeMod(action);
                return true;
            }

            return false;
        }

        public Aggregator GetAggregator()
        {
            return attributeAggregator;
        }

        public void SetAggregator(Aggregator aggregator)
        {
            attributeAggregator = aggregator;
        }

        public void RegisterLinkedAggregatorCallbacks(ActiveGameplayEffectHandle handle)
        {
            if (backingDefinition.snapshot || attributeAggregator == null)
            {
                return;
            }

            attributeAggregator.AddDependent(handle);
        }

        public void UnregisterLinkedAggregatorCallbacks(ActiveGameplayEffectHandle handle)
        {
            if (backingDefinition.snapshot || attributeAggregator == null)
            {
                return;
            }

            attributeAggregator.RemoveDependent(handle);
        }

        public bool ShouldRefreshLinkedAggregator(Aggregator aggregator)
        {
            return !backingDefinition.snapshot && (aggregator == null || aggregator == attributeAggregator);
        }
    }

    public struct TagContainerAggregator
    {
        private GameplayTagContainer capturedActorTags;
        private GameplayTagContainer capturedSpecTags;
        private GameplayTagContainer cachedAggregatorTags;
        private bool cacheIsValid;

        public void AddFrom(TagContainerAggregator other)
        {
            capturedActorTags.AddTags(other.capturedActorTags);
            capturedSpecTags.AddTags(other.capturedSpecTags);
            cacheIsValid = false;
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

        public void RemoveSpecTags(GameplayTagContainer gameplayTags)
        {
            capturedSpecTags.RemoveTags(gameplayTags);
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
                cachedAggregatorTags.Clear();
                cachedAggregatorTags.AddTags(capturedActorTags);
                cachedAggregatorTags.AddTags(capturedSpecTags);
            }
            
            return cachedAggregatorTags;
        }

        public void Clear()
        {
            capturedActorTags.Clear();
            capturedSpecTags.Clear();
            cachedAggregatorTags.Clear();
            cacheIsValid = false;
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

    public struct GameplayEffectAttributeCaptureSpecContainer
    {
        private List<GameplayEffectAttributeCaptureSpec> sourceAttributes;
        private List<GameplayEffectAttributeCaptureSpec> targetAttributes;

        public void AddFrom(GameplayEffectAttributeCaptureSpecContainer other)
        {
            AbilitySystemHelper.CopyList(ref sourceAttributes, other.sourceAttributes, true);
            CopyAggregators(sourceAttributes, other.sourceAttributes);
            
            AbilitySystemHelper.CopyList(ref targetAttributes, other.targetAttributes, true);
            CopyAggregators(targetAttributes, other.targetAttributes);
        }

        private static void CopyAggregators(List<GameplayEffectAttributeCaptureSpec> source, List<GameplayEffectAttributeCaptureSpec> target)
        {
            if (target != null)
            {
                var count = target.Count;
                for (var i = 0; i < count; i++)
                {
                    var captureSpec = target[i];
                    if (captureSpec.backingDefinition.snapshot)
                    {
                        var aggregator = captureSpec.GetAggregator();
                        source[0].SetAggregator(aggregator.TakeSnapshotOf());
                    }
                }
            }
        }

        public void AddCaptureDefinition(in GameplayEffectAttributeCaptureDefinition definition)
        {
            var isSourceAttribute = definition.attributeSource == GameplayEffectAttributeCaptureSource.Source;
            ref var attributes = ref targetAttributes;
            if (isSourceAttribute)
            { 
                attributes = ref sourceAttributes;
            }
            
            if (attributes == null)
            {
                attributes = ListPool<GameplayEffectAttributeCaptureSpec>.Get(); //new List<GameplayEffectAttributeCaptureSpec>();
            }
            else
            {
                foreach (var attribute in attributes)
                {
                    if (attribute.backingDefinition == definition)
                    {
                        return;
                    }
                }
            }

            var spec = new GameplayEffectAttributeCaptureSpec(in definition);
            attributes.Add(spec);
        }

        public void CaptureAttributes(AbilitySystemComponent abilitySystemComponent, GameplayEffectAttributeCaptureSource captureSource)
        {
            if (abilitySystemComponent == null)
            {
                return;
            }
            
            var isSourceAttribute = captureSource == GameplayEffectAttributeCaptureSource.Source;
            var attributes = isSourceAttribute ? sourceAttributes : targetAttributes;
            if (attributes == null)
            {
                return;
            }

            for (var i = 0; i < attributes.Count; i++)
            {
                var spec = attributes[i];
                abilitySystemComponent.CaptureAttributeForGameplayEffect(ref spec);
                attributes[i] = spec;
            }
        }

        public GameplayEffectAttributeCaptureSpec FindCaptureSpecByDefinition(in GameplayEffectAttributeCaptureDefinition definition, bool onlyIncludeValidCapture = true)
        {
            var isSourceAttribute = definition.attributeSource == GameplayEffectAttributeCaptureSource.Source;
            var attributes = isSourceAttribute ? sourceAttributes : targetAttributes;
            if (attributes == null)
            {
                return GameplayEffectAttributeCaptureSpec.empty;
            }

            var match = GameplayEffectAttributeCaptureSpec.empty;
            foreach (var attribute in attributes)
            {
                if (attribute.backingDefinition == definition)
                {
                    match = attribute;
                    break;
                }
            }

            if (match.isValid && onlyIncludeValidCapture && !match.HasValidCapture())
            {
                match = GameplayEffectAttributeCaptureSpec.empty;
            }

            return match;
        }

        public bool HasValidCapturedAttributes(List<GameplayEffectAttributeCaptureDefinition> definitions)
        {
            var valid = true;
            foreach (var definition in definitions)
            {
                var captureSpec = FindCaptureSpecByDefinition(definition);
                if (!captureSpec.isValid)
                {
                    valid = false;
                    break;
                }
            }

            return valid;
        }

        public void RegisterLinkedAggregatorCallbacks(ActiveGameplayEffectHandle handle)
        {
            RegisterLinkedAggregatorCallbacks(sourceAttributes, handle);
            RegisterLinkedAggregatorCallbacks(targetAttributes, handle);
        }
        
        public void UnregisterLinkedAggregatorCallbacks(ActiveGameplayEffectHandle handle)
        {
            UnregisterLinkedAggregatorCallbacks(sourceAttributes, handle);
            UnregisterLinkedAggregatorCallbacks(targetAttributes, handle);
        }

        [MethodImpl((MethodImplOptions)256)]
        private static void RegisterLinkedAggregatorCallbacks(List<GameplayEffectAttributeCaptureSpec> specs, ActiveGameplayEffectHandle handle)
        {
            if (specs == null)
            {
                return;
            }
            
            foreach (var spec in specs)
            {
                spec.RegisterLinkedAggregatorCallbacks(handle);
            }
        }
        
        [MethodImpl((MethodImplOptions)256)]
        private static void UnregisterLinkedAggregatorCallbacks(List<GameplayEffectAttributeCaptureSpec> specs, ActiveGameplayEffectHandle handle)
        {
            if (specs == null)
            {
                return;
            }
            
            foreach (var spec in specs)
            {
                spec.UnregisterLinkedAggregatorCallbacks(handle);
            }
        }

        public void Clear()
        {
            if (sourceAttributes != null)
            {
                foreach (var spec in sourceAttributes)
                {
                    if (spec.backingDefinition.snapshot)
                    {
                        ReferencePool<Aggregator>.Release(spec.GetAggregator());
                    }
                }

                ListPool<GameplayEffectAttributeCaptureSpec>.Release(sourceAttributes);
                sourceAttributes = null;
            }

            if (targetAttributes != null)
            {
                foreach (var spec in targetAttributes)
                {
                    if (spec.backingDefinition.snapshot)
                    {
                        ReferencePool<Aggregator>.Release(spec.GetAggregator());
                    }
                }

                ListPool<GameplayEffectAttributeCaptureSpec>.Release(targetAttributes);
                targetAttributes = null;
            }
        }
    }
    
    /// <summary>
    /// Describes what happens when a GameplayEffect, that is granting an active ability, is removed from its owner.
    /// </summary>
    public enum GameplayEffectGrantedAbilityRemovePolicy
    {
        /** Active abilities are immediately canceled and the ability is removed. */
        CancelAbilityImmediately,
        
        /** Active abilities are allowed to finish, and then removed. */
        RemoveAbilityOnEnd,
        
        /** Granted abilities are left lone when the granting GameplayEffect is removed. */
        DoNothing,
    };
    
    public enum GameplayEffectGrantedAbilityActivatePolicy
    {
        ActivateOnGive,
        DoNothing,
    };

    /// <summary>
    /// This is data that can be used to create an FGameplayAbilitySpec. Has some data that is only relevant when granted by a GameplayEffect
    /// </summary>
    [Serializable]
    public struct GameplayAbilitySpecDef
    {
        /** What ability to grant */
        public GameplayAbility ability;
	
        /** What level to grant this ability at */
        public ScalableFloat levelScalableFloat;

        public GameplayEffectGrantedAbilityActivatePolicy activatePolicy;
        
        /** What will remove this ability later */
        public GameplayEffectGrantedAbilityRemovePolicy removalPolicy;

        /** What granted this spec, not replicated or settable in editor */
        [NonSerialized]
        public object source;

        /** SetByCaller Magnitudes that were passed in to this ability by a GE (GE's that grant abilities) */
        [NonSerialized]
        public Dictionary<GameplayTag, float> setByCallerTagMagnitudes;

        /** This handle can be set if the SpecDef is used to create a real FGameplayAbilitySpec */
        [NonSerialized]
        public GameplayAbilitySpecHandle assignedHandle;

        public static readonly GameplayAbilitySpecDef empty = new GameplayAbilitySpecDef();
    }

    [Serializable]
    public struct GameplayEffectCue
    {
        public GameplayAttribute magnitudeAttribute;
        public GameplayTagContainer gameplayCueTags;
        public float minLevel;
        public float maxLevel;
        
        public float NormalizeLevel(float level)
        {
            var range = maxLevel - minLevel;
            if (range <= 0)
            {
                return 1;
            }

            return Math.Clamp((level - minLevel) / range, 0, 1);
        }
    }

    [Serializable]
    public struct GameplayCueParameters
    {
        public GameplayEffectSpec spec;
        
        /** Magnitude of source gameplay effect, normalized from 0-1. Use this for "how strong is the gameplay effect" (0=min, 1=,max) */
        public float normalizedMagnitude;

        /** Raw final magnitude of source gameplay effect. Use this is you need to display numbers or for other informational purposes. */
        public float rawMagnitude;

        public IGameplayCustomData customParameter;

        private static readonly GameplayCueParameters emptyParameters = new GameplayCueParameters();

        public static GameplayCueParameters empty
        {
            get
            {
                return emptyParameters;
            }
        }

        public readonly Actor GetInstigator()
        {
            return spec.GetContext().GetInstigator();
        }

        public readonly object GetSource()
        {
            return spec.GetContext().GetSource();
        }
    }
}