using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Framework.GameplayTags;
using Framework.Pool;

namespace Framework.GameplayAbilities
{
    public class GameplayEffectSpec : IDisposable, IResettable
    {
        internal GameplayEffect gameplayEffect;
        private GameplayEffectContextHandle context;

        private int level = -1;
        private int stackCount = 1;
        private float duration;
        private float period;
   
        private float chanceToApplyToTarget = 1;
        public TagContainerAggregator capturedSourceTags;
        public TagContainerAggregator capturedTargetTags;

        public GameplayTagContainer dynamicGrantedTags;
        public GameplayTagContainer dynamicAssetTags;
        
        private List<ModifierSpec> modifiers;
        private List<GameplayEffectModifiedAttribute> modifiedAttributes;
        public GameplayEffectAttributeCaptureSpecContainer capturedRelevantAttributes;
        private List<GameplayEffectSpecHandle> targetEffectSpecs;
        
        /** List of abilities granted by this effect */
        private List<GameplayAbilitySpecDef> grantedAbilitySpecs;
        
        private Dictionary<GameplayTag, float> setByCallerTagMagnitudes;
        
        public void Initialize(GameplayEffect inGameplayEffect, GameplayEffectContextHandle inContext, int inLevel)
        {
            gameplayEffect = inGameplayEffect;
            context = inContext;
            SetLevel(inLevel);
            
            //InitialModifiers();
            SetupAttributeCaptureDefinitions();
            capturedSourceTags.AddSpecTags(gameplayEffect.gameplayEffectTags);

            CaptureSourceActorTags();
            capturedRelevantAttributes.CaptureAttributes(context.GetInstigatorAbilitySystemComponent(), GameplayEffectAttributeCaptureSource.Source);

            CreateTargetEffectSpecs(ConditionalGameplayEffectCreatePolicy.Create);
        }

        public void InitializeFromLinkedSpec(GameplayEffect inGameplayEffect, GameplayEffectSpec originalSpec)
        {
            // We need to manually initialize the new GE spec. We want to pass on all of the tags from the originating GE *Except* for that GE's asset tags. (InheritableGameplayEffectTags).
            // But its very important that the ability tags and anything else that was added to the source tags in the originating GE carries over
            var contextHandle = originalSpec.context.Duplicate();
            
            // Make a full copy
            capturedSourceTags.Clear();
            capturedSourceTags.AddFrom(originalSpec.capturedSourceTags);

            // But then remove the tags the originating GE added
            capturedSourceTags.RemoveSpecTags(originalSpec.gameplayEffect.gameplayEffectTags);
            
            Initialize(inGameplayEffect, contextHandle, originalSpec.level);
            AbilitySystemHelper.CopyDict(ref setByCallerTagMagnitudes, originalSpec.setByCallerTagMagnitudes, GameplayTag.comparer);
        }
        
        public void CopyFrom(GameplayEffectSpec other, bool ignoreGrantedAbilities = false)
        {
            gameplayEffect = other.gameplayEffect;
            duration = other.duration;
            period = other.period;
            chanceToApplyToTarget = other.chanceToApplyToTarget;
            
            capturedSourceTags.Clear();
            capturedSourceTags.AddFrom(other.capturedSourceTags);
            
            capturedTargetTags.Clear();
            capturedTargetTags.AddFrom(other.capturedTargetTags);
            
            dynamicGrantedTags.Clear();
            dynamicGrantedTags.AddTags(other.dynamicGrantedTags);
            
            dynamicAssetTags.Clear();
            dynamicAssetTags.AddTags(other.dynamicAssetTags);
            
            AbilitySystemHelper.CopyList(ref modifiers, other.modifiers);
            AbilitySystemHelper.CopyList(ref modifiedAttributes, other.modifiedAttributes);
            AbilitySystemHelper.CopyList(ref targetEffectSpecs, other.targetEffectSpecs);
            
            if (!ignoreGrantedAbilities)
            {
                AbilitySystemHelper.CopyList(ref grantedAbilitySpecs, other.grantedAbilitySpecs);
            }
            
            AbilitySystemHelper.CopyDict(ref setByCallerTagMagnitudes, other.setByCallerTagMagnitudes, GameplayTag.comparer);

            capturedRelevantAttributes.Clear();
            capturedRelevantAttributes.AddFrom(other.capturedRelevantAttributes);
            
            stackCount = other.stackCount;
            
            context = other.context;
            level = other.level;
        }

        private void SetupAttributeCaptureDefinitions()
        {
            var captureDefinitions = ListPool<GameplayEffectAttributeCaptureDefinition>.Get();

            // Gather capture definitions from duration	
            gameplayEffect.durationMagnitude.GetAttributeCaptureDefinitions(captureDefinitions);
            foreach (var captureDefinition in captureDefinitions)
            {
                capturedRelevantAttributes.AddCaptureDefinition(captureDefinition);
            }

            // Gather all capture definitions from modifiers
            var num = gameplayEffect.modifiers.Length;
            for (var i = 0; i < num; i++)
            {
                captureDefinitions.Clear();
                gameplayEffect.modifiers[i].modifierMagnitude.GetAttributeCaptureDefinitions(captureDefinitions);
                foreach (var captureDefinition in captureDefinitions)
                {
                    capturedRelevantAttributes.AddCaptureDefinition(captureDefinition);
                }
            }
            
            // Gather all capture definitions from executions
            if (gameplayEffect.executions != null)
            {
                for (var i = 0; i < gameplayEffect.executions.Length; i++)
                {
                    captureDefinitions.Clear();
                    gameplayEffect.executions[i].GetAttributeCaptureDefinitions(captureDefinitions);
                    foreach (var captureDefinition in captureDefinitions)
                    {
                        capturedRelevantAttributes.AddCaptureDefinition(captureDefinition);
                    }
                }
            }

            ListPool<GameplayEffectAttributeCaptureDefinition>.Release(captureDefinitions);
        }

        [MethodImpl((MethodImplOptions)256)]
        public void CaptureAttributeDataFromTarget(AbilitySystemComponent target)
        {
            capturedRelevantAttributes.CaptureAttributes(target, GameplayEffectAttributeCaptureSource.Target);
        }

        [MethodImpl((MethodImplOptions)256)]
        public void RegisterLinkedAggregatorCallbacks(ActiveGameplayEffectHandle handle)
        {
            if (period <= GameplayEffect.NO_PERIOD)
            {
                capturedRelevantAttributes.RegisterLinkedAggregatorCallbacks(handle);
            }
        }

        [MethodImpl((MethodImplOptions)256)]
        public void UnregisterLinkedAggregatorCallbacks(ActiveGameplayEffectHandle handle)
        {
            capturedRelevantAttributes.UnregisterLinkedAggregatorCallbacks(handle);
        }

        private void CaptureSourceActorTags()
        {
            var tags = GameplayTagContainerPool.Get();
            context.GetOwnedGameplayTags(ref tags);
            capturedSourceTags.AddActorTags(tags);

            GameplayTagContainerPool.Release(tags);
        }

        public bool AttemptCalculateDuration(out float outDuration)
        {
            var calculatedDuration = true;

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

        [MethodImpl((MethodImplOptions)256)]
        public bool HasValidCapturedAttributes(List<GameplayEffectAttributeCaptureDefinition> definitions)
        {
            return capturedRelevantAttributes.HasValidCapturedAttributes(definitions);
        }
        
        private void InitialModifiers()
        {
            var count = gameplayEffect.modifiers.Length;
            if (modifiers != null)
            {
                if (modifiers.Count == count)
                {
                    return;
                }
                
                modifiers.Clear();
            }
            else
            {
                if (count == 0)
                {
                    return;
                }
      
                modifiers = new List<ModifierSpec>(count);
            }
            
            var spec = new ModifierSpec();
            for (var i = 0; i < count; i++)
            {
                modifiers.Add(spec);
            }
        }
        
        public int NumModifiers()
        {
            InitialModifiers();
            return modifiers == null ? 0 : modifiers.Count;
        }

        public void CalculateModifierMagnitudes()
        {
            InitialModifiers();
            if (modifiers == null)
            {
                return;
            }

            for (var i = 0; i < modifiers.Count; i++)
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
        
        public float GetModifierMagnitude(int index, bool factorInStackCount = true)
        {
            InitialModifiers();
            if (index >= 0 && modifiers != null && index < modifiers.Count)
            {
                return GetModifierMagnitudeUnsafe(index, factorInStackCount);
            }

            return 0;
        }

        [MethodImpl((MethodImplOptions)256)]
        public void SetModifierMagnitudeUnsafe(int index, float magnitude)
        {
            modifiers[index] = new ModifierSpec(magnitude);
        }

        public float GetModifierMagnitudeUnsafe(int index, bool factorInStackCount = true)
        {
            var magnitude = modifiers[index].GetEvaluatedMagnitude();

            if (factorInStackCount)
            {
                magnitude = GameplayEffectUtilities.ComputeStackedModifierMagnitude(magnitude, stackCount, gameplayEffect.modifiers[index].modifierOp);
            }
                
            return magnitude;
        }

        [MethodImpl((MethodImplOptions)256)]
        public bool HasModifiedAttributes()
        {
            return modifiedAttributes != null && modifiedAttributes.Count > 0;
        }

        [MethodImpl((MethodImplOptions)256)]
        public int NumModifiedAttributes()
        {
            return modifiedAttributes != null ? modifiedAttributes.Count : 0;
        }

        public void AddModifiedAttributeMagnitude(in GameplayAttribute attribute, float magnitude)
        {
            if (modifiedAttributes == null)
            {
                modifiedAttributes = new List<GameplayEffectModifiedAttribute>(NumModifiers());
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

        public bool GetModifiedAttribute(in GameplayAttribute attribute, out float magnitude)
        {
            if (attribute.IsValid())
            {
                var num = NumModifiedAttributes();
                if (num > 0)
                {
                    for (var i = 0; i < num; i++)
                    {
                        if (modifiedAttributes[i].attribute == attribute)
                        {
                            magnitude = modifiedAttributes[i].totalMagnitude;
                            return true;
                        }
                    }
                }
            }
            
            magnitude = 0;
            return false;
        }

        [MethodImpl((MethodImplOptions)256)]
        public void ClearModifiedAttributes()
        {
            if (modifiedAttributes != null)
            {
                modifiedAttributes.Clear();
            }
        }

        public void CreateTargetEffectSpecs(ConditionalGameplayEffectCreatePolicy policy)
        {
            if (gameplayEffect.conditionalGameplayEffects != null && gameplayEffect.conditionalGameplayEffects.Length > 0)
            {
                var tags = capturedSourceTags.GetActorTags();
                foreach (var conditionalEffect in gameplayEffect.conditionalGameplayEffects)
                {
                    if (conditionalEffect.createPolicy == policy && conditionalEffect.CanApply(tags, level))
                    {
                        var specHandle = conditionalEffect.CreateSpec(context, level);
                        if (specHandle.IsValid())
                        {
                            if (targetEffectSpecs == null)
                            {
                                targetEffectSpecs = new List<GameplayEffectSpecHandle>();
                            }

                            targetEffectSpecs.Add(specHandle);
                        }
                    }
                }
            }
        }

        [MethodImpl((MethodImplOptions)256)]
        public bool HasTargetEffectSpecs()
        {
            return targetEffectSpecs != null && targetEffectSpecs.Count > 0;
        }

        [MethodImpl((MethodImplOptions)256)]
        public int NumTargetEffectSpecs()
        {
            return targetEffectSpecs != null ? targetEffectSpecs.Count : 0;
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public GameplayEffectSpecHandle GetTargetEffectSpecUnsafe(int i)
        {
            return targetEffectSpecs[i];
        }

        [MethodImpl((MethodImplOptions)256)]
        public bool HasGrantedAbilities()
        {
            return grantedAbilitySpecs != null && grantedAbilitySpecs.Count > 0;
        }

        [MethodImpl((MethodImplOptions)256)]
        public int NumGrantedAbilities()
        {
            return grantedAbilitySpecs != null ? grantedAbilitySpecs.Count : 0;
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public GameplayAbilitySpecDef GetGrantedAbility(int i)
        {
            if (grantedAbilitySpecs == null || i >= grantedAbilitySpecs.Count)
            {
                return GameplayAbilitySpecDef.empty;
            }
            
            return grantedAbilitySpecs[i];
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public GameplayAbilitySpecDef GetGrantedAbilityUnsafe(int i)
        {
            return grantedAbilitySpecs[i];
        }

        [MethodImpl((MethodImplOptions)256)]
        public void SetGrantedAbilityUnsafe(int i, GameplayAbilitySpecDef def)
        {
            grantedAbilitySpecs[i] = def;
        }

        public void AddGrantedAbility(in GameplayAbilitySpecDef def)
        {
            if (grantedAbilitySpecs == null)
            {
                grantedAbilitySpecs = new List<GameplayAbilitySpecDef>();
            }

            grantedAbilitySpecs.Add(def);
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public GameplayEffect GetGameplayEffect()
        {
            return gameplayEffect;
        }

        [MethodImpl((MethodImplOptions)256)]
        public GameplayTagContainer GetGameplayEffectTags()
        {
            return gameplayEffect.gameplayEffectTags;
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public GameplayEffectContextHandle GetContext()
        {
            return context;
        }

        [MethodImpl((MethodImplOptions)256)]
        public void SetContext(GameplayEffectContextHandle newContext)
        {
            context = newContext;
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public int GetLevel()
        {
            return level;
        }

        public void SetLevel(int newLevel)
        {
            level = newLevel;
            if (AttemptCalculateDuration(out var outDuration))
            {
                SetDuration(outDuration);
            }
            
            period = gameplayEffect.period.GetValueAtLevel(level);
            chanceToApplyToTarget = gameplayEffect.chanceToApplyToTarget.GetValueAtLevel(level);
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public int GetStackCount()
        {
            return stackCount;
        }

        [MethodImpl((MethodImplOptions)256)]
        public void SetStackCount(int count)
        {
            stackCount = count;
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public float GetDuration()
        {
            return duration;
        }

        [MethodImpl((MethodImplOptions)256)]
        public void SetDuration(float value)
        {
            duration = value;
        }

        [MethodImpl((MethodImplOptions)256)]
        public float GetPeriod()
        {
            return period;
        }

        [MethodImpl((MethodImplOptions)256)]
        public float GetChanceToApplyToTarget()
        {
            return chanceToApplyToTarget;
        }
        
        [MethodImpl((MethodImplOptions)256)]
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
                    if (AbilitySystemLog.IsErrorAllowed())
                    {
                        AbilitySystemLog.Error("FGameplayEffectSpec::GetMagnitude called for Data {0} on Def {1} when magnitude had not yet been set by caller.", gameplayTag.ToString(), gameplayEffect.name);
                    }
                }
            }
            
            return magnitude;
        }
        
        public void MergeSetByCallerMagnitudes(Dictionary<GameplayTag, float> magnitudes, bool updateExist = true)
        {
            if (magnitudes == null)
            {
                return;
            }

            EnsureSetByCallerTagMagnitudes();
            foreach (var magnitude in magnitudes)
            {
                var key = magnitude.Key;
                if (updateExist || !setByCallerTagMagnitudes.ContainsKey(key))
                {
                    setByCallerTagMagnitudes[key] = magnitude.Value;
                }
            }
        }
        
        public void SetSetByCallerTagMagnitude(GameplayTag gameplayTag, float magnitude)
        {
            EnsureSetByCallerTagMagnitudes();
            setByCallerTagMagnitudes[gameplayTag] = magnitude;
        }

        public void RemoveSetByCallerTagMagnitude(GameplayTag gameplayTag)
        {
            if (setByCallerTagMagnitudes != null)
            {
                setByCallerTagMagnitudes.Remove(gameplayTag);
            }
        }

        private void EnsureSetByCallerTagMagnitudes()
        {
            if (setByCallerTagMagnitudes == null)
            {
                setByCallerTagMagnitudes = new Dictionary<GameplayTag, float>(4, GameplayTag.comparer);
            }
        }

        public void GetAllAssetTags(ref GameplayTagContainer container)
        {
            if (container == GameplayTagContainer.Empty)
            {
                container = new GameplayTagContainer();
            }
            
            container.AddTags(dynamicAssetTags);
            if (gameplayEffect != null)
            {
                container.AddTags(gameplayEffect.gameplayEffectTags);
            }
        }

        public GameplayTagContainer GetAllAssetTags()
        {
            var container = new GameplayTagContainer();
            GetAllAssetTags(ref container);
            return container;
        }

        public void GetAllGrantedTags(ref GameplayTagContainer container)
        {
            if (container == GameplayTagContainer.Empty)
            {
                container = new GameplayTagContainer();
            }
            
            container.AddTags(dynamicGrantedTags);
            if (gameplayEffect != null)
            {
                container.AddTags(gameplayEffect.ownedTagsContainer);
            }
        }
        
        public GameplayTagContainer GetAllGrantedTags()
        {
            var container = new GameplayTagContainer();
            GetAllGrantedTags(ref container);
            return container;
        }

        public void Reset()
        {
            gameplayEffect = null;
            if (context.IsValid())
            {
                //AbilitySystemGlobals.Get().ReleaseGameplayEffectContext(context);
                context = GameplayEffectContextHandle.empty;
            }

            level = -1;
            stackCount = 1;
            duration = 0;
            period = 0;

            chanceToApplyToTarget = 1;

            capturedSourceTags.Clear();
            capturedTargetTags.Clear();

            dynamicGrantedTags.Clear();
            dynamicAssetTags.Clear();
            
            capturedRelevantAttributes.Clear();

            if (modifiers != null)
            {
                modifiers.Clear();
            }
            
            if (modifiedAttributes != null)
            {
                modifiedAttributes.Clear();
            }

            if (targetEffectSpecs != null)
            {
                foreach (var specHandle in targetEffectSpecs)
                {
                    ReferencePool<GameplayEffectSpec>.Release(specHandle.Get());
                }
                
                targetEffectSpecs.Clear();
            }

            if (grantedAbilitySpecs != null)
            {
                grantedAbilitySpecs.Clear();
            }

            if (setByCallerTagMagnitudes != null)
            {
                setByCallerTagMagnitudes.Clear();
            }
        }
        
        public void Dispose()
        {
            Reset();
        }
    }
}