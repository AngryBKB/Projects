using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Framework.GameplayTags;
using Framework.Logger;

namespace Framework.GameplayAbilities
{
    public class ActiveGameplayEffectsContainer : IScopeLockable, IEnumerable<ActiveGameplayEffect>
    {
        private AbilitySystemComponent owner;
        private readonly List<ActiveGameplayEffect> gameplayEffects = new List<ActiveGameplayEffect>();
        private readonly LinkedList<ActiveGameplayEffect> pendingAddEffects = new LinkedList<ActiveGameplayEffect>();

        private readonly List<GameplayEffect> applicationImmunityQueryEffects = new List<GameplayEffect>();
        private GameplayTagCountContainer applicationImmunityGameplayTagCountContainer = new GameplayTagCountContainer();
        private readonly Dictionary<GameplayTag, HashSet<ActiveGameplayEffectHandle>> activeEffectTagDependencies = new Dictionary<GameplayTag, HashSet<ActiveGameplayEffectHandle>>();
        
        public int scopeLockCount { get; set; }
        private int pendingRemoves;
        
        public void RegisterWithOwner(AbilitySystemComponent inOwner)
        {
            applicationImmunityGameplayTagCountContainer.Init();
            
            if (inOwner != null && inOwner != owner)
            {
                owner = inOwner;
                owner.RegisterGenericGameplayTagEvent(GameplayTagEventType.AnyCountChange, OnOwnerTagChange);
            }
        }

        public void Unreigster()
        {
            if (owner != null)
            {
                owner.UnregisterGenericGameplayTagEvent(GameplayTagEventType.AnyCountChange, OnOwnerTagChange);
            }
        }

        public void Tick(float deltaTime)
        {
            using var locker = new ScopeLocker(this);
            for (var i = 0; i < gameplayEffects.Count; i++)
            {
                var effect = gameplayEffects[i];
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
                var magnitude = spec.GetModifireMagnitude(i);
                var evalData = new GameplayModifierEvaluatedData(modInfo.attribute, modInfo.modifierOp, magnitude, ActiveGameplayEffectHandle.empty);
                modifierSuccessfullyExecuted |= ExecuteModInternal(spec, evalData);
            }
        }

        private bool ExecuteModInternal(GameplayEffectSpec spec, in GameplayModifierEvaluatedData evalData)
        {
            bool executed;
            var attributeSet = owner.GetAttributeSet(evalData.attribute);
            if (attributeSet != null)
            {
                var executeData = new GameplayEffectModCallbackData(spec, evalData, owner);
                if (attributeSet.PreGameplayEffectExecute(executeData))
                {

                    spec.AddModifiedAttributeMagnitude(evalData.attribute, evalData.magnitude);
                    
                    attributeSet.PostGameplayEffectExecute(executeData);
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
                Log.Debug("{0} does not have attribute {1}. Skipping modifier", owner.name, evalData.attribute.name);
            }

            return executed;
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
                        refreshDurationTimer = true;
                        break;
                    case GameplayEffectStackingExpirationPolicy.RefreshDuration:
                        refreshDurationTimer = true;
                        break;
                    default:
                        throw new ArgumentOutOfRangeException();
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
            
            Log.Debug("RemoveActiveGameplayEffect called with invalid Handle: {0}", handle.ToString());
            return false;
        }

        private bool RemoveActiveGameplayEffectInternal(int index, int stacksToRemove, bool prematureRemoval)
        {
            if (index < 0 || index >= GetNumGameplayEffects())
            {
                Log.Warning("InternalRemoveActiveGameplayEffect called with invalid index: {0}", index);
                return false;
            }
            
            var isLocked = this.IsLocked();
            using var locker = new ScopeLocker(this);

            var effect = GetActiveGameplayEffect(index);
            if (effect.isPendingRemove)
            {
                // This effect is already being removed. This probably means a bug at the callsite, but we can handle it gracefully here by earlying out and pretending the effect was removed.
                return true;
            }

            Log.Debug("RemoveActiveGameplayEffectInternal: Handle: {0} GameplayEffect: {1}",  effect.handle.ToString(), effect.spec.gameplayEffect != null ? effect.spec.gameplayEffect.name : "NONE");
           
            if (stacksToRemove > 0 && effect.spec.stackCount > stacksToRemove)
            {
                var startingStackCount = effect.spec.stackCount;
                effect.spec.stackCount -= stacksToRemove;
                OnStackCountChange(effect, startingStackCount, effect.spec.stackCount);
                return false;
            }
            
            var removalInfo = new GameplayEffectRemovalInfo
            {
                prematureRemoval = prematureRemoval,
                stackCount = stacksToRemove,
                context = effect.spec.GetContext()
            };

            OnActiveGameplayEffectRemovedInternal(effect, !effect.isInhibited, removalInfo);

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

        public ActiveGameplayEffect GetActiveGameplayEffect(ActiveGameplayEffectHandle handle)
        {
            foreach (var activeGameplayEffect in this)
            {
                if (activeGameplayEffect.handle == handle)
                {
                    return activeGameplayEffect;
                }
            }

            return null;
        }

        public ActiveGameplayEffect GetActiveGameplayEffect(int index)
        {
            if (index < 0)
            {
                return null;
            }
            
            if (index < gameplayEffects.Count)
            {
                return gameplayEffects[index];
            }

            if (pendingAddEffects.Count > 0)
            {
                index -= gameplayEffects.Count;
                var now = pendingAddEffects.First;
                while (index > 0)
                {
                    if (now == null)
                    {
                        break;
                    }
                    
                    now = now.Next;
                    index -= 1;
                }

                if (now != null)
                {
                    return now.Value;
                }
            }
            
            return null;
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
                Log.Error("Tried to apply GE with no GameplayEffect (context == {0})", spec.GetContext().ToString());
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
                startingStackCount = existingSpec.stackCount;

                if (existingSpec.stackCount == existingSpec.gameplayEffect.stackLimitCount)
                {
                    if (!HandleActiveGameplayEffectStackOverflow(existingStackableActiveEffect, existingSpec, spec))
                    {
                        return null;
                    }
                }

                newStackCount = existingSpec.stackCount + spec.stackCount;
                if (existingSpec.gameplayEffect.stackLimitCount > 0)
                {
                    newStackCount = Math.Min(newStackCount, existingSpec.gameplayEffect.stackLimitCount);
                }

                if (existingSpec.dynamicGrantedTags != spec.dynamicGrantedTags)
                {
                    Log.Error("While adding a stack of the gameplay effect: {0}, the old stack and the new application had different dynamically granted tags, which is currently not resolved properly!", spec.gameplayEffect.name);
                }

                if (existingSpec.dynamicAssetTags != spec.dynamicAssetTags)
                {
                    Log.Error("While adding a stack of the gameplay effect: {0}, the old stack and the new application had different dynamic asset tags, which is currently not resolved properly!", spec.gameplayEffect.name );
                }

                existingStackableActiveEffect.spec = new GameplayEffectSpec(spec);
                existingStackableActiveEffect.spec.stackCount = newStackCount;

                if (existingSpec.gameplayEffect.stackDurationRefreshPolicy == GameplayEffectStackingDurationPolicy.NeverRefresh)
                {
                    setDuration = false;
                }
                else
                {
                    RestartActiveGameplayEffectDuration(existingStackableActiveEffect);
                }

                if (existingSpec.gameplayEffect.stackPeriodResetPolicy == GameplayEffectStackingPeriodPolicy.NeverReset)
                {
                    setPeriod = false;
                }

                appliedActiveEffect = existingStackableActiveEffect;
            }
            else
            {
                var newHandle = ActiveGameplayEffectHandle.GenerateNew();
                appliedActiveEffect = new ActiveGameplayEffect(newHandle, spec);
                if (this.IsLocked())
                {
                    pendingAddEffects.AddLast(appliedActiveEffect);
                }
                else
                {
                    gameplayEffects.Add(appliedActiveEffect);
                }
            }

            var appliedEffectSpec = appliedActiveEffect.spec;
            
            appliedEffectSpec.capturedTargetTags.ClearActorTags();
            appliedEffectSpec.capturedTargetTags.AddActorTags(owner.GetOwnedGameplayTags());

            appliedEffectSpec.CalculateModifierMagnitudes();

            {
                
            }
            
            if (appliedEffectSpec.AttemptCalculateDurationFromDef(out var duration))
            {
                appliedEffectSpec.SetDuration(duration);
            }
            else if (appliedEffectSpec.gameplayEffect.durationMagnitude.GetMagnitudeCalculationType() == GameplayEffectMagnitudeCalculation.SetByCaller)
            {
                appliedEffectSpec.gameplayEffect.durationMagnitude.AttemptCalculateMagnitude(appliedEffectSpec, out duration);
                appliedEffectSpec.SetDuration(duration);
            }
            
            var durationBaseValue = appliedEffectSpec.GetDuration();
            if (durationBaseValue > 0)
            {
                var fianlDuration = appliedEffectSpec.CalculateModifiedDuration();

                appliedEffectSpec.SetDuration(fianlDuration);
                if (setDuration)
                {
                    appliedEffectSpec.ResetDuration();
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
            
            if (setPeriod && appliedEffectSpec.GetPeriod() > GameplayEffect.NO_PERIOD)
            {
                appliedEffectSpec.ResetPeriod();
                if (appliedEffectSpec.gameplayEffect.executePeriodicEffectOnApplication)
                {
                    owner.ExecutePeriodicEffect(appliedActiveEffect.handle);
                }
            }
            
            return appliedActiveEffect;
        }

        private void RestartActiveGameplayEffectDuration(ActiveGameplayEffect activeEffect)
        {
            activeEffect.spec.ResetDuration();
            OnDurationChange(activeEffect);
        }

        private bool HandleActiveGameplayEffectStackOverflow(ActiveGameplayEffect activeEffect, GameplayEffectSpec oldSpec, GameplayEffectSpec overflowingSpec)
        {
            return true;
        }

        private void OnActiveGameplayEffectAddedInternal(ActiveGameplayEffect activeEffect)
        {
            var gameplayEffect = activeEffect.spec.gameplayEffect;
            if (gameplayEffect == null)
            {
                Log.Error("FActiveGameplayEffectsContainer serialized new GameplayEffect with NULL Def!");
                return;
            }

            using var locker = new ScopeLocker(this);

            AddActiveEffectTagDependencies(gameplayEffect.ongoingTagRequirements.ignoreTags, activeEffect.handle);
            AddActiveEffectTagDependencies(gameplayEffect.ongoingTagRequirements.requireTags, activeEffect.handle);
            AddActiveEffectTagDependencies(gameplayEffect.removalTagRequirements.ignoreTags, activeEffect.handle);
            AddActiveEffectTagDependencies(gameplayEffect.removalTagRequirements.requireTags, activeEffect.handle);

            activeEffect.isInhibited = true;

            var tags = GameplayTagContainerPool.Get();
            using (tags)
            {
                //owner.GetOwnedGameplayTags(ref tags);
                tags.CopyFrom(owner.GetOwnedGameplayTags());
                activeEffect.CheckOngoingTagRequirements(tags, this, false);
            }
            
            owner.NotifyActiveGameplayEffectAdded(activeEffect);
        }

        private void OnActiveGameplayEffectRemovedInternal(ActiveGameplayEffect activeEffect, bool invokeGameplayCueEvents, GameplayEffectRemovalInfo removalInfo)
        {
            activeEffect.isPendingRemove = true;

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
                Log.Warning("OnActiveGameplayEffectRemovedInternal called with no GameplayEffect: {0}", activeEffect.handle.ToString());
            }

            activeEffect.events.OnEffectRemoved(removalInfo);
            owner.NotifyActiveGameplayEffectRemoved(activeEffect);
        }

        private void AddActiveEffectTagDependencies(GameplayTagContainer gameplayTags, ActiveGameplayEffectHandle handle)
        {
            foreach (var tag in gameplayTags)
            {
                if (!activeEffectTagDependencies.TryGetValue(tag, out var handles))
                {
                    handles = new HashSet<ActiveGameplayEffectHandle>();
                    activeEffectTagDependencies.Add(tag, handles);
                }

                handles.Add(handle);
            }
        }
        
        private void RemoveActiveEffectTagDependencies(GameplayTagContainer gameplayTags, ActiveGameplayEffectHandle handle)
        {
            foreach (var tag in gameplayTags)
            {
                if (activeEffectTagDependencies.TryGetValue(tag, out var handles))
                {
                    handles.Remove(handle);
                    if (handles.Count <= 0)
                    {
                        activeEffectTagDependencies.Remove(tag);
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

            GameplayEffectQuery query = GameplayEffectQuery.empty;
            if (!spec.gameplayEffect.removeGameplayEffectsWithTags.IsEmpty)
            {
                query = new GameplayEffectQuery
                {
                    owningTagQuery = GameplayTagQuery.MakeQuery_MatchAnyTags(spec.gameplayEffect.removeGameplayEffectsWithTags)
                };

                query.AddIgnore(handle);
            }

            var sourceTags = spec.capturedSourceTags.GetAggregatedTags();
            for (var i = GetNumGameplayEffects() - 1; i >= 0; i--)
            {
                var activeEffect = GetActiveGameplayEffect(i);
                if (activeEffect.isPendingRemove)
                {
                    continue;
                }

                var gameplayEffect = activeEffect.spec.gameplayEffect;
                if (gameplayEffect != null)
                {
                    if (!gameplayEffect.removalTagRequirements.IsEmpty() && gameplayEffect.removalTagRequirements.RequirementsMet(sourceTags))
                    {
                        RemoveActiveGameplayEffectInternal(i, -1, true);
                        continue;
                    }
                    
                    if (gameplayEffect.hasRemoveGameplayEffectsQuery && gameplayEffect.removeGameplayEffectQuery.Match(spec))
                    {
                        RemoveActiveGameplayEffectInternal(i, -1, true);
                        continue;
                    }
                }

                if (!query.IsEmpty() && query.Match(activeEffect))
                {
                    RemoveActiveGameplayEffectInternal(i, -1, true);
                }
            }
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

                        if (stackingType == GameplayEffectStackingType.AggregateBySource && sourceACS == effect.spec.GetContext().GetInstigatorAbilitySystemComponent() == sourceACS)
                        {
                            stackableGe = effect;
                            break;
                        }
                    }
                }
            }

            return stackableGe;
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

                Log.Error("Application Immunity was triggered for Applied GE: {0}. But this GE was not found in the Active GameplayEffects list!", spec.gameplayEffect.name);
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

                    Log.Error("Application Immunity was triggered for Applied GE: {0} by Granted GE: {1}. But this GE was not found in the Active GameplayEffects list!", spec.gameplayEffect.name, queryEffect.name);
                    break;
                }
            }

            immunityEffect = null;
            return false;
        }

        public void AddActiveGameplayEffectGrantedTagsAndModifiers(ActiveGameplayEffect effect, bool checkInbitionPeriod = true, bool invokeGameplayCueEvents = false)
        {
            if (effect.spec.gameplayEffect == null)
            {
                Log.Error("AddActiveGameplayEffectGrantedTagsAndModifiers called with null Def!");
                return;
            }

            using var locker = new ScopeLocker(this);

            owner.UpdateTagMap(effect.spec.gameplayEffect.ownedTagsContainer, 1);
            owner.UpdateTagMap(effect.spec.dynamicGrantedTags, 1);

            applicationImmunityGameplayTagCountContainer.UpdateTagCount(effect.spec.gameplayEffect.grantedApplicationImmunityTags.requireTags, 1);
            applicationImmunityGameplayTagCountContainer.UpdateTagCount(effect.spec.gameplayEffect.grantedApplicationImmunityTags.ignoreTags, 1);

            if (effect.spec.gameplayEffect.hasGrantedApplicationImmunityQuery)
            {
                applicationImmunityQueryEffects.Add(effect.spec.gameplayEffect);
            }
            
            if (effect.spec.GetPeriod() <= GameplayEffect.NO_PERIOD)
            {
                
                
            }
            else if (checkInbitionPeriod)
            {
                if (effect.spec.gameplayEffect.periodicInhibitionPolicy != GameplayEffectPeriodInhibitionRemovedPolicy.NeverReset)
                {
                    effect.spec.ResetPeriod();
                    if (effect.spec.gameplayEffect.periodicInhibitionPolicy == GameplayEffectPeriodInhibitionRemovedPolicy.ExecuteAndResetPeriod)
                    {
                        owner.ExecutePeriodicEffect(effect.handle);
                    }
                }
            }
        }

        public void RemoveActiveGameplayEffectGrantedTagsAndModifiers(ActiveGameplayEffect activeEffect, bool invokeGameplayCueEvents)
        {
            owner.UpdateTagMap(activeEffect.spec.gameplayEffect.ownedTagsContainer, -1);
            owner.UpdateTagMap(activeEffect.spec.dynamicGrantedTags, -1);

            applicationImmunityGameplayTagCountContainer.UpdateTagCount(activeEffect.spec.gameplayEffect.grantedApplicationImmunityTags.requireTags, -1);
            applicationImmunityGameplayTagCountContainer.UpdateTagCount(activeEffect.spec.gameplayEffect.grantedApplicationImmunityTags.ignoreTags, -1);

            if (activeEffect.spec.gameplayEffect.hasGrantedApplicationImmunityQuery)
            {
                applicationImmunityQueryEffects.Remove(activeEffect.spec.gameplayEffect);
            }
        }
        
        public float GetActiveGameplayEffectRemaining(GameplayEffect gameplayEffect)
        {
            foreach (var activeEffect in this)
            {
                if (activeEffect.spec.gameplayEffect == gameplayEffect)
                {
                    return activeEffect.spec.GetLeftDuration();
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
                    var timeInfo = new ActiveGameplayEffectTimeInfo
                    {
                        handle = activeEffect.handle,
                        duration = activeEffect.spec.GetDuration(),
                        leftDuration = activeEffect.spec.GetLeftDuration(),
                        period = activeEffect.spec.GetPeriod(),
                        leftPeriod = activeEffect.spec.GetLeftPeriod()
                    };

                    return timeInfo;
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
                    return activeEffect.spec.GetLeftDuration();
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
                    var timeInfo = new ActiveGameplayEffectTimeInfo
                    {
                        handle = activeEffect.handle,
                        duration = activeEffect.spec.GetDuration(),
                        leftDuration = activeEffect.spec.GetLeftDuration(),
                        period = activeEffect.spec.GetPeriod(),
                        leftPeriod = activeEffect.spec.GetLeftPeriod()
                    };

                    return timeInfo;
                }
            }
            
            return ActiveGameplayEffectTimeInfo.empty;
        }
        
        public float GetActiveGameplayEffectRemaining(GameplayEffectQuery query)
        {
            foreach (var activeEffect in this)
            {
                if (query.Match(activeEffect))
                {
                    return activeEffect.spec.GetLeftDuration();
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
                    remainings.Add(activeEffect.spec.GetLeftDuration());
                }
            }
        }
        
        public ActiveGameplayEffectTimeInfo GetActiveGameplayEffectTimeInfo(GameplayEffectQuery query)
        {
            foreach (var activeEffect in this)
            {
                if (query.Match(activeEffect))
                {
                    var timeInfo = new ActiveGameplayEffectTimeInfo
                    {
                        handle = activeEffect.handle,
                        duration = activeEffect.spec.GetDuration(),
                        leftDuration = activeEffect.spec.GetLeftDuration(),
                        period = activeEffect.spec.GetPeriod(),
                        leftPeriod = activeEffect.spec.GetLeftPeriod()
                    };

                    return timeInfo;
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
                    var timeInfo = new ActiveGameplayEffectTimeInfo
                    {
                        handle = activeEffect.handle,
                        duration = activeEffect.spec.GetDuration(),
                        leftDuration = activeEffect.spec.GetLeftDuration(),
                        period = activeEffect.spec.GetPeriod(),
                        leftPeriod = activeEffect.spec.GetLeftPeriod()
                    };

                    timeInfos.Add(timeInfo);
                }
            }
        }

        private void OnOwnerTagChange(GameplayTag gameplayTag, int newCount)
        {
            
        }

        private void OnStackCountChange(ActiveGameplayEffect activeEffect, int oldStackCount, int newStackCount)
        {
            if (activeEffect.spec.gameplayEffect != null)
            {
                owner.NotifyTagMapStackCountChange(activeEffect.spec.gameplayEffect.ownedTagsContainer);
            }

            owner.NotifyTagMapStackCountChange(activeEffect.spec.dynamicGrantedTags);
            
            activeEffect.events.OnStackChanged(activeEffect, activeEffect.spec.stackCount, oldStackCount);
            owner.NotifyActiveGameplayEffectStackCountChange(activeEffect, activeEffect.spec.stackCount, oldStackCount);
        }

        private void OnDurationChange(ActiveGameplayEffect effect)
        {
            effect.events.OnTimeChanged(effect, effect.spec.GetDuration(), effect.spec.GetLeftDuration());
            owner.NotifyActiveGameplayEffectDurationChange(effect, effect.spec.GetDuration(), effect.spec.GetLeftDuration());
        }

        internal AbilitySystemComponent GetOwner()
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
                var pendingNode = pendingAddEffects.First;
                while (pendingNode != null)
                {
                    var effect = pendingNode.Value;
                    if (effect.isPendingRemove)
                    {
                        pendingRemoves -= 1;
                    }
                    else
                    {
                        gameplayEffects.Add(effect);
                    }
                    
                    pendingNode = pendingNode.Next;
                }
                
                pendingAddEffects.Clear();
            }
            
            for (var i = gameplayEffects.Count - 1; i >= 0 && pendingRemoves > 0; i--)
            {
                var effect = gameplayEffects[i];
                if (effect.isPendingRemove)
                {
                    gameplayEffects.RemoveAt(i);
                    pendingRemoves -= 1;
                }
            }
                
            if (pendingRemoves != 0)
            {
                Log.Error("ScopedActiveGameplayEffectLock has {0} pending removes after a scope lock removal", pendingRemoves);
                pendingRemoves = 0;
            }
        }

        public IEnumerator<ActiveGameplayEffect> GetEnumerator()
        {
            return new ActiveGameplayEffectsContainerEnumerator(this);
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
        
        private struct ActiveGameplayEffectsContainerEnumerator : IEnumerator<ActiveGameplayEffect>
        {
            private ActiveGameplayEffectsContainer container;
            private int index;
            private LinkedListNode<ActiveGameplayEffect> pending;

            public ActiveGameplayEffectsContainerEnumerator(ActiveGameplayEffectsContainer container)
            {
                this.container = container;
                index = 0;
                if (container.pendingAddEffects.Count > 0)
                {
                    pending = container.pendingAddEffects.First;
                }
                else
                {
                    pending = null;
                }

                Current = null;
            }

            public bool MoveNext()
            {
                while (index >= 0 && index < container.gameplayEffects.Count)
                {
                    Current = container.gameplayEffects[index];
                    index += 1;

                    if (Current != null && !Current.isPendingRemove)
                    {
                        return true;
                    }
                }

                while (pending != null)
                {
                    Current = pending.Value;
                    pending = pending.Next;
                    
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