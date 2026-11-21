using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Framework.Extension;
using Framework.Gameplay;
using Framework.GameplayTags;
using Framework.Pool;

namespace Framework.GameplayAbilities
{
    public class ActiveGameplayEffectsContainer : IEnumerable<ActiveGameplayEffect>, IScopeLockable
    {
        private AbilitySystemComponent owner;
        private readonly List<ActiveGameplayEffect> gameplayEffects = new List<ActiveGameplayEffect>();
        private readonly List<ActiveGameplayEffect> pendingAddEffects = new List<ActiveGameplayEffect>();

        private readonly List<GameplayEffect> applicationImmunityQueryEffects = new List<GameplayEffect>();
        internal GameplayTagCountContainer applicationImmunityGameplayTagCountContainer = new GameplayTagCountContainer();
        private readonly Dictionary<GameplayTag, HashSet<ActiveGameplayEffectHandle>> activeEffectTagDependencies = new Dictionary<GameplayTag, HashSet<ActiveGameplayEffectHandle>>(GameplayTag.comparer);

        private event AnyGameplayAttributeValueChangedDelegate onAnyGameplayAttributeValueChangedEvent;
        private readonly Dictionary<GameplayAttribute, GameplayAttributeValueChangedDelegate> gameplayAttributeValueChangedDelegates = new Dictionary<GameplayAttribute, GameplayAttributeValueChangedDelegate>(GameplayAttribute.comparer);
        private readonly Dictionary<GameplayAttribute, Aggregator> attributeAggregatorMap = new Dictionary<GameplayAttribute, Aggregator>(GameplayAttribute.comparer);
        
        public int scopeLockCount { get; set; }
        private int pendingRemoves;
        private GameplayEffectModCallbackData? currentModCallbackData;

        public ActiveGameplayEffectsContainer()
        {
            applicationImmunityGameplayTagCountContainer.Init();
        }
        
        public void RegisterWithOwner(AbilitySystemComponent inOwner)
        {
            if (inOwner != null && inOwner != owner)
            {
                owner = inOwner;
                owner.RegisterGenericGameplayTagEvent(GameplayTagEventType.AnyCountChange, OnOwnerTagChange);
            }
        }

        public void Unregister()
        {
            if (owner != null)
            {
                owner.UnregisterGenericGameplayTagEvent(GameplayTagEventType.AnyCountChange, OnOwnerTagChange);
                owner = null;
            }

            ClearAllAttributeAggregators();
        }

        public void Tick(float deltaTime)
        {
            using var locker = new ScopeLocker(this);

            var count = gameplayEffects.Count;
            for (var i = 0; i < count; i++)
            {
                var effect = gameplayEffects[i];
                if (effect.isPendingRemove)
                {
                    continue;
                }
                
                effect.Tick(deltaTime, out var periodExecute, out var durationExecute);
                if (periodExecute)
                {
                    owner.ExecutePeriodicEffect(effect.handle);
                }

                if (durationExecute)
                {
                    owner.CheckDurationExpired(effect.handle);
                }
            }
        }
        
        private float GetAttributeBaseValue(in GameplayAttribute attribute)
        {
            float value;
            if (owner != null)
            {
                value = owner.GetAttributeBaseValue(in attribute);
            }
            else
            {
                value = 0;
                if (AbilitySystemLog.IsWarningAllowed())
                {
                    AbilitySystemLog.Warning("No Owner for FActiveGameplayEffectsContainer in GetAttributeBaseValue");
                }
            }

            return value;
        }

        public void SetAttributeBaseValue(in GameplayAttribute attribute, float value)
        {
            var attributeSet = owner.GetAttributeSet(in attribute);
            if (attributeSet == null)
            {
                if (AbilitySystemLog.IsWarningAllowed())
                {
                    AbilitySystemLog.Warning("Unable to get attribute set for attribute {0}", attribute.GetName());
                }
                
                return;
            }

            var oldValue = attributeSet.GetAttributeBaseValue(in attribute);
            attributeSet.PreAttributeBaseChange(in attribute, ref value);
            attributeSet.SetAttributeBaseValueInternal(in attribute, value);

            if (attributeAggregatorMap.TryGetValue(attribute, out var aggregator))
            {
                // There is an aggregator for this attribute, so set the base value. The dirty callback chain
                // will update the actual AttributeSet property value for us.
                aggregator.SetBaseValue(value);
            }
            else
            {
                UpdateAttributeValueInternal(in attribute, value);
            }

            attributeSet.PostAttributeBaseChange(in attribute, oldValue, value);
        }
        
        public void ApplyModToAttribute(in GameplayAttribute attribute, GameplayModOp modOp, float magnitude, in GameplayEffectModCallbackData? modData = null)
        {
            currentModCallbackData = modData;
            var currentBase = GetAttributeBaseValue(in attribute);
            var newBase = Aggregator.StaticExecModOnBaseValue(currentBase, modOp, magnitude);
            SetAttributeBaseValue(in attribute, newBase);

            if (currentModCallbackData != null)
            {
                // We expect this to be cleared for us in UpdateAttributeValueInternal
                if (AbilitySystemLog.IsWarningAllowed())
                {
                    AbilitySystemLog.Warning("FActiveGameplayEffectsContainer::ApplyModToAttribute CurrentModCallbackData was not consumed For attribute {0} on {1}.", attribute.GetName(), owner.name);
                }
                
                currentModCallbackData = null;
            }
        }
        
        public ActiveGameplayEffect ApplyGameplayEffectSpec(GameplayEffectSpec spec, out bool foundExistingStackableGE)
        {
            foundExistingStackableGE = false;
            if (owner == null)
            {
                return null;
            }
            
            using var locker = new ScopeLocker(this);

            if (spec.gameplayEffect == null)
            {
                if (AbilitySystemLog.IsErrorAllowed())
                {
                    AbilitySystemLog.Error("Tried to apply GE with no GameplayEffect (context == {0})", spec.GetContext().ToString());
                }
                
                return null;
            }
            
            var existingStackableActiveEffect = FindStackableActiveGameplayEffect(spec);
            var setDuration = true;
            var setPeriod = true;
            var startingStackCount = 0;
            var newStackCount = 0;
            ActiveGameplayEffect appliedActiveEffect;

            if (existingStackableActiveEffect != null)
            {
                foundExistingStackableGE = true;
                var existingSpec = existingStackableActiveEffect.spec;
                startingStackCount = existingSpec.GetStackCount();

                if (startingStackCount == existingSpec.gameplayEffect.stackLimitCount)
                {
                    if (!HandleActiveGameplayEffectStackOverflow(existingStackableActiveEffect, existingSpec, spec))
                    {
                        return null;
                    }
                }

                newStackCount = startingStackCount + spec.GetStackCount();
                if (existingSpec.gameplayEffect.stackLimitCount > 0)
                {
                    newStackCount = Math.Min(newStackCount, existingSpec.gameplayEffect.stackLimitCount);
                }

                if (existingSpec.dynamicGrantedTags != spec.dynamicGrantedTags)
                {
                    if (AbilitySystemLog.IsErrorAllowed())
                    {
                        AbilitySystemLog.Error("While adding a stack of the gameplay effect: {0}, the old stack and the new application had different dynamically granted tags, which is currently not resolved properly!", spec.gameplayEffect.name);
                    }
                }

                if (existingSpec.dynamicAssetTags != spec.dynamicAssetTags)
                {
                    if (AbilitySystemLog.IsErrorAllowed())
                    {
                        AbilitySystemLog.Error("While adding a stack of the gameplay effect: {0}, the old stack and the new application had different dynamic asset tags, which is currently not resolved properly!", spec.gameplayEffect.name);
                    }
                }

                existingSpec.UnregisterLinkedAggregatorCallbacks(existingStackableActiveEffect.handle);
                
                // We only grant abilities on the first apply. So we *dont* want the new spec's GrantedAbilitySpecs list
                existingStackableActiveEffect.spec.CopyFrom(spec, true);
                existingStackableActiveEffect.spec.SetStackCount(newStackCount);

                if (existingSpec.gameplayEffect.stackDurationRefreshPolicy == GameplayEffectStackingDurationPolicy.NeverRefresh)
                {
                    setDuration = false;
                }

                if (existingSpec.gameplayEffect.stackPeriodResetPolicy == GameplayEffectStackingPeriodPolicy.NeverReset)
                {
                    setPeriod = false;
                }

                appliedActiveEffect = existingStackableActiveEffect;
            }
            else
            {
                var newHandle = ActiveGameplayEffectHandle.GenerateNew(owner);
                var appliedSpec = ReferencePool.Get<GameplayEffectSpec>();
                appliedSpec.CopyFrom(spec);
                
                appliedActiveEffect = ReferencePool.Get<ActiveGameplayEffect>();
                appliedActiveEffect.Init(newHandle, appliedSpec);
                if (this.IsLocked())
                {
                    pendingAddEffects.Add(appliedActiveEffect);
                }
                else
                {
                    gameplayEffects.Add(appliedActiveEffect);
                }
            }

            var appliedEffectSpec = appliedActiveEffect.spec;
            
            // Make sure our target's tags are collected, so we can properly filter infinite effects
            appliedEffectSpec.capturedTargetTags.ClearActorTags();
            appliedEffectSpec.capturedTargetTags.AddActorTags(owner.GetOwnedGameplayTags());

            appliedEffectSpec.CaptureAttributeDataFromTarget(owner);
            
            // Register Source and Target non snapshot capture delegates here
            appliedEffectSpec.RegisterLinkedAggregatorCallbacks(appliedActiveEffect.handle);

            if (appliedEffectSpec.GetPeriod() <= GameplayEffect.NO_PERIOD)
            {
                appliedEffectSpec.CalculateModifierMagnitudes();
                if (!appliedEffectSpec.HasModifiedAttributes())
                {
                    var numModifiers = spec.NumModifiers();
                    for (var i = 0; i < numModifiers; i++)
                    {
                        var modInfo = spec.gameplayEffect.modifiers[i];
                        var magnitude = spec.GetModifierMagnitudeUnsafe(i);
                        appliedEffectSpec.AddModifiedAttributeMagnitude(modInfo.attribute, magnitude);
                    }
                }
            }
            
            if (appliedEffectSpec.AttemptCalculateDuration(out var duration))
            {
                appliedEffectSpec.SetDuration(duration);
            }
            // else if (appliedEffectSpec.gameplayEffect.durationMagnitude.GetMagnitudeCalculationType() == GameplayEffectMagnitudeCalculation.SetByCaller)
            // {
            //     appliedEffectSpec.gameplayEffect.durationMagnitude.AttemptCalculateMagnitude(appliedEffectSpec, out duration);
            //     appliedEffectSpec.SetDuration(duration);
            // }
            
            if (setDuration)
            {
                if (foundExistingStackableGE)
                {
                    RestartActiveGameplayEffectDuration(appliedActiveEffect);
                }
                else
                {
                    appliedActiveEffect.ResetDuration();
                }
            }
            
            if (setPeriod && appliedEffectSpec.GetPeriod() > GameplayEffect.NO_PERIOD)
            {
                appliedActiveEffect.ResetPeriod();
                if (appliedEffectSpec.gameplayEffect.executePeriodicEffectOnApplication)
                {
                    owner.ExecutePeriodicEffect(appliedActiveEffect.handle);
                }
            }

            if (existingStackableActiveEffect != null)
            {
                OnStackCountChange(existingStackableActiveEffect, startingStackCount, newStackCount);
            }
            else
            {
                OnActiveGameplayEffectAddedInternal(appliedActiveEffect);
            }
            
            return appliedActiveEffect;
        }
        
        public bool HasApplicationImmunityToSpec(GameplayEffectSpec spec, out ActiveGameplayEffect immunityEffect)
        {
            var aggregatedTags = spec.capturedSourceTags.GetAggregatedTags();
            if (aggregatedTags.HasAny(applicationImmunityGameplayTagCountContainer.GetExplicitGameplayTags()))
            {
                foreach (var effect in this)
                {
                    if (!effect.spec.gameplayEffect.grantedApplicationImmunityTags.IsEmpty() && effect.spec.gameplayEffect.grantedApplicationImmunityTags.RequirementsMet(aggregatedTags))
                    {
                        immunityEffect = effect;
                        return true;
                    }
                }
                
                if (AbilitySystemLog.IsErrorAllowed())
                {
                    AbilitySystemLog.Error("Application Immunity was triggered for Applied GE: {0}. But no GE was found in the Active GameplayEffects list with matching tags: {1}", spec.gameplayEffect.name, aggregatedTags.ToString());
                }
            }

            foreach (var queryEffect in applicationImmunityQueryEffects)
            {
                if (queryEffect.grantedApplicationImmunityQuery.Match(spec))
                {
                    foreach (var effect in this)
                    {
                        if (effect.spec.gameplayEffect == queryEffect)
                        {
                            immunityEffect = effect;
                            return true;
                        }
                    }

                    if (AbilitySystemLog.IsErrorAllowed())
                    {
                        AbilitySystemLog.Error("Application Immunity was triggered for Applied GE: {0} by Granted GE: {1}. But this GE was not found in the Active GameplayEffects list!", spec.gameplayEffect.name, queryEffect.name);
                    }
                    
                    break;
                }
            }

            immunityEffect = null;
            return false;
        }
        
        public void ExecutePeriodicGameplayEffect(ActiveGameplayEffectHandle handle)
        {
            using var locker = new ScopeLocker(this);
            var activeEffect = GetActiveGameplayEffect(handle);
            if (activeEffect != null)
            {
                ExecutePeriodicGameplayEffectInternal(activeEffect);
            }
        }

        private void ExecutePeriodicGameplayEffectInternal(ActiveGameplayEffect activeEffect)
        {
            if (activeEffect.isInhibited)
            {
                return;
            }
        
            using var locker = new ScopeLocker(this);
            
            activeEffect.spec.ClearModifiedAttributes();
            ExecuteActiveEffectsFrom(activeEffect.spec);

            var sourceASC = activeEffect.spec.GetContext().GetInstigatorAbilitySystemComponent();
            owner.NotifyPeriodicGameplayEffectExecuteOnSelf(sourceASC, activeEffect.spec, activeEffect.handle);
            
            if (sourceASC)
            {
                sourceASC.NotifyPeriodicGameplayEffectExecuteOnTarget(owner, activeEffect.spec, activeEffect.handle);
            }
        }

        public void ExecuteActiveEffectsFrom(GameplayEffectSpec spec)
        {
            if (owner == null)
            {
                return;
            }
            
            spec.capturedTargetTags.ClearActorTags();
            spec.capturedTargetTags.AddActorTags(owner.GetOwnedGameplayTags());
            
            spec.CalculateModifierMagnitudes();
            
            var modifierSuccessfullyExecuted = false;
            var numModifiers = spec.NumModifiers();
            for (var i = 0; i < numModifiers; i++)
            {
                var modInfo = spec.gameplayEffect.modifiers[i];
                var magnitude = spec.GetModifierMagnitudeUnsafe(i);
                var evalData = new GameplayModifierEvaluatedData(modInfo.attribute, modInfo.modifierOp, magnitude);
                modifierSuccessfullyExecuted |= ExecuteModInternal(spec, evalData);
            }

            var gameplayCuesWereManuallyHandled = false;

            var conditionalEffectSpecs = ListPool.Get<GameplayEffectSpecHandle>();
            foreach (var execution in spec.gameplayEffect.executions)
            {
                var runConditionalEffects = true; // Default to true if there is no CalculationClass specified.
                if (execution.calculationClass != null)
                {
                    var executionParams = new GameplayEffectCustomExecutionParameters(spec, owner, execution.passedInTags, execution.calculationModifiers);
                    execution.calculationClass.Execute(in executionParams, out var executionOutput);

                    runConditionalEffects = executionOutput.ShouldTriggerConditionalGameplayEffects();

                    if (executionOutput.HasOutputModifiers())
                    {
                        var applyStackCountToEmittedMods = !executionOutput.IsStackCountHandledManually();
                        var specStackCount = spec.GetStackCount();

                        var outModifiers = executionOutput.GetOutputModifiers();
                        for (var i = 0; i < outModifiers.Count; i++)
                        {
                            var modifier = outModifiers[i];
                            if (applyStackCountToEmittedMods && specStackCount > 1)
                            {
                                var mod = GameplayEffectUtilities.ComputeStackedModifierMagnitude(modifier.magnitude, specStackCount, modifier.modOp);
                                modifier.magnitude = mod;
                            }
                            
                            modifierSuccessfullyExecuted |= ExecuteModInternal(spec, modifier);
                        }
                    }

                    if (executionOutput.AreGameplayCuesHandledManually())
                    {
                        gameplayCuesWereManuallyHandled = true;
                    }
                    
                    executionOutput.Dispose();
                    executionParams.Dispose();
                }

                if (runConditionalEffects)
                {
                    var level = spec.GetLevel();
                    foreach (var conditionalEffect in execution.conditionalGameplayEffect)
                    {
                        if (conditionalEffect.CanApply(spec.capturedSourceTags.GetAggregatedTags(), level))
                        {
                            var specHandle = conditionalEffect.CreateSpec(spec.GetContext(), level);
                            if (specHandle.IsValid())
                            {
                                conditionalEffectSpecs.Add(specHandle);
                            }
                        }
                    }
                }
            }
            
            // Don't trigger gameplay cues if one of the executions says it manually handled them
            if (!gameplayCuesWereManuallyHandled)
            {
                if (numModifiers == 0 || !spec.gameplayEffect.requireModifierSuccessToTriggerCues || // If there are no modifiers or we don't require modifier success to trigger, we apply the GameplayCue. 
                    modifierSuccessfullyExecuted) // If there are modifiers, we only want to invoke the GameplayCue if one of them went through (could be blocked by immunity or % chance roll)
                {
                    owner.InvokeGameplayCueEvent(spec, GameplayCueEvent.Executed);
                }
            }

            // Apply any conditional linked effects
            foreach (var specHandle in conditionalEffectSpecs)
            {
                if (specHandle.IsValid())
                {
                    owner.ApplyGameplayEffectSpecToSelf(specHandle.Get());
                }
            }
            
            ListPool.Release(conditionalEffectSpecs);
            
            spec.gameplayEffect.OnExecuted(this, spec);
        }

        private bool ExecuteModInternal(GameplayEffectSpec spec, in GameplayModifierEvaluatedData evalData)
        {
            bool executed;
            var attributeSet = owner.GetAttributeSet(in evalData.attribute);
            if (attributeSet != null)
            {
                var executeData = new GameplayEffectModCallbackData(spec, evalData, owner);
                if (attributeSet.PreGameplayEffectExecute(executeData))
                {
                    ApplyModToAttribute(in evalData.attribute, evalData.modOp, evalData.magnitude, executeData);
                    spec.AddModifiedAttributeMagnitude(in evalData.attribute, evalData.magnitude);
                    attributeSet.PostGameplayEffectExecute(in executeData);
                    executed = true;
                }
                else
                {
                    executed = false;
                }
            }
            else
            {
                executed = false;
                if (AbilitySystemLog.IsWarningAllowed())
                {
                    AbilitySystemLog.Warning("{0} does not have attribute {1}. Skipping modifier", owner.name, evalData.attribute.GetName());
                }
            }
            
            return executed;
        }
        
        public void CheckDurationExpired(ActiveGameplayEffectHandle handle)
        {
            using var locker = new ScopeLocker(this);
            for (var i = gameplayEffects.Count - 1; i >= 0; i--)
            {
                var effect = gameplayEffects[i];
                if (effect.handle != handle)
                {
                    continue;
                }
                
                if (effect.isPendingRemove)
                {
                    break;
                }

                var stacksToRemove = -2;
                var refreshDurationTimer = false;
                switch (effect.spec.gameplayEffect.stackExpirationPolicy)
                {
                    case GameplayEffectStackingExpirationPolicy.ClearEntireStack:
                        stacksToRemove = -1;
                        break;
                    case GameplayEffectStackingExpirationPolicy.RemoveSingleStackAndRefreshDuration:
                        stacksToRemove = 1;
                        refreshDurationTimer = effect.spec.GetStackCount() > 1;
                        break;
                    case GameplayEffectStackingExpirationPolicy.RefreshDuration:
                        refreshDurationTimer = true;
                        break;
                }

                if (stacksToRemove >= -1)
                {
                    RemoveActiveGameplayEffectInternal(i, stacksToRemove, false);
                }

                if (refreshDurationTimer)
                {
                    RestartActiveGameplayEffectDuration(effect);
                }
                
                break;
            }
        }

        public bool RemoveActiveGameplayEffect(ActiveGameplayEffectHandle handle, int stacksToRemove)
        {
            // Iterating through manually since this is a removal operation and we need to pass the index into InternalRemoveActiveGameplayEffect
            var numGameplayEffects = GetNumGameplayEffects();
            for (var i = 0; i < numGameplayEffects; i++)
            {
                var activeEffect = GetActiveGameplayEffect(i);
                if (activeEffect.handle == handle && !activeEffect.isPendingRemove)
                {
                    RemoveActiveGameplayEffectInternal(i, stacksToRemove, true);
                    return true;
                }
            }

            if (AbilitySystemLog.IsDebugAllowed())
            {
                AbilitySystemLog.Debug("RemoveActiveGameplayEffect called with invalid Handle: {0}", handle.ToString());
            }
            
            return false;
        }
        
        public int RemoveActiveGameplayEffects(GameplayEffectQuery query, int stacksToRemove)
        {
            using var locker = new ScopeLocker(this);
            var numRemoved = 0;

            // Manually iterating through in reverse because this is a removal operation
            for (var i = GetNumGameplayEffects() - 1; i >= 0; i--)
            {
                var activeEffect = GetActiveGameplayEffect(i);
                if (!activeEffect.isPendingRemove && query.Match(activeEffect))
                {
                    RemoveActiveGameplayEffectInternal(i, stacksToRemove, true);
                    numRemoved += 1;
                }
            }

            return numRemoved;
        }

        // 逆序一次性移除全部激活 GameplayEffect（内部走正式移除流程）
        public void RemoveAll()
        {
            for (var i = GetNumGameplayEffects() - 1; i >= 0; i--)
            {
                RemoveActiveGameplayEffectInternal(i, -1, true);
            }
        }

        // 兜底：清剩余 effect 的静态 handle 表残留（作用域锁内销毁时移除会延迟执行）
        public void ClearAllHandles()
        {
            var count = GetNumGameplayEffects();
            for (var i = 0; i < count; i++)
            {
                GetActiveGameplayEffect(i).handle.Clear();
            }
        }

        private bool RemoveActiveGameplayEffectInternal(int index, int stacksToRemove, bool prematureRemoval)
        {
            if (index < 0 || index >= GetNumGameplayEffects())
            {
                if (AbilitySystemLog.IsWarningAllowed())
                {
                    AbilitySystemLog.Warning("InternalRemoveActiveGameplayEffect called with invalid index: {0}", index);
                }
                
                return false;
            }
            
            var isLocked = this.IsLocked();
            using var locker = new ScopeLocker(this);

            var activeEffect = GetActiveGameplayEffect(index);
            if (activeEffect.isPendingRemove)
            {
                // This effect is already being removed. This probably means a bug at the callsite, but we can handle it gracefully here by earlying out and pretending the effect was removed.
                return true;
            }

            if (AbilitySystemLog.IsDebugAllowed())
            {
                AbilitySystemLog.Debug("RemoveActiveGameplayEffectInternal: Handle: {0} GameplayEffect: {1}",  activeEffect.handle.ToString(), activeEffect.spec.gameplayEffect != null ? activeEffect.spec.gameplayEffect.name : "NONE");
            }

            var startingStackCount = activeEffect.spec.GetStackCount();
            if (stacksToRemove > 0 && startingStackCount > stacksToRemove)
            {
                var newStackCount = startingStackCount - stacksToRemove;
                activeEffect.spec.SetStackCount(newStackCount);
                OnStackCountChange(activeEffect, startingStackCount, newStackCount);
                return false;
            }

            var removalInfo = new GameplayEffectRemovalInfo(prematureRemoval, startingStackCount, activeEffect.spec.GetContext());
            OnActiveGameplayEffectRemovedInternal(activeEffect, !activeEffect.isInhibited, in removalInfo);

            // Attempt to apply expiration effects, if necessary
            ApplyExpirationEffects(activeEffect.spec, prematureRemoval);
            var modifiedArray = false;
            if (isLocked)
            {
                pendingRemoves += 1;
            }
            else
            {
                gameplayEffects.RemoveAt(index);
                modifiedArray = true;
            }

            return modifiedArray;
        }

        private void ApplyExpirationEffects(GameplayEffectSpec spec, bool prematureRemoval)
        {
            using var locker = new ScopeLocker(this);

            var expiringGameplayEffect = spec.gameplayEffect;
            if (expiringGameplayEffect == null)
            {
                return;
            }

            var expiryEffects = prematureRemoval ? expiringGameplayEffect.prematureExpirationEffectClasses : expiringGameplayEffect.routineExpirationEffectClasses;
            if (expiryEffects == null)
            {
                return;
            }

            var count = expiryEffects.Length;
            if (count == 0)
            {
                return;
            }

            for (var i = 0; i < count;i ++)
            {
                var gameplayEffect = expiryEffects[i];
                var newSpec = new GameplayEffectSpec();//ReferencePool<GameplayEffectSpec>.Get();
                newSpec.InitializeFromLinkedSpec(gameplayEffect, spec);
                owner.ApplyGameplayEffectSpecToSelf(newSpec);
            }
        }
        
        public bool CanApplyAttributeModifies(GameplayEffect gameplayEffect, int level, GameplayEffectContextHandle context)
        {
            using var specRef = AbilitySystemGlobals.Get().GetGlobalCachedGameplayEffectSpec();
            var spec = specRef.value;
            spec.Initialize(gameplayEffect, context, level);
            return CanApplyAttributeModifies(spec);
        }
        
        public bool CanApplyAttributeModifies(GameplayEffectSpec spec)
        {
            var result = true;
            
            spec.CalculateModifierMagnitudes();
            var num = spec.NumModifiers();
            for (var i = 0; i < num; i++)
            {
                var modInfo = spec.gameplayEffect.modifiers[i];
                if (modInfo.modifierOp == GameplayModOp.Add)
                {
                    if (!modInfo.attribute.IsValid())
                    {
                        continue;
                    }
                    
                    var costValue = spec.GetModifierMagnitudeUnsafe(i);
                    var currentValue = owner.GetAttributeValue(in modInfo.attribute);
                    if (currentValue + costValue < 0)
                    {
                        result = false;
                        break;
                    }
                }
            }

            return result;
        }
        
        private bool HandleActiveGameplayEffectStackOverflow(ActiveGameplayEffect activeEffect, GameplayEffectSpec oldSpec, GameplayEffectSpec overflowingSpec)
        {
            var gameplayEffect = activeEffect.spec.gameplayEffect;
            var allowOverflowApplication = !gameplayEffect.denyOverflowApplication;
            foreach (var effect in gameplayEffect.overflowEffects)
            {
                var newSpec = new GameplayEffectSpec();
                newSpec.InitializeFromLinkedSpec(effect, activeEffect.spec);
                owner.ApplyGameplayEffectSpecToSelf(newSpec);
            }

            if (!allowOverflowApplication && gameplayEffect.clearStackOnOverflow)
            {
                owner.RemoveActiveGameplayEffect(activeEffect.handle);
            }
            
            return allowOverflowApplication;
        }

        private void OnActiveGameplayEffectAddedInternal(ActiveGameplayEffect activeEffect)
        {
            var gameplayEffect = activeEffect.spec.gameplayEffect;
            if (gameplayEffect == null)
            {
                if (AbilitySystemLog.IsErrorAllowed())
                {
                    AbilitySystemLog.Error("FActiveGameplayEffectsContainer serialized new GameplayEffect with NULL Def!");
                }
                
                return;
            }

            using var locker = new ScopeLocker(this);

            AddActiveEffectTagDependencies(gameplayEffect.ongoingTagRequirements.ignoreTags, activeEffect.handle);
            AddActiveEffectTagDependencies(gameplayEffect.ongoingTagRequirements.requireTags, activeEffect.handle);
            AddActiveEffectTagDependencies(gameplayEffect.removalTagRequirements.ignoreTags, activeEffect.handle);
            AddActiveEffectTagDependencies(gameplayEffect.removalTagRequirements.requireTags, activeEffect.handle);

            gameplayEffect.OnAddedToActiveContainer(this, activeEffect);
            activeEffect.isInhibited = true;

            var ownerTags = owner.GetOwnedGameplayTags();
            activeEffect.CheckOngoingTagRequirements(ownerTags, this, false);
            
            owner.NotifyActiveGameplayEffectAdded(activeEffect);
        }

        private void AddActiveEffectTagDependencies(GameplayTagContainer gameplayTags, ActiveGameplayEffectHandle handle)
        {
            foreach (var tag in gameplayTags)
            {
                if (!activeEffectTagDependencies.TryGetValue(tag, out var handles))
                {
                    handles = new HashSet<ActiveGameplayEffectHandle>(16, ActiveGameplayEffectHandle.comparer);
                    activeEffectTagDependencies.Add(tag, handles);
                }

                handles.Add(handle);
            }
        }
        
        public void AddActiveGameplayEffectGrantedTagsAndModifiers(ActiveGameplayEffect activeEffect, bool checkInhibitionPeriod = true, bool invokeGameplayCueEvents = false)
        {
            if (activeEffect.spec.gameplayEffect == null)
            {
                if (AbilitySystemLog.IsErrorAllowed())
                {
                    AbilitySystemLog.Error("AddActiveGameplayEffectGrantedTagsAndModifiers called with null Def!");
                }
                
                return;
            }

            using var locker = new ScopeLocker(this);

            owner.UpdateTagMap(activeEffect.spec.gameplayEffect.ownedTagsContainer, 1);
            owner.UpdateTagMap(activeEffect.spec.dynamicGrantedTags, 1);

            var spec = activeEffect.spec;
            applicationImmunityGameplayTagCountContainer.UpdateTagCount(spec.gameplayEffect.grantedApplicationImmunityTags.requireTags, 1);
            applicationImmunityGameplayTagCountContainer.UpdateTagCount(spec.gameplayEffect.grantedApplicationImmunityTags.ignoreTags, 1);

            if (spec.gameplayEffect.hasGrantedApplicationImmunityQuery)
            {
                applicationImmunityQueryEffects.Add(spec.gameplayEffect);
            }
            
            if (!owner.IsSuppressGameplayCues())
            {
                foreach (var gameplayCue in spec.gameplayEffect.gameplayCues)
                {
                    owner.UpdateTagMap(gameplayCue.gameplayCueTags, 1);

                    if (invokeGameplayCueEvents)
                    {
                        owner.InvokeGameplayCueEvent(spec, GameplayCueEvent.OnActive);
                        owner.InvokeGameplayCueEvent(spec, GameplayCueEvent.WhileActive);
                    }
                }
            }
            
            if (spec.GetPeriod() <= GameplayEffect.NO_PERIOD)
            {
                var num = spec.NumModifiers();
                var count = spec.gameplayEffect.modifiers.Length;
                for (var i = 0; i < num; i++)
                {
                    if (i >= count)
                    {
                        if (AbilitySystemLog.IsErrorAllowed())
                        {
                            AbilitySystemLog.Error("Spec Modifiers[{0}] (max {1}) is invalid with Def ({2}) modifiers (max {3})", i, num, spec.gameplayEffect.name, spec.gameplayEffect.modifiers.Length);
                        }
                        
                        continue;
                    }

                    var modInfo = spec.gameplayEffect.modifiers[i];
                    if (!owner.HasAttributeSet(modInfo.attribute))
                    {
                        continue;
                    }

                    var magnitude = spec.GetModifierMagnitudeUnsafe(i);
                    var aggregator = FindOrCreateAttributeAggregator(modInfo.attribute);
                    aggregator.AddAggregatorMod(magnitude, modInfo.modifierOp, modInfo.GetModifierEvaluationChannel(), modInfo.sourceTags, modInfo.targetTags, activeEffect.handle);
                }
            }
            else if (checkInhibitionPeriod)
            {
                if (spec.gameplayEffect.periodicInhibitionPolicy != GameplayEffectPeriodInhibitionRemovedPolicy.NeverReset)
                {
                    activeEffect.ResetPeriod();
                    if (spec.gameplayEffect.periodicInhibitionPolicy == GameplayEffectPeriodInhibitionRemovedPolicy.ExecuteAndResetPeriod)
                    {
                        owner.ExecutePeriodicEffect(activeEffect.handle);
                    }
                }
            }

            if (!owner.ShouldSuppressGrantAbility())
            {
                var count = spec.gameplayEffect.grantedAbilities.Length;
                if (count > 0)
                {
                    var source = spec.GetContext().GetSource();
                    for (var i = 0; i < count; i++)
                    {
                        var appliedDef = spec.GetGrantedAbility(i);
                        if (appliedDef.assignedHandle.isValid)
                        {
                            continue;
                        }
                        
                        var def = spec.gameplayEffect.grantedAbilities[i];
                        var level = (int)def.levelScalableFloat.GetValueAtLevel(spec.GetLevel());

                        var abilitySpec = new GameplayAbilitySpec(def.ability, level, source);
                        abilitySpec.SetGameplayEffectHandle(activeEffect.handle);
                        abilitySpec.MergeSetByCallerMagnitudes(spec.GetSetByCallerTagMagnitudes());
                        owner.GiveAbility(abilitySpec);
                        
                        def.assignedHandle = abilitySpec.handle;
                        def.source = source;
                        AbilitySystemHelper.CopyDict(ref def.setByCallerTagMagnitudes, spec.GetSetByCallerTagMagnitudes(), GameplayTag.comparer);
                        spec.AddGrantedAbility(def);

                        if (def.activatePolicy == GameplayEffectGrantedAbilityActivatePolicy.ActivateOnGive)
                        {
                            owner.TryActivateAbility(abilitySpec.handle);
                        }
                    }
                }
            }
        }

        private void OnActiveGameplayEffectRemovedInternal(ActiveGameplayEffect activeEffect, bool invokeGameplayCueEvents, in GameplayEffectRemovalInfo removalInfo)
        {
            activeEffect.isPendingRemove = true;
            activeEffect.spec.UnregisterLinkedAggregatorCallbacks(activeEffect.handle);
            activeEffect.handle.Clear();

            var gameplayEffect = activeEffect.spec.gameplayEffect;
            if (gameplayEffect != null)
            {
                RemoveActiveEffectTagDependencies(gameplayEffect.ongoingTagRequirements.ignoreTags, activeEffect.handle);
                RemoveActiveEffectTagDependencies(gameplayEffect.ongoingTagRequirements.requireTags, activeEffect.handle);
                RemoveActiveEffectTagDependencies(gameplayEffect.removalTagRequirements.ignoreTags, activeEffect.handle);
                RemoveActiveEffectTagDependencies(gameplayEffect.removalTagRequirements.requireTags, activeEffect.handle);

                if (!activeEffect.isInhibited)
                {
                    RemoveActiveGameplayEffectGrantedTagsAndModifiers(activeEffect, invokeGameplayCueEvents);
                }
            }
            else
            {
                if (AbilitySystemLog.IsWarningAllowed())
                {
                    AbilitySystemLog.Warning("OnActiveGameplayEffectRemovedInternal called with no GameplayEffect: {0}", activeEffect.handle.ToString());
                }
            }

            activeEffect.spec.gameplayEffect.OnRemovedFromActiveContainer(this, activeEffect);
            activeEffect.events.OnEffectRemoved(removalInfo);
            owner.NotifyActiveGameplayEffectRemoved(activeEffect);
        }
        
        private void RemoveActiveEffectTagDependencies(GameplayTagContainer gameplayTags, ActiveGameplayEffectHandle handle)
        {
            foreach (var tag in gameplayTags)
            {
                if (activeEffectTagDependencies.TryGetValue(tag, out var handles))
                {
                    handles.Remove(handle);
                    // if (handles.Count == 0)
                    // {
                    //     activeEffectTagDependencies.Remove(tag);
                    // }
                }
            }
        }
        
        public void RemoveActiveGameplayEffectGrantedTagsAndModifiers(ActiveGameplayEffect activeEffect, bool invokeGameplayCueEvents)
        {
            var spec = activeEffect.spec;
            if (spec.GetPeriod() <= GameplayEffect.NO_PERIOD)
            {
                foreach (var modInfo in spec.gameplayEffect.modifiers)
                {
                    if (modInfo.attribute.IsValid())
                    {
                        RemoveAttributeAggregator(in modInfo.attribute, activeEffect.handle);
                    }
                }
            }
            
            owner.UpdateTagMap(spec.gameplayEffect.ownedTagsContainer, -1);
            owner.UpdateTagMap(spec.dynamicGrantedTags, -1);

            applicationImmunityGameplayTagCountContainer.UpdateTagCount(spec.gameplayEffect.grantedApplicationImmunityTags.requireTags, -1);
            applicationImmunityGameplayTagCountContainer.UpdateTagCount(spec.gameplayEffect.grantedApplicationImmunityTags.ignoreTags, -1);

            if (spec.gameplayEffect.hasGrantedApplicationImmunityQuery)
            {
                applicationImmunityQueryEffects.Remove(spec.gameplayEffect);
            }

            if (spec.HasGrantedAbilities())
            {
                var num = spec.NumGrantedAbilities();
                for (var i = 0; i < num; i++)
                {
                    var def = spec.GetGrantedAbilityUnsafe(i);
                    if (def.assignedHandle.isValid)
                    {
                        switch (def.removalPolicy)
                        {
                            case GameplayEffectGrantedAbilityRemovePolicy.CancelAbilityImmediately:
                                owner.ClearAbility(def.assignedHandle);
                                break;
                            case GameplayEffectGrantedAbilityRemovePolicy.RemoveAbilityOnEnd:
                                owner.SetRemoveAbilityOnEnd(def.assignedHandle);
                                break;
                            case GameplayEffectGrantedAbilityRemovePolicy.DoNothing:
                                break;
                            default:
                                throw new ArgumentOutOfRangeException();
                        }
                    }
                }
            }

            if (!owner.IsSuppressGameplayCues())
            {
                foreach (var gameplayCue in spec.gameplayEffect.gameplayCues)
                {
                    owner.UpdateTagMap(gameplayCue.gameplayCueTags, -1);
                    if (invokeGameplayCueEvents)
                    {
                        owner.InvokeGameplayCueEvent(spec, GameplayCueEvent.Removed);
                    }
                }
            }
        }

        public void AttemptRemoveActiveEffectsOnEffectApplication(GameplayEffectSpec spec, ActiveGameplayEffectHandle handle)
        {
            if (spec.gameplayEffect == null)
            {
                return;
            }

            using var locker = new ScopeLocker(this);
            
            var query = GameplayEffectQuery.empty;
            if (!spec.gameplayEffect.removeGameplayEffectsWithTags.IsEmpty)
            {
                query = new GameplayEffectQuery();
                
                var expression = GameplayTagQueryExpressionPool.Get();
                expression.AnyTagsMatch();
                expression.AddTags(spec.gameplayEffect.removeGameplayEffectsWithTags);

                var owningTagQuery = GameplayTagQueryPool.Get();
                owningTagQuery.Build(expression);
                query.owningTagQuery = owningTagQuery;

                GameplayTagQueryExpressionPool.Release(expression);
            }

            var sourceTags = spec.capturedSourceTags.GetAggregatedTags();
            for (var i = GetNumGameplayEffects() - 1; i >= 0; i--)
            {
                var activeEffect = GetActiveGameplayEffect(i);
                if (activeEffect.isPendingRemove || activeEffect.handle == handle)
                {
                    continue;
                }

                var isMoved = false;
                var gameplayEffect = activeEffect.spec.gameplayEffect;
                if (gameplayEffect != null)
                {
                    if (!gameplayEffect.removalTagRequirements.IsEmpty() && gameplayEffect.removalTagRequirements.RequirementsMet(sourceTags))
                    {
                        isMoved = true;
                    }
                    else if (gameplayEffect.hasRemoveGameplayEffectsQuery && gameplayEffect.removeGameplayEffectQuery.Match(spec))
                    {
                        isMoved = true;
                    }
                }
                
                if (!isMoved && !query.IsEmpty() && query.Match(activeEffect))
                {
                    isMoved = true;
                }
                
                if (isMoved)
                {
                    RemoveActiveGameplayEffectInternal(i, -1, true);
                }
            }

            if (!spec.gameplayEffect.removeGameplayEffectsWithTags.IsEmpty)
            {
                GameplayTagQueryPool.Release(query.owningTagQuery);
            }
        }
        
        public void CaptureAttributeForGameplayEffect(ref GameplayEffectAttributeCaptureSpec spec)
        {
            var aggregator = FindOrCreateAttributeAggregator(spec.backingDefinition.attributeToCapture);
            if (spec.backingDefinition.snapshot)
            {
                aggregator = aggregator.TakeSnapshotOf();
            }
            
            spec.SetAggregator(aggregator);
        }
        
        public void OnMagnitudeDependencyChange(ActiveGameplayEffectHandle handle, Aggregator aggregator)
        {
            if (!handle.isValid)
            {
                return;
            }

            using var locker = new ScopeLocker(this);
            var activeEffect = GetActiveGameplayEffect(handle);
            if (activeEffect == null)
            {
                return;
            }
            
            // This handle registered with the ChangedAgg to be notified when the aggregator changed.
            // At this point we don't know what actually needs to be updated inside this active gameplay effect.
            var spec = activeEffect.spec;

            // We must update attribute aggregators only if we are actually 'on' right now, and if we are non periodic (periodic effects do their thing on execute callbacks)
            if (spec.GetPeriod() > GameplayEffect.NO_PERIOD)
            {
                return;
            }
            
            var mustUpdateAttributeAggregator = !activeEffect.isInhibited;
            
            // First pass: update magnitudes of our modifiers that changed
            var num = spec.NumModifiers();
            for (var i = 0; i < num; i++)
            {
                var modInfo = spec.gameplayEffect.modifiers[i];
                if (!modInfo.attribute.IsValid())
                {
                    continue;
                }

                using var locker1 = ScopedAggregatorOnDirtyBatch.Lock();
                if (modInfo.modifierMagnitude.AttemptRecalculateMagnitudeFromDependentAggregatorChange(spec, out var magnitude, aggregator))
                {
                    spec.SetModifierMagnitudeUnsafe(i, magnitude);
                    if (mustUpdateAttributeAggregator)
                    {
                        var findAggregator = FindOrCreateAttributeAggregator(in modInfo.attribute);
                        findAggregator.UpdateAggregatorMod(magnitude, modInfo.modifierOp, modInfo.GetModifierEvaluationChannel(), modInfo.sourceTags, modInfo.targetTags, activeEffect.handle);
                    }
                }
            }
        }

        public void OnAttributeAggregatorDirty(Aggregator aggregator, GameplayAttribute attribute, bool fromRecursiveCall)
        {
            if (!attributeAggregatorMap.TryGetValue(attribute, out var outAggregator) || aggregator != outAggregator)
            {
                return;
            }

            var parameters = AggregatorEvaluateParameters.empty;
            var value = aggregator.Evaluate(in parameters);
            UpdateAttributeValueInternal(attribute, value, fromRecursiveCall);
        }
        
        private Aggregator FindOrCreateAttributeAggregator(in GameplayAttribute attribute)
        {
            if (!attributeAggregatorMap.TryGetValue(attribute, out var aggregator))
            {
                var attributeSet = owner.GetAttributeSet(in attribute);
                var value = attributeSet.GetAttributeBaseValue(in attribute);
                aggregator = ReferencePool.Get<Aggregator>(); //new Aggregator(value, attribute);
                aggregator.Init(value, in attribute);
                aggregator.onDirty += owner.OnAttributeAggregatorDirty;
                attributeAggregatorMap.Add(attribute, aggregator);

                attributeSet.OnAttributeAggregatorCreated(in attribute, aggregator);
            }

            return aggregator;
        }

        [MethodImpl((MethodImplOptions)256)]
        private void RemoveAttributeAggregator(in GameplayAttribute attribute, ActiveGameplayEffectHandle handle)
        {
            if (attributeAggregatorMap.TryGetValue(attribute, out var aggregator))
            {
                aggregator.RemoveAggregatorMod(handle);
            }
        }
        
        public bool AttemptCalculateAttributeMagnitude(in GameplayAttribute attribute, in AggregatorEvaluateParameters parameters, out float value)
        {
            var aggregator = FindOrCreateAttributeAggregator(attribute);
            if (aggregator != null)
            {
                value = aggregator.Evaluate(in parameters);
                return true;
            }

            value = 0;
            return false;
        }

        public bool AttemptCalculateAttributeMagnitudeWithBase(in GameplayAttribute attribute, in AggregatorEvaluateParameters parameters, float baseValue, out float value)
        {
            var aggregator = FindOrCreateAttributeAggregator(attribute);
            if (aggregator != null)
            {
                value = aggregator.EvaluateWithBase(baseValue, in parameters);
                return true;
            }

            value = 0;
            return false;
        }

        private void ClearAllAttributeAggregators()
        {
            foreach (var aggregator in attributeAggregatorMap.Values)
            {
                ReferencePool.Release(aggregator);
            }
            
            attributeAggregatorMap.Clear();
        }
        
        private void UpdateAllAggregatorModMagnitudes(ActiveGameplayEffect activeEffect)
        {
            // We should never be doing this for periodic effects since their mods are not persistent on attribute aggregators
            if (activeEffect.spec.GetPeriod() > GameplayEffect.NO_PERIOD)
            {
                return;
            }
            
            // we don't need to update inhibited effects
            if (activeEffect.isInhibited)
            {
                return;
            }

            var spec = activeEffect.spec;
            if (spec.gameplayEffect == null)
            {
                if (AbilitySystemLog.IsErrorAllowed())
                {
                    AbilitySystemLog.Error("UpdateAllAggregatorModMagnitudes called with no GameplayEffect def.");
                }
                
                return;
            }

            var num = spec.NumModifiers();
            if (num == 0)
            {
                return;
            }
            
            using var locker = ScopedAggregatorOnDirtyBatch.Lock();
            for (var i = 0; i < num; i++)
            {
                if (i >= activeEffect.spec.gameplayEffect.modifiers.Length)
                {
                    if (AbilitySystemLog.IsErrorAllowed())
                    {
                        AbilitySystemLog.Error("Spec Modifiers[{0}] (max {1}) is invalid with Def ({2}) modifiers (max {3})", i, num, activeEffect.spec.gameplayEffect.name, activeEffect.spec.gameplayEffect.modifiers.Length);
                    }
                    
                    continue;
                }

                var modInfo = activeEffect.spec.gameplayEffect.modifiers[i];
                if (!owner.HasAttributeSet(modInfo.attribute))
                {
                    continue;
                }

                var magnitude = activeEffect.spec.GetModifierMagnitudeUnsafe(i);
                var aggregator = FindOrCreateAttributeAggregator(modInfo.attribute);
                aggregator.UpdateAggregatorMod(magnitude, modInfo.modifierOp, modInfo.GetModifierEvaluationChannel(), modInfo.sourceTags, modInfo.targetTags, activeEffect.handle);
            }
        }

        // private void UpdateAggregatorModMagnitudes(List<GameplayAttribute> attributes, ActiveGameplayEffect activeEffect)
        // {
        //     var spec = activeEffect.spec;
        //     foreach (var attribute in attributes)
        //     {
        //         if (!owner.HasAttributeSet(attribute))
        //         {
        //             continue;
        //         }
        //
        //         var aggregator = FindOrCreateAttributeAggregator(in attribute);
        //         aggregator.UpdateAggregatorMod(activeEffect.handle, attribute, spec);
        //     }
        // }
        
        public ActiveGameplayEffect GetActiveGameplayEffect(ActiveGameplayEffectHandle handle)
        {
            foreach (var activeEffect in this)
            {
                if (activeEffect.handle == handle)
                {
                    return activeEffect;
                }
            }

            return null;
        }
        
        public ActiveGameplayEffect GetActiveGameplayEffect(GameplayEffect gameplayEffect)
        {
            foreach (var activeEffect in this)
            {
                if (activeEffect.spec.gameplayEffect == gameplayEffect)
                {
                    return activeEffect;
                }
            }

            return null;
        }
        
        public ActiveGameplayEffect GetActiveGameplayEffectWithInstigator(GameplayEffect gameplayEffect, AbilitySystemComponent instigator)
        {
            foreach (var activeEffect in this)
            {
                if (activeEffect.spec.gameplayEffect == gameplayEffect && activeEffect.spec.GetContext().GetInstigatorAbilitySystemComponent() == instigator)
                {
                    return activeEffect;
                }
            }

            return null;
        }
        
        public void GetAllActiveGameplayEffects(List<ActiveGameplayEffectHandle> outActiveEffectHandles)
        {
            if (outActiveEffectHandles == null)
            {
                return;
            }
            
            foreach (var activeEffect in this)
            {
                outActiveEffectHandles.Add(activeEffect.handle);
            }
        }
        
        public void GetAllActiveGameplayEffects(List<ActiveGameplayEffect> outActiveEffects)
        {
            if (outActiveEffects == null)
            {
                return;
            }
            
            foreach (var activeEffect in this)
            {
                outActiveEffects.Add(activeEffect);
            }
        }
        
        public void FindAllActiveGameplayEffectsWithTag(List<ActiveGameplayEffectHandle> outActiveEffectHandles, GameplayTag gameplayTag, bool exactMatch = true, bool matchDynamicTags = true)
        {
            if (outActiveEffectHandles == null)
            {
                return;
            }
            
            foreach (var activeEffect in this)
            {
                var spec = activeEffect.spec;
                if (exactMatch)
                {
                    if (spec.gameplayEffect.gameplayEffectTags.HasTagExact(gameplayTag) || matchDynamicTags && spec.dynamicAssetTags.HasTagExact(gameplayTag))
                    {
                        outActiveEffectHandles.Add(activeEffect.handle);
                    }
                }
                else
                {
                    if (spec.gameplayEffect.gameplayEffectTags.HasTag(gameplayTag) || matchDynamicTags && spec.dynamicAssetTags.HasTag(gameplayTag))
                    {
                        outActiveEffectHandles.Add(activeEffect.handle);
                    }
                }
            }
        }
        
        public ActiveGameplayEffectHandle FindActiveGameplayEffectWithTag(GameplayTag gameplayTag, bool exactMatch = true, bool matchDynamicTags = true)
        {
            foreach (var activeEffect in this)
            {
                var spec = activeEffect.spec;
                if (exactMatch)
                {
                    if (spec.gameplayEffect.gameplayEffectTags.HasTagExact(gameplayTag) || matchDynamicTags && spec.dynamicAssetTags.HasTagExact(gameplayTag))
                    {
                        return activeEffect.handle;
                    }
                }
                else
                {
                    if (spec.gameplayEffect.gameplayEffectTags.HasTag(gameplayTag) || matchDynamicTags && spec.dynamicAssetTags.HasTag(gameplayTag))
                    {
                        return activeEffect.handle;
                    }
                }
            }
            
            return ActiveGameplayEffectHandle.empty;
        }
        
        public void FindAllActiveGameplayEffectsWithTag(List<ActiveGameplayEffect> outActiveEffects, GameplayTag gameplayTag, bool exactMatch = true, bool matchDynamicTags = true)
        {
            if (outActiveEffects == null)
            {
                return;
            }
            
            foreach (var activeEffect in this)
            {
                var spec = activeEffect.spec;
                if (exactMatch)
                {
                    if (spec.gameplayEffect.gameplayEffectTags.HasTagExact(gameplayTag) || matchDynamicTags && spec.dynamicAssetTags.HasTagExact(gameplayTag))
                    {
                        outActiveEffects.Add(activeEffect);
                    }
                }
                else
                {
                    if (spec.gameplayEffect.gameplayEffectTags.HasTag(gameplayTag) || matchDynamicTags && spec.dynamicAssetTags.HasTag(gameplayTag))
                    {
                        outActiveEffects.Add(activeEffect);
                    }
                }
            }
        }

        public void FindAllActiveGameplayEffectsWithTags(List<ActiveGameplayEffectHandle> outActiveEffectHandles, GameplayTagContainer gameplayTags, bool exactMatch = true, bool matchDynamicTags = true)
        {
            if (outActiveEffectHandles == null)
            {
                return;
            }
            
            foreach (var activeEffect in this)
            {
                var spec = activeEffect.spec;
                if (exactMatch)
                {
                    if (spec.gameplayEffect.gameplayEffectTags.HasAll(gameplayTags) || matchDynamicTags && spec.dynamicAssetTags.HasAll(gameplayTags))
                    {
                        outActiveEffectHandles.Add(activeEffect.handle);
                    }
                }
                else
                {
                    if (spec.gameplayEffect.gameplayEffectTags.HasAny(gameplayTags) || matchDynamicTags && spec.dynamicAssetTags.HasAny(gameplayTags))
                    {
                        outActiveEffectHandles.Add(activeEffect.handle);
                    }
                }
            }
        }
        
        public void FindAllActiveGameplayEffectsWithTags(List<ActiveGameplayEffect> outActiveEffects, GameplayTagContainer gameplayTags, bool exactMatch = true, bool matchDynamicTags = true)
        {
            if (outActiveEffects == null)
            {
                return;
            }
            
            foreach (var activeEffect in this)
            {
                var spec = activeEffect.spec;
                if (exactMatch)
                {
                    if (spec.gameplayEffect.gameplayEffectTags.HasAll(gameplayTags) || matchDynamicTags && spec.dynamicAssetTags.HasAll(gameplayTags))
                    {
                        outActiveEffects.Add(activeEffect);
                    }
                }
                else
                {
                    if (spec.gameplayEffect.gameplayEffectTags.HasAny(gameplayTags) || matchDynamicTags && spec.dynamicAssetTags.HasAny(gameplayTags))
                    {
                        outActiveEffects.Add(activeEffect);
                    }
                }
            }
        }
        
        public void FindAllActiveGameplayEffectsMatchingQuery(List<ActiveGameplayEffectHandle> outActiveEffectHandles, GameplayTagQuery query, bool matchDynamicTags = true)
        {
            if (outActiveEffectHandles == null)
            {
                return;
            }
            
            foreach (var activeEffect in this)
            {
                var spec = activeEffect.spec;
                if (spec.gameplayEffect.gameplayEffectTags.MatchesQuery(query) || matchDynamicTags && spec.dynamicAssetTags.MatchesQuery(query))
                {
                    outActiveEffectHandles.Add(activeEffect.handle);
                }
            }
        }

        private ActiveGameplayEffect GetActiveGameplayEffect(int index)
        {
            if (index < 0)
            {
                return null;
            }

            var count = gameplayEffects.Count;
            if (index < count)
            {
                return gameplayEffects[index];
            }

            var pendingCount = pendingAddEffects.Count;
            if (pendingCount > 0)
            {
                index -= count;
                if (index < pendingCount)
                {
                    return pendingAddEffects[index];
                }
            }
            
            return null;
        }

        public ActiveGameplayEffectHandle FindActiveGameplayEffectHandle(GameplayAbilitySpecHandle handle)
        {
            foreach (var activeEffect in this)
            {
                var spec = activeEffect.spec;
                if (spec.HasGrantedAbilities())
                {
                    var num = spec.NumGrantedAbilities();
                    for (var i = 0; i < num; i++)
                    {
                        var def = spec.GetGrantedAbilityUnsafe(i);
                        if (def.assignedHandle == handle)
                        {
                            return activeEffect.handle;
                        }
                    }
                }
            }
            
            return ActiveGameplayEffectHandle.empty;
        }

        public GameplayTagContainer GetActiveGameplayEffectSourceTagsFromHandle(ActiveGameplayEffectHandle handle)
        {
            foreach (var activeEffect in this)
            {
                if (activeEffect.handle == handle)
                {
                    return activeEffect.spec.capturedSourceTags.GetAggregatedTags();
                }
            }
            
            return GameplayTagContainer.Empty;
        }

        public GameplayTagContainer GetActiveGameplayEffectTargetTagsFromHandle(ActiveGameplayEffectHandle handle)
        {
            foreach (var activeEffect in this)
            {
                if (activeEffect.handle == handle)
                {
                    return activeEffect.spec.capturedTargetTags.GetAggregatedTags();
                }
            }
            
            return GameplayTagContainer.Empty;
        }

        public void SetActiveGameplayEffectLevel(ActiveGameplayEffectHandle handle, int level)
        {
            var activeEffect = GetActiveGameplayEffect(handle);
            if (activeEffect != null)
            {
                var spec = activeEffect.spec;
                if (spec.GetLevel() != level)
                {
                    spec.SetLevel(level);
                    spec.CalculateModifierMagnitudes();
                    UpdateAllAggregatorModMagnitudes(activeEffect);
                }
            }
        }
        
        public void UpdateActiveGameplayEffectSetByCallerMagnitude(ActiveGameplayEffectHandle handle, GameplayTag setByCallerTag, float value)
        {
            var activeEffect = GetActiveGameplayEffect(handle);
            if (activeEffect != null)
            {
                activeEffect.spec.SetSetByCallerTagMagnitude(setByCallerTag, value);
                activeEffect.spec.CalculateModifierMagnitudes();
                UpdateAllAggregatorModMagnitudes(activeEffect);
            }
        }

        public void UpdateActiveGameplayEffectSetByCallerMagnitudes(ActiveGameplayEffectHandle handle, Dictionary<GameplayTag, float> newSetByCallerValues)
        {
            var activeEffect = GetActiveGameplayEffect(handle);
            if (activeEffect != null)
            {
                activeEffect.spec.MergeSetByCallerMagnitudes(newSetByCallerValues);
                activeEffect.spec.CalculateModifierMagnitudes();
                UpdateAllAggregatorModMagnitudes(activeEffect);
            }
        }
        
        public float GetActiveGameplayEffectRemaining(GameplayEffect gameplayEffect)
        {
            foreach (var activeEffect in this)
            {
                if (activeEffect.spec.gameplayEffect == gameplayEffect)
                {
                    return activeEffect.GetDurationRemaining();
                }
            }

            return 0;
        }

        public ActiveGameplayEffectTimeInfo GetActiveGameplayEffectTimeInfo(GameplayEffect gameplayEffect)
        {
            foreach (var activeEffect in this)
            {
                if (activeEffect.spec.gameplayEffect == gameplayEffect)
                {
                    return activeEffect.GetActiveGameplayEffectTimeInfo();
                }
            }
            
            return ActiveGameplayEffectTimeInfo.empty;
        }
        
        public float GetActiveGameplayEffectRemaining(ActiveGameplayEffectHandle handle)
        {
            foreach (var activeEffect in this)
            {
                if (activeEffect.handle == handle)
                {
                    return activeEffect.GetDurationRemaining();
                }
            }

            return 0;
        }
        
        public ActiveGameplayEffectTimeInfo GetActiveGameplayEffectTimeInfo(ActiveGameplayEffectHandle handle)
        {
            foreach (var activeEffect in this)
            {
                if (activeEffect.handle == handle)
                {
                    return activeEffect.GetActiveGameplayEffectTimeInfo();
                }
            }
            
            return ActiveGameplayEffectTimeInfo.empty;
        }
        
        public ActiveGameplayEffect FindStackableActiveGameplayEffect(GameplayEffectSpec spec)
        {
            ActiveGameplayEffect stackableGe = null;
            var stackingType = spec.gameplayEffect.stackingType;
            var sourceACS = spec.GetContext().GetInstigatorAbilitySystemComponent();
            if (stackingType != GameplayEffectStackingType.None && spec.gameplayEffect.durationPolicy != GameplayEffectDurationType.Instant)
            {
                foreach (var effect in this)
                {
                    if (effect.spec.gameplayEffect == spec.gameplayEffect)
                    {
                        if (stackingType == GameplayEffectStackingType.AggregateByTarget)
                        {
                            stackableGe = effect;
                            break;
                        }

                        if (stackingType == GameplayEffectStackingType.AggregateBySource && sourceACS == effect.spec.GetContext().GetInstigatorAbilitySystemComponent())
                        {
                            stackableGe = effect;
                            break;
                        }
                    }
                }
            }

            return stackableGe;
        }
        
        public float GetActiveGameplayEffectRemaining(GameplayEffectQuery query)
        {
            foreach (var activeEffect in this)
            {
                if (query.Match(activeEffect))
                {
                    return activeEffect.GetDurationRemaining();
                }
            }

            return 0;
        }
        
        public void GetActiveGameplayEffectsRemaining(GameplayEffectQuery query, List<float> remainings)
        {
            if (remainings == null)
            {
                return;
            }
            
            foreach (var activeEffect in this)
            {
                if (query.Match(activeEffect))
                {
                    remainings.Add(activeEffect.GetDurationRemaining());
                }
            }
        }
        
        public ActiveGameplayEffectTimeInfo GetActiveGameplayEffectTimeInfo(GameplayEffectQuery query)
        {
            foreach (var activeEffect in this)
            {
                if (query.Match(activeEffect))
                {
                    return activeEffect.GetActiveGameplayEffectTimeInfo();
                }
            }
            
            return ActiveGameplayEffectTimeInfo.empty;
        }
        
        public void GetActiveGameplayEffectsTimeInfo(GameplayEffectQuery query, List<ActiveGameplayEffectTimeInfo> timeInfos)
        {
            if (timeInfos == null)
            {
                return;
            }
            
            foreach (var activeEffect in this)
            {
                if (query.Match(activeEffect))
                {
                    var timeInfo = activeEffect.GetActiveGameplayEffectTimeInfo();
                    timeInfos.Add(timeInfo);
                }
            }
        }
        
        private void RestartActiveGameplayEffectDuration(ActiveGameplayEffect activeEffect)
        {
            activeEffect.ResetDuration();
            OnDurationChange(activeEffect);
        }

        private void OnOwnerTagChange(GameplayTag gameplayTag, int newCount)
        {
            using var locker = new ScopeLocker(this);

            //using var ownerTags = GameplayTagContainerPool.Get();
            //ownerTags.CopyFrom(owner.GetOwnedGameplayTags());
            var ownerTags = owner.GetOwnedGameplayTags();
            
            if (activeEffectTagDependencies.ContainsKey(gameplayTag))
            {
                for (var i = GetNumGameplayEffects() - 1; i >= 0; i--)
                {
                    var effect = GetActiveGameplayEffect(i);
                    if (effect == null || effect.spec.gameplayEffect == null)
                    {
                        if (AbilitySystemLog.IsWarningAllowed())
                        {
                            AbilitySystemLog.Warning("GetActiveGameplayEffect({0}) returned invalid. GetNumGameplayEffects is {1}.", i, GetNumGameplayEffects());
                        }
                        
                        continue;
                    }

                    if (effect.isPendingRemove == false && effect.CheckRemovalTagRequirements(ownerTags))
                    {
                        RemoveActiveGameplayEffectInternal(i, -1, true);
                    }
                }
            }

            // Removing effects could change and/or remove the dependency entries, so find the set after we
            // perform any removals.
            if (activeEffectTagDependencies.TryGetValue(gameplayTag, out var handles))
            {
                var temps = ListPool.Get<ActiveGameplayEffectHandle>();
                temps.AddRange(handles);

                foreach (var handle in temps)
                {
                    var effect = GetActiveGameplayEffect(handle);
                    if (effect != null)
                    {
                        effect.CheckOngoingTagRequirements(ownerTags, this, true, true);
                    }
                }

                ListPool.Release(temps);
            }
        }

        private void OnStackCountChange(ActiveGameplayEffect activeEffect, int oldStackCount, int newStackCount)
        {
            if (oldStackCount != newStackCount)
            {
                UpdateAllAggregatorModMagnitudes(activeEffect);
            }
            
            if (activeEffect.spec.gameplayEffect != null)
            {
                owner.NotifyTagMapStackCountChange(activeEffect.spec.gameplayEffect.ownedTagsContainer);
            }

            owner.NotifyTagMapStackCountChange(activeEffect.spec.dynamicGrantedTags);
            
            activeEffect.events.OnStackCountChanged(activeEffect, newStackCount, oldStackCount);
            owner.NotifyActiveGameplayEffectStackCountChange(activeEffect, newStackCount, oldStackCount);
        }

        private void OnDurationChange(ActiveGameplayEffect effect)
        {
            effect.events.OnTimeChanged(effect, effect.GetDuration(), effect.GetDurationRemaining());
            owner.NotifyActiveGameplayEffectDurationChange(effect, effect.GetDuration(), effect.GetDurationRemaining());
        }
        
        public void UpdateAttributeValueInternal(in GameplayAttribute attribute, float value, bool fromRecursiveCall = false)
        {
            var attributeSet = owner.GetAttributeSet(in attribute);
            var oldValue = attributeSet.GetAttributeValue(in attribute);
            attributeSet.PreAttributeChange(attribute, ref value);
            attributeSet.SetAttributeValueInternal(in attribute, value);
            attributeSet.PostAttributeChange(in attribute, oldValue, value);

            if (!fromRecursiveCall)
            {
                if (gameplayAttributeValueChangedDelegates.TryGetValue(attribute, out var attributeValueChangedDelegate) && attributeValueChangedDelegate != null)
                {
                    var data = new GameplayAttributeValueChangedData(attribute, value, oldValue, currentModCallbackData);
                    attributeValueChangedDelegate.Invoke(in data);
                }

                if (onAnyGameplayAttributeValueChangedEvent != null)
                {
                    var data = new GameplayAttributeValueChangedData(attribute, value, oldValue, currentModCallbackData);
                    onAnyGameplayAttributeValueChangedEvent.Invoke(in attribute, in data);
                }
            }

            currentModCallbackData = null;
        }
        
        public void RegisterAnyGameplayAttributeValueChangedEvent(AnyGameplayAttributeValueChangedDelegate onAnyGameplayAttributeChanged)
        {
            onAnyGameplayAttributeValueChangedEvent += onAnyGameplayAttributeChanged;
        }
        
        public void UnregisterAnyGameplayAttributeValueChangedEvent(AnyGameplayAttributeValueChangedDelegate onAnyGameplayAttributeChanged)
        {
            onAnyGameplayAttributeValueChangedEvent -= onAnyGameplayAttributeChanged;
        }

        public void RegisterGameplayAttributeValueChangedEvent(GameplayAttribute attribute, GameplayAttributeValueChangedDelegate onGameplayAttributeChanged)
        {
            if (gameplayAttributeValueChangedDelegates.TryGetValue(attribute, out var attributeValueChangedDelegate))
            {
                attributeValueChangedDelegate += onGameplayAttributeChanged;
            }
            else
            {
                attributeValueChangedDelegate = onGameplayAttributeChanged;
            }

            gameplayAttributeValueChangedDelegates[attribute] = attributeValueChangedDelegate;
        }
        
        public void UnregisterGameplayAttributeValueChangedEvent(GameplayAttribute attribute, GameplayAttributeValueChangedDelegate onGameplayAttributeChanged)
        {
            if (gameplayAttributeValueChangedDelegates.TryGetValue(attribute, out var attributeValueChangedDelegate))
            {
                attributeValueChangedDelegate -= onGameplayAttributeChanged;
                gameplayAttributeValueChangedDelegates[attribute] = attributeValueChangedDelegate;
            }
        }

        public AbilitySystemComponent GetOwner()
        {
            return owner;
        }
        
        /**
	 *	Returns the total number of gameplay effects.
	 *	NOTE this does include GameplayEffects that pending removal.
	 *	Any pending remove gameplay effects are deleted at the end of their scope lock
	 */
        [MethodImpl((MethodImplOptions)256)]
        public int GetNumGameplayEffects()
        {
            return gameplayEffects.Count + pendingAddEffects.Count;
        }

        public void OnLocked()
        {
            
        }

        public void OnUnlocked()
        {
            if (pendingAddEffects.Count > 0)
            {
                for (var i = 0; i < pendingAddEffects.Count; i++)
                {
                    var activeEffect = pendingAddEffects[i];
                    if (activeEffect.isPendingRemove)
                    {
                        pendingRemoves -= 1;
                        ReferencePool.Release(activeEffect);
                    }
                    else
                    {
                        gameplayEffects.Add(activeEffect);
                    }
                }
                
                pendingAddEffects.Clear();
            }

            if (pendingRemoves > 0)
            {
                for (var i = gameplayEffects.Count - 1; i >= 0 && pendingRemoves > 0; i--)
                {
                    var activeEffect = gameplayEffects[i];
                    if (activeEffect.isPendingRemove)
                    {
                        gameplayEffects.RemoveAtSwap(i);
                        pendingRemoves -= 1;

                        ReferencePool.Release(activeEffect);
                    }
                }
            }
                
            if (pendingRemoves != 0)
            {
                if (AbilitySystemLog.IsErrorAllowed())
                {
                    AbilitySystemLog.Error("ActiveGameplayEffectsContainer has {0} pending removes after a scope lock removal", pendingRemoves);
                }
                
                pendingRemoves = 0;
            }
        }

        public Enumerator GetEnumerator()
        {
            return new Enumerator(this);
        }
        
        IEnumerator<ActiveGameplayEffect> IEnumerable<ActiveGameplayEffect>.GetEnumerator()
        {
            return new Enumerator(this);
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return new Enumerator(this);
        }
        
        public struct Enumerator : IEnumerator<ActiveGameplayEffect>
        {
            private readonly ActiveGameplayEffectsContainer container;
            private int index;

            internal Enumerator(ActiveGameplayEffectsContainer container)
            {
                this.container = container;
                index = 0;
                Current = null;
            }

            public bool MoveNext()
            {
                var count = container.gameplayEffects.Count;

                while (index >= 0 && index < count)
                {
                    Current = container.gameplayEffects[index];
                    index += 1;

                    if (Current != null && !Current.isPendingRemove)
                    {
                        return true;
                    }
                }

                var totalCount = count + container.pendingAddEffects.Count;
                while (index >= count && index < totalCount)
                {
                    Current = container.pendingAddEffects[index - count];
                    index += 1;

                    if (Current != null && !Current.isPendingRemove)
                    {
                        return true;
                    }
                }

                return false;
            }

            public void Reset()
            {

            }

            public ActiveGameplayEffect Current { get; private set; }

            object IEnumerator.Current => Current;

            public void Dispose()
            {
                
            }
        }
    }
}