using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Framework.GameplayTags;
using Framework.Logger;
using Framework.Pool;
using UnityEngine;

namespace Framework.GameplayAbilities
{
    public class AbilitySystemComponent : MonoBehaviour, IScopeLockable
    {
        private readonly List<GameplayAbilitySpec> activatableAbilities = new List<GameplayAbilitySpec>();
        private readonly ActiveGameplayEffectsContainer activeGameplayEffects = new ActiveGameplayEffectsContainer();
        private readonly List<AttributeSet> attributeSets = new List<AttributeSet>();
        private readonly GameplayAbilityActorInfo abilityActorInfo = new GameplayAbilityActorInfo();

        private GameplayTagCountContainer gameplayTagCountContainer = new GameplayTagCountContainer();
        private GameplayTagCountContainer blockAbilityTags = new GameplayTagCountContainer();
        
        private event GameplayAbilityGenericDelegate onGameplayAbilityEndedEvent;
        private event GameplayAbilityEndedWithDataDelegate onGameplayAbilityEndedWithDataEvent;
        private event GameplayAbilityGenericDelegate onGameplayAbilityCommitedEvent;
        private event GameplayAbilityGenericDelegate onGameplayAbilityActivatedEvent;
        private event GameplayAbilityFailedDelegate onGameplayAbilityFailedEvent;
        private event GameplayEffectImmunityBlockDelegate onGameplayEffectImmunityBlockEvent;
        private event ActiveGameplayEffectAddedOrRemovedDelegate onActiveGameplayEffectAddedEvent;
        private event ActiveGameplayEffectAddedOrRemovedDelegate onActiveGameplayEffectRemovedEvent;
        public event ActiveGameplayEffectStackChangedDelegate onActiveGameplayEffectStackCountChangedEvent;
        public event ActiveGameplayEffectTimeChangedDelegate onActiveGameplayEffectTimeChangedEvent;
        private event ActiveGameplayEffectInhibitionChangedDelegate onActiveGameplayEffectInhibitionChangedEvent;

        public int scopeLockCount { get; set; }
        private readonly List<GameplayAbilitySpecHandle> abilityPendingRemoves = new List<GameplayAbilitySpecHandle>();
        private readonly List<GameplayAbilitySpec> abilityPendingAdds = new List<GameplayAbilitySpec>();

        /** Abilities that are triggered from a gameplay event */
        private readonly Dictionary<GameplayTag, List<GameplayAbilitySpecHandle>> gameplayEventTriggeredAbilities = new Dictionary<GameplayTag, List<GameplayAbilitySpecHandle>>();

        /** Abilities that are triggered from a tag being added to the owner */
        private readonly Dictionary<GameplayTag, List<GameplayAbilitySpecHandle>> ownedTagTriggeredAbilities = new Dictionary<GameplayTag, List<GameplayAbilitySpecHandle>>();

        private readonly Dictionary<GameplayTag, GameplayEventDelegate> gameplayEventExplicitEvents = new Dictionary<GameplayTag, GameplayEventDelegate>();
        private readonly Dictionary<GameplayTagContainer, GameplayEventTagDelegate> gameplayEventTagContainerEvents = new Dictionary<GameplayTagContainer, GameplayEventTagDelegate>();

        /** Suppress all GameplayCues on this component */
        private bool suppressGameplayCues;

        private void Awake()
        {
            gameplayTagCountContainer.Init();
            blockAbilityTags.Init();
            activeGameplayEffects.RegisterWithOwner(this);
        }

        public void InitAbilityActorInfo(Actor ownerActor, Actor avatarActor)
        {
            abilityActorInfo.InitFromActor(ownerActor, avatarActor, this);
        }

        public void Tick(float deltaTime)
        {
            activeGameplayEffects.Tick(deltaTime);
        }

        public GameplayAbilitySpecHandle GiveAbility(GameplayAbilitySpec spec)
        {
            if (spec.ability == null)
            {
                return GameplayAbilitySpecHandle.empty;
            }

            if (scopeLockCount > 0)
            {
                abilityPendingAdds.Add(spec);
                return spec.handle;
            }
            
            using var locker = new ScopeLocker(this);
            
            activatableAbilities.Add(spec);
            if (spec.ability.instancingPolicy == GameplayAbilityInstancingPolicy.InstancedPerActor)
            {
                CreateNewInstanceOfAbility(spec, spec.ability);
            }
            
            OnGiveAbility(spec);
            
            Log.Debug("GiveAbility {0}", spec.ability.name);
            return spec.handle;
        }

        public GameplayAbilitySpecHandle GiveAbilityAndActivateOnce(GameplayAbilitySpec spec)
        {
            if (spec.ability == null)
            {
                return GameplayAbilitySpecHandle.empty;
            }

            if (spec.ability.instancingPolicy == GameplayAbilityInstancingPolicy.NonInstanced)
            {
                Log.Error("GiveAbilityAndActivateOnce called on ability {0} that is non instanced, not allowed!", spec.ability.name);
                return GameplayAbilitySpecHandle.empty;
            }

            spec.activateOnce = true;
            var handle = GiveAbility(spec);

            var foundSpec = FindAbilitySpecFromHandle(handle);
            if (foundSpec != null)
            {
                foundSpec.removeAfterActivation = true;
                if (!TryActivateAbilityInternal(handle, out _))
                {
                    ClearAbility(handle);
                    return GameplayAbilitySpecHandle.empty;
                }
            }
            
            return handle;
        }

        private void OnGiveAbility(GameplayAbilitySpec spec)
        {
            var specAbility = spec.ability;
            if (specAbility == null)
            {
                return;
            }

            GameplayAbility ability;
            if (specAbility.instancingPolicy == GameplayAbilityInstancingPolicy.InstancedPerActor)
            {
                ability = spec.GetPrimaryInstance();
                if (ability == null)
                {
                    ability = CreateNewInstanceOfAbility(spec, specAbility);
                }
            }
            else
            {
                ability = specAbility;
            }

            var abilityTriggers = specAbility.abilityTriggers;
            if (abilityTriggers != null)
            {
                foreach (var abilityTrigger in abilityTriggers)
                {
                    var eventTag = abilityTrigger.triggerTag;
                    var triggerAbilityMap = abilityTrigger.triggerSource == GameplayAbilityTriggerSource.GameplayEvent ? gameplayEventTriggeredAbilities : ownedTagTriggeredAbilities;
                    if (!triggerAbilityMap.TryGetValue(eventTag, out var specHandles))
                    {
                        specHandles = new List<GameplayAbilitySpecHandle>();
                        triggerAbilityMap.Add(eventTag, specHandles);
                        
                        if (abilityTrigger.triggerSource != GameplayAbilityTriggerSource.GameplayEvent)
                        {
                            RegisterGameplayTagEvent(eventTag, GameplayTagEventType.NewOrRemoved, MonitoredTagChanged);
                        }
                    }

                    specHandles.Add(spec.handle);
                }
            }

            if (ability != null)
            {
                ability.OnGiveAbility(abilityActorInfo, spec);
            }
        }

        private void MonitoredTagChanged(GameplayTag gameplayTag, int count)
        {
            //IncrementAbilityListLock();
            using var locker = new ScopeLocker(this);

            if (ownedTagTriggeredAbilities.TryGetValue(gameplayTag, out var specHandles))
            {
                var handlesCount = specHandles.Count;
                if (handlesCount > 0)
                {
                    var handles = ListPool<GameplayAbilitySpecHandle>.Get(handlesCount);
                    handles.AddRange(specHandles);
                    
                    foreach (var handle in handles)
                    {
                        var spec = FindAbilitySpecFromHandle(handle);
                        if (spec == null || spec.ability == null)
                        {
                            continue;
                        }
                        
                        var abilityTriggers = spec.ability.abilityTriggers;
                        if (abilityTriggers != null)
                        {
                            foreach (var abilityTrigger in abilityTriggers)
                            {
                                var eventTag = abilityTrigger.triggerTag;
                                if (eventTag == gameplayTag)
                                {
                                    if (count > 0)
                                    {
                                        var eventData = new GameplayEventData
                                        {
                                            eventTag = eventTag,
                                            instigator = abilityActorInfo.ownerActor,
                                            target = abilityActorInfo.ownerActor,
                                            eventMagnitude = count
                                        };

                                        TryActivateAbilityInternal(spec.handle, out _, eventData);
                                    }
                                    else if (count == 0 && abilityTrigger.triggerSource == GameplayAbilityTriggerSource.OwnedTagPresent)
                                    {
                                        CancelAbility(spec);
                                    }
                                }
                            }
                        }
                    }

                    ListPool<GameplayAbilitySpecHandle>.Release(handles);
                }
            }
            
            //DecrementAbilityListLock();
        }

        public void SetRemoveAbilityOnEnd(GameplayAbilitySpecHandle handle)
        {
            var spec = FindAbilitySpecFromHandle(handle);
            if (spec != null)
            {
                if (spec.IsActive())
                {
                    spec.removeAfterActivation = true;
                }
                else
                {
                    ClearAbility(handle);
                }
            }
        }

        public bool TryActivateAbility(GameplayAbility abilityToActive)
        {
            foreach (var abilitySpec in activatableAbilities)
            {
                if (abilitySpec.ability == abilityToActive)
                {
                    return TryActivateAbility(abilitySpec.handle);
                }
            }
            
            return false;
        }

        public bool TryActivateAbility(GameplayAbilitySpecHandle handle)
        {
            if (!CheckActivateAbility(handle, true))
            {
                return false;
            }

            return TryActivateAbilityInternal(handle, out _, null, false);
        }

        private bool TryActivateAbilityInternal(GameplayAbilitySpecHandle handle, out GameplayAbility outInstance, GameplayEventData? eventData = null, bool needCheck = true)
        {
            outInstance = null;
            if (needCheck && !CheckActivateAbility(handle))
            {
                return false;
            }
            
            var spec = FindAbilitySpecFromHandle(handle);
            var ability = spec.ability;
            var instance = spec.GetPrimaryInstance();

            {
                GameplayTagContainer? failureTags = new GameplayTagContainer();

                var canActivateAbilitySource = instance;
                if (canActivateAbilitySource == null)
                {
                    canActivateAbilitySource = ability;
                }

                GameplayTagContainer? sourceTags = null;
                GameplayTagContainer? targetTas = null;
                if (eventData != null)
                {
                    sourceTags = eventData.Value.instigatorTags;
                    targetTas = eventData.Value.targetTags;
                }
                
                if (!canActivateAbilitySource.CanActivateAbility(handle, abilityActorInfo, sourceTags, targetTas, ref failureTags))
                {
                    NotifyAbilityFailed(handle, canActivateAbilitySource, failureTags.GetValueOrDefault());
                    return false;
                }
            }

            if (ability.instancingPolicy == GameplayAbilityInstancingPolicy.InstancedPerActor)
            {
                if (instance == null)
                {
                    Log.Warning("InternalTryActivateAbility called but instanced ability is missing! Ability: {0}", ability.name);
                    return false;
                }

                if (spec.IsActive())
                {
                    if (ability.retriggerInstancedAbility)
                    {
                        instance.EndAbility(handle, abilityActorInfo, false);
                    }
                    else
                    {
                        Log.Debug("Can't activate instanced per actor ability {0} when their is already a currently active instance for this actor.", ability.name);
                        return false;
                    }
                }
            }

            spec.activeCount += 1;

            if (ability.instancingPolicy == GameplayAbilityInstancingPolicy.InstancedPerExecution)
            {
                instance = CreateNewInstanceOfAbility(spec, ability);
                instance.CallActivateAbility(handle, abilityActorInfo);
            }
            else if (instance != null)
            {
                instance.CallActivateAbility(handle, abilityActorInfo);
            }
            else
            {
                ability.CallActivateAbility(handle, abilityActorInfo);
            }

            if (instance != null)
            {
                outInstance = instance;
            }
            
            return true;
        }

        private bool CheckActivateAbility(GameplayAbilitySpecHandle handle, bool checkRemove = false)
        {
            var spec = FindAbilitySpecFromHandle(handle);
            if (spec == null)
            {
                Log.Warning("TryActivateAbility called with invalid Handle");
                return false;
            }

            var ability = spec.ability;
            if (ability == null)
            {
                Log.Warning("TryActivateAbility called with invalid Ability");
                return false;
            }

            if (abilityActorInfo.ownerActor == null || abilityActorInfo.avatarActor == null)
            {
                return false;
            }

            if (checkRemove && (spec.pendingRemove || spec.removeAfterActivation))
            {
                return false;
            }
            
            return true;
        }

        public void CancelAbility(GameplayAbility ability)
        {
            using var locker = new ScopeLocker(this);

            foreach (var spec in activatableAbilities)
            {
                if (spec.ability == ability)
                {
                    CancelAbility(spec);
                }
            }
        }

        public void CancelAbility(GameplayAbilitySpecHandle handle)
        {
            using var locker = new ScopeLocker(this);

            foreach (var spec in activatableAbilities)
            {
                if (spec.handle == handle)
                {
                    CancelAbility(spec);
                    break;
                }
            }
        }

        public void CancelAbilities(GameplayTagContainer withTags, GameplayTagContainer withoutTags, GameplayAbility ignore = null)
        {
            using var locker = new ScopeLocker(this);

            foreach (var spec in activatableAbilities)
            {
                var withTagPass = spec.ability.abilityTags.HasAny(withTags);
                var withoutTagPass = !spec.ability.abilityTags.HasAny(withoutTags);
                if (withTagPass && withoutTagPass)
                {
                    CancelAbility(spec, ignore);
                }
            }
        }

        public void CancelAllAbiliities(GameplayAbility ignore = null)
        {
            using var locker = new ScopeLocker(this);

            foreach (var spec in activatableAbilities)
            {
                CancelAbility(spec, ignore);
            }
        }

        public void CancelAbility(GameplayAbilitySpec spec, GameplayAbility ignore = null)
        {
            if (spec.ability.instancingPolicy == GameplayAbilityInstancingPolicy.NonInstanced)
            {
                spec.ability.CancelAbility(spec.handle, abilityActorInfo);
            }
            else
            {
                var count = spec.GetAbilityInstanceCount();
                if (count > 0)
                {
                    var instances = ListPool<GameplayAbility>.Get(count);
                    spec.GetAbilityInstances(instances);
                    foreach (var instance in instances)
                    {
                        if (instance != null && instance != ignore)
                        {
                            instance.CancelAbility(spec.handle, abilityActorInfo);
                        }
                    }

                    ListPool<GameplayAbility>.Release(instances);
                }
            }
        }

        private void NotifyAbilityFailed(GameplayAbilitySpecHandle handle, GameplayAbility ability, GameplayTagContainer failureTags)
        {
            if (onGameplayAbilityFailedEvent != null)
            {
                onGameplayAbilityFailedEvent.Invoke(ability, failureTags);
            }
        }

        internal void NotifyAbilityActivated(GameplayAbilitySpecHandle handle, GameplayAbility ability)
        {
            if (onGameplayAbilityActivatedEvent != null)
            {
                onGameplayAbilityActivatedEvent.Invoke(ability);
            }
        }

        internal void NotifyAbilityCommit(GameplayAbilitySpecHandle handle, GameplayAbility ability)
        {
            if (onGameplayAbilityCommitedEvent != null)
            {
                onGameplayAbilityCommitedEvent.Invoke(ability);
            }
        }

        internal void NotifyAbilityEnded(GameplayAbilitySpecHandle handle, GameplayAbility ability, bool wasCancelled)
        {
            var spec = FindAbilitySpecFromHandle(handle);
            if (spec == null)
            {
                return;
            }

            if (spec.activeCount > 0)
            {
                spec.activeCount -= 1;
            }

            if (onGameplayAbilityEndedEvent != null)
            {
                onGameplayAbilityEndedEvent.Invoke(ability);
            }

            if (onGameplayAbilityEndedWithDataEvent != null)
            {
                var data = new AbilityEndedData
                {
                    ability = ability,
                    handle = handle,
                    wasCancelled = wasCancelled
                };
                
                onGameplayAbilityEndedWithDataEvent.Invoke(data);
            }

            if ((ability.instancingPolicy == GameplayAbilityInstancingPolicy.InstancedPerExecution || ability.IsMarkPendingKillOnAbilityEnd()) && ability.IsInstance)
            {
                spec.RemoveAbilityInstance(ability);
                ability.Dispose();
            }

            if (spec.removeAfterActivation && !spec.IsActive())
            {
                ClearAbility(handle);
            }
            
            Log.Debug("ability {0} end", spec.ability.name);
        }

        internal void NotifyTagMapStackCountChange(GameplayTagContainer gameplayTags)
        {
            foreach (var gameplayTag in gameplayTags)
            {
                gameplayTagCountContainer.NotifyStackCountChange(gameplayTag);
            }
        }

        internal void NotifyActiveGameplayEffectStackCountChange(ActiveGameplayEffect activeEffect, int newCount, int previousCount)
        {
            if (onActiveGameplayEffectStackCountChangedEvent != null)
            {
                onActiveGameplayEffectStackCountChangedEvent.Invoke(activeEffect, newCount, previousCount);
            }
        }

        internal void NotifyActiveGameplayEffectDurationChange(ActiveGameplayEffect activeEffect, float duration, float leftDuration)
        {
            if (onActiveGameplayEffectTimeChangedEvent != null)
            {
                onActiveGameplayEffectTimeChangedEvent.Invoke(activeEffect, duration, leftDuration);
            }
        }

        internal void NotifyActiveGameplayEffectAdded(ActiveGameplayEffect activeEffect)
        {
            if (onActiveGameplayEffectAddedEvent != null)
            {
                onActiveGameplayEffectAddedEvent.Invoke(activeEffect);
            }
        }
        
        internal void NotifyActiveGameplayEffectRemoved(ActiveGameplayEffect activeEffect)
        {
            if (onActiveGameplayEffectRemovedEvent != null)
            {
                onActiveGameplayEffectRemovedEvent.Invoke(activeEffect);
            }
        }

        internal void NotifyActiveGameplayEffectInhibitedChange(ActiveGameplayEffect activeEffect, bool isInhibited)
        {
            if (onActiveGameplayEffectInhibitionChangedEvent != null)
            {
                onActiveGameplayEffectInhibitionChangedEvent.Invoke(activeEffect, isInhibited);
            }
        }

        internal void NotifyPeriodicGameplayEffectExecuteOnSelf(AbilitySystemComponent source, GameplayEffectSpec spec, ActiveGameplayEffectHandle handle)
        {
            
        }
        
        internal void NotifyPeriodicGameplayEffectExecuteOnTarget(AbilitySystemComponent target, GameplayEffectSpec spec, ActiveGameplayEffectHandle handle)
        {
            
        }

        public void ClearAllAbilities()
        {
            if (scopeLockCount != 0)
            {
                Log.Error("should never be calling this from a scoped lock situation");
                return;
            }
            
            //IncrementAbilityListLock();
            using var locker = new ScopeLocker(this);
            
            foreach (var spec in activatableAbilities)
            {
                OnRemoveAbility(spec);
            }
            
            activatableAbilities.Clear();
            CheckForClearedAbilities();

            //DecrementAbilityListLock();
        }

        public void ClearAbility(GameplayAbilitySpecHandle handle)
        {
            for (var i = 0; i < abilityPendingAdds.Count; i++)
            {
                if (abilityPendingAdds[i].handle == handle)
                {
                    abilityPendingAdds.RemoveAt(i);
                    i -= 1;
                }
            }

            for (var i = 0; i < activatableAbilities.Count; i++)
            {
                var spec = activatableAbilities[i];
                if (spec.handle == handle)
                {
                    if (scopeLockCount > 0)
                    {
                        if (!spec.pendingRemove)
                        {
                            spec.pendingRemove = true;
                            abilityPendingRemoves.Add(handle);
                        }
                    }
                    else
                    {
                        {
                            //IncrementAbilityListLock();
                            using var locker = new ScopeLocker(this);

                            OnRemoveAbility(spec);
                            activatableAbilities.RemoveAt(i);
                            i -= 1;

                            //DecrementAbilityListLock();
                        }

                        CheckForClearedAbilities();
                    }
                }
            }
        }

        private void CheckForClearedAbilities()
        {
            foreach (var triggered in gameplayEventTriggeredAbilities.Values)
            {
                for (var i = 0; i < triggered.Count; i++)
                {
                    var spec = FindAbilitySpecFromHandle(triggered[i]);
                    if (spec == null)
                    {
                        triggered.RemoveAt(i);
                        i -= 1;
                    }
                }
            }
            
            foreach (var triggered in ownedTagTriggeredAbilities.Values)
            {
                for (var i = 0; i < triggered.Count; i++)
                {
                    var spec = FindAbilitySpecFromHandle(triggered[i]);
                    if (spec == null)
                    {
                        triggered.RemoveAt(i);
                        i -= 1;
                    }
                }
            }
        }

        private void OnRemoveAbility(GameplayAbilitySpec spec)
        {
            if (spec.ability == null)
            {
                return;
            }
            
            var abilityTriggers = spec.ability.abilityTriggers;
            if (abilityTriggers != null)
            {
                foreach (var abilityTrigger in abilityTriggers)
                {
                    var eventTag = abilityTrigger.triggerTag;
                    var triggerAbilityMap = abilityTrigger.triggerSource == GameplayAbilityTriggerSource.GameplayEvent ? gameplayEventTriggeredAbilities : ownedTagTriggeredAbilities;
                    if (triggerAbilityMap.TryGetValue(eventTag, out var specHandles))
                    {
                        specHandles.Remove(spec.handle);
                        if (specHandles.Count == 0)
                        {
                            triggerAbilityMap.Remove(eventTag);
                            
                            if (abilityTrigger.triggerSource != GameplayAbilityTriggerSource.GameplayEvent)
                            {
                                UnregisterGameplayTagEvent(eventTag, GameplayTagEventType.NewOrRemoved, MonitoredTagChanged);
                            }
                        }
                    }
                }
            } 

            if (spec.ability.instancingPolicy == GameplayAbilityInstancingPolicy.NonInstanced)
            {
                if (spec.IsActive())
                {
                    Log.Warning("Remove non instanced ability {0} while spec is active", spec.ability.name);
                }
                
                spec.ability.OnRemoveAbility(abilityActorInfo, spec);
            }
            else if (spec.ability.instancingPolicy == GameplayAbilityInstancingPolicy.InstancedPerActor)
            {
                var primaryInstance = spec.GetPrimaryInstance();
                if (primaryInstance != null)
                {
                    if (primaryInstance.IsActive())
                    {
                        primaryInstance.SetMarkPendingKillOnAbilityEnd(true);
                        primaryInstance.EndAbilityInstance();
                    }
                    else
                    {
                        primaryInstance.Dispose();
                    }
                    
                    primaryInstance.OnRemoveAbility(abilityActorInfo, spec);
                }
                
                spec.ClearAbilityInstances();
            }
            else if (spec.ability.instancingPolicy == GameplayAbilityInstancingPolicy.InstancedPerExecution)
            {
                var count = spec.GetAbilityInstanceCount();
                if (count > 0)
                {
                    var instances = ListPool<GameplayAbility>.Get(count);
                    spec.GetAbilityInstances(instances);
                    foreach (var instance in instances)
                    {
                        if (instance == null)
                        {
                            continue;
                        }

                        if (instance.IsActive())
                        {
                            instance.EndAbilityInstance();
                        }
                        else
                        {
                            instance.Dispose();
                        }
                    }

                    ListPool<GameplayAbility>.Release(instances);
                }

                spec.ability.OnRemoveAbility(abilityActorInfo, spec);
                spec.ClearAbilityInstances();
            }
        }

        public virtual void HandleChangeAbilityCanBeCanceled(GameplayTagContainer abilityTags, GameplayAbility ability, bool canBecanceled)
        {
            
        }

        public int HandleGameplayEvent(GameplayTag eventTag, GameplayEventData? payload)
        {
            var triggeredCount = 0;
            if (payload == null)
            {
                return triggeredCount;
            }
            
            //IncrementAbilityListLock();
            using var locker = new ScopeLocker(this);

            var currTag = eventTag;
            while (currTag.IsValid)
            {
                if (gameplayEventTriggeredAbilities.TryGetValue(currTag, out var handles))
                {
                    var count = handles.Count;
                    if (count > 0)
                    {
                        var specHandles = ListPool<GameplayAbilitySpecHandle>.Get(count);
                        specHandles.AddRange(handles);
                        foreach (var handle in specHandles)
                        {
                            if (TriggerAbilityFromGameplayEvent(handle, eventTag, payload))
                            {
                                triggeredCount += 1;
                            }
                        }

                        ListPool<GameplayAbilitySpecHandle>.Release(specHandles);
                    }
                }
                
                currTag = currTag.RequestDirectParent();
            }

            var eventData = payload.Value;
            if (gameplayEventExplicitEvents.TryGetValue(eventTag, out var explicitEvent))
            {
                if (explicitEvent != null)
                {
                    explicitEvent.Invoke(eventData);
                }
            }

            if (gameplayEventTagContainerEvents.Count > 0)
            {
                var delegates = ListPool<GameplayEventTagDelegate>.Get();
            
                foreach (var temp in gameplayEventTagContainerEvents)
                {
                    var key = temp.Key;
                    if (key.IsEmpty || eventTag.MatchesAny(key))
                    {
                        delegates.Add(temp.Value);
                    }
                }

                foreach (var del in delegates)
                {
                    del.Invoke(eventTag, eventData);
                }

                ListPool<GameplayEventTagDelegate>.Release(delegates);
            }
            
            //DecrementAbilityListLock();
            return triggeredCount;
        }

        private bool TriggerAbilityFromGameplayEvent(GameplayAbilitySpecHandle handle, GameplayTag eventTag, GameplayEventData? payload)
        {
            if (payload == null)
            {
                return false;
            }
            
            var spec = FindAbilitySpecFromHandle(handle);
            if (spec == null)
            {
                Log.Error("Failed to find gameplay ability spec, eventTag: {0}", eventTag.ToString());
                return false;
            }

            var instance = spec.GetPrimaryInstance();
            if (instance == null)
            {
                instance = spec.ability;
            }

            if (instance == null)
            {
                return false;
            }

            var tempPayload = payload.Value;
            tempPayload.eventTag = eventTag;

            if (!TryActivateAbilityInternal(handle, out _, tempPayload))
            {
                return false;
            }

            return true;
        }

        public GameplayEffectSpecHandle MakeOutgoingSpec(GameplayEffect gameplayEffect, int level)
        {
            var context = MakeEffectContext();
            return MakeOutgoingSpec(gameplayEffect, level, context);
        }
        
        public GameplayEffectSpecHandle MakeOutgoingSpec(GameplayEffect gameplayEffect, int level, GameplayEffectContextHandle context)
        {
            if (gameplayEffect != null)
            {
                if (!context.IsValid())
                {
                    context = MakeEffectContext();
                }
                
                var spec = new GameplayEffectSpec(gameplayEffect, context, level);
                return new GameplayEffectSpecHandle(spec);
            }
            
            return GameplayEffectSpecHandle.empty;
        }
        
        public GameplayEffectContextHandle MakeEffectContext()
        {
            var context = AbilitySystemGlobals.Get().AllocGameplayEffectContext();
            if (context != null)
            {
                context.AddInstigator(abilityActorInfo.ownerActor, abilityActorInfo.avatarActor);
                return new GameplayEffectContextHandle(context);
            }
            
            return GameplayEffectContextHandle.empty;
        }

        public ActiveGameplayEffectHandle ApplyGameplayEffectSpecToSelf(GameplayEffect gameplayEffect, int level, GameplayEffectContextHandle context, int stacks = 1)
        {
            if (gameplayEffect != null)
            {
                var spec = new GameplayEffectSpec(gameplayEffect, context, level)
                {
                    stackCount = stacks
                };
                
                return ApplyGameplayEffectSpecToSelf(spec);
            }

            return ActiveGameplayEffectHandle.empty;
        }

        public ActiveGameplayEffectHandle ApplyGameplayEffectToTarget(GameplayEffect gameplayEffect, AbilitySystemComponent target, int level, int stacks = 1)
        {
            return ApplyGameplayEffectToTarget(gameplayEffect, target, level, MakeEffectContext(), stacks);
        }
        
        public ActiveGameplayEffectHandle ApplyGameplayEffectToTarget(GameplayEffect gameplayEffect, AbilitySystemComponent target, int level, GameplayEffectContextHandle context, int stacks = 1)
        {
            if (gameplayEffect != null)
            {
                if (!context.IsValid())
                {
                    context = MakeEffectContext();
                }

                var	spec = new GameplayEffectSpec(gameplayEffect, context, level)
                {
                    stackCount = stacks
                };
                
                return ApplyGameplayEffectSpecToTarget(spec, target);
            }
            
            return ActiveGameplayEffectHandle.empty;
        }

        public ActiveGameplayEffectHandle ApplyGameplayEffectSpecToTarget(GameplayEffectSpec spec, AbilitySystemComponent target)
        {
            if (target != null)
            {
                return target.ApplyGameplayEffectSpecToSelf(spec);
            }
            
            return ActiveGameplayEffectHandle.empty;
        }

        public ActiveGameplayEffectHandle ApplyGameplayEffectSpecToSelf(GameplayEffectSpec spec)
        {
            using var locker = new ScopeLocker(activeGameplayEffects);

            foreach (var modifierInfo in spec.gameplayEffect.modifiers)
            {
                if (modifierInfo.attribute == null)
                {
                    Log.Warning("{0} has a null modifier attribute.", spec.gameplayEffect.name);

                    return ActiveGameplayEffectHandle.empty;
                }
            }
            
            if (activeGameplayEffects.HasApplicationImmunityToSpec(spec, out var immunityEffect))
            {
                OnGameplayEffectImmunityBlock(spec, immunityEffect);
                return ActiveGameplayEffectHandle.empty;
            }

            var chanceToApply = spec.GetChanceToApplyToTarget();
            if (!AbilitySystemHelper.CanChanceApply(chanceToApply))
            {
                return ActiveGameplayEffectHandle.empty;
            }

            {
                var tags = GameplayTagContainerPool.Get();
                using (tags)
                {
                    //GetOwnedGameplayTags(ref tags);
                    tags.CopyFrom(GetOwnedGameplayTags());
                    if (!spec.gameplayEffect.applicationTagRequirements.RequirementsMet(tags))
                    {
                        return ActiveGameplayEffectHandle.empty;
                    }

                    if (!spec.gameplayEffect.removalTagRequirements.IsEmpty() && spec.gameplayEffect.removalTagRequirements.RequirementsMet(tags))
                    {
                        return ActiveGameplayEffectHandle.empty;
                    }
                }
            }

            if (spec.gameplayEffect.applicationRequirements != null)
            {
                foreach (var applicationRequirement in spec.gameplayEffect.applicationRequirements)
                {
                    if (!applicationRequirement.CanApplyGameplayEffect(spec.gameplayEffect, spec, this))
                    {
                        return ActiveGameplayEffectHandle.empty;
                    }
                }
            }

            var appliedEffect = activeGameplayEffects.ApplyGameplayEffectSpec(spec, out var foundExistingStackableGe);
            if (appliedEffect == null)
            {
                return ActiveGameplayEffectHandle.empty;
            }

            var appliedSpec = appliedEffect.spec;
            var myHandle = appliedEffect.handle;
            if (!suppressGameplayCues && spec.gameplayEffect.durationPolicy != GameplayEffectDurationType.Instant && !appliedEffect.isInhibited
                && (!foundExistingStackableGe || !spec.gameplayEffect.suppressStackingCues))
            {
                if (appliedSpec.stackCount > spec.stackCount)
                {
                    
                }
                else
                {
                    
                }
            }

            if (spec.gameplayEffect.durationPolicy == GameplayEffectDurationType.Instant)
            {
                if (appliedSpec.gameplayEffect.ongoingTagRequirements.IsEmpty())
                {
                    ExecuteGameplayEffect(appliedSpec);
                }
                else
                {
                    Log.Warning("{0} is instant but has tag requirements. Tag requirements can only be used with gameplay effects that have a duration. This gameplay effect will be ignored.", spec.gameplayEffect.name);
                }
            }
            
            // if (spec.GetPeriod() != GameplayEffect.NO_PERIOD && spec.targetEffectSpecs.Num() > 0)
            // {
            //     ABILITY_LOG(Warning, TEXT("%s is periodic but also applies GameplayEffects to its target. GameplayEffects will only be applied once, not every period."), *Spec.Def->GetPathName());
            // }

            activeGameplayEffects.AttemptRemoveActiveEffectsOnEffectApplication(spec, myHandle);

            var instigatorASC = spec.GetContext().GetInstigatorAbilitySystemComponent();
            OnGameplayEffectAppliedToSelf(instigatorASC, appliedSpec, myHandle);

            if (instigatorASC != null)
            {
                instigatorASC.OnGameplayEffectAppliedToTarget(this, appliedSpec, myHandle);
            }

            return myHandle;
        }

        public float GetGameplayAbilityCooldownRemaining(GameplayAbilitySpecHandle handle)
        {
            foreach (var abilitySpec in activatableAbilities)
            {
                if (abilitySpec.handle == handle)
                {
                    return GetGameplayAbilityCooldownRemaining(abilitySpec);
                }
            }

            return 0;
        }
        
        public float GetGameplayAbilityCooldownRemaining(GameplayAbilitySpec spec)
        {
            return spec.ability.GetCooldownTimeRemaining(abilityActorInfo);
        }
        
        public float GetActiveGameplayEffectRemaining(GameplayEffect gameplayEffect)
        {
            return activeGameplayEffects.GetActiveGameplayEffectRemaining(gameplayEffect);
        }

        public ActiveGameplayEffectTimeInfo GetActiveGameplayEffectTimeInfo(GameplayEffect gameplayEffect)
        {
            return activeGameplayEffects.GetActiveGameplayEffectTimeInfo(gameplayEffect);
        }
        
        public float GetActiveGameplayEffectRemaining(ActiveGameplayEffectHandle handle)
        {
            return activeGameplayEffects.GetActiveGameplayEffectRemaining(handle);
        }
        
        public ActiveGameplayEffectTimeInfo GetActiveGameplayEffectTimeInfo(ActiveGameplayEffectHandle handle)
        {
            return activeGameplayEffects.GetActiveGameplayEffectTimeInfo(handle);
        }
        
        public float GetActiveGameplayEffectRemaining(GameplayEffectQuery query)
        {
            return activeGameplayEffects.GetActiveGameplayEffectRemaining(query);

        }
        
        public void GetActiveGameplayEffectsRemaining(GameplayEffectQuery query, List<float> remainings)
        {
            activeGameplayEffects.GetActiveGameplayEffectsRemaining(query, remainings);
        }
        
        public ActiveGameplayEffectTimeInfo GetActiveGameplayEffectTimeInfo(GameplayEffectQuery query)
        {
            return activeGameplayEffects.GetActiveGameplayEffectTimeInfo(query);

        }
        
        public void GetActiveGameplayEffectsTimeInfo(GameplayEffectQuery query, List<ActiveGameplayEffectTimeInfo> timeInfos)
        {
            activeGameplayEffects.GetActiveGameplayEffectsTimeInfo(query, timeInfos);

        }

        [MethodImpl((MethodImplOptions)256)]
        private void ExecuteGameplayEffect(GameplayEffectSpec spec)
        {
            activeGameplayEffects.ExecuteActiveEffectsFrom(spec);
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public void ExecutePeriodicEffect(ActiveGameplayEffectHandle handle)
        {
            activeGameplayEffects.ExecutePeriodicGameplayEffect(handle);
        }

        [MethodImpl((MethodImplOptions)256)]
        public void CheckDurationExpired(ActiveGameplayEffectHandle handle)
        {
            activeGameplayEffects.CheckDurationExpired(handle);
        }

        private void OnGameplayEffectImmunityBlock(GameplayEffectSpec spec, ActiveGameplayEffect immunityEffect)
        {
            if (onGameplayEffectImmunityBlockEvent != null)
            {
                onGameplayEffectImmunityBlockEvent.Invoke(spec, immunityEffect);
            }
        }

        public void RegisterGameplayEffectImmunityBlock(GameplayEffectImmunityBlockDelegate onGameplayEffectImmunityBlock)
        {
            onGameplayEffectImmunityBlockEvent += onGameplayEffectImmunityBlock;
        }
        
        public void UnregisterGameplayEffectImmunityBlock(GameplayEffectImmunityBlockDelegate onGameplayEffectImmunityBlock)
        {
            onGameplayEffectImmunityBlockEvent -= onGameplayEffectImmunityBlock;
        }
        
        public void RegisterGameplayEventTagContainerEvent(GameplayTagContainer tags, GameplayEventTagDelegate onGameplayEventTag)
        {
            if (gameplayEventTagContainerEvents.TryGetValue(tags, out var gameplayEventTagEvent))
            {
                gameplayEventTagEvent += onGameplayEventTag;
                gameplayEventTagContainerEvents[tags] = gameplayEventTagEvent;
            }
            else
            {
                gameplayEventTagEvent = onGameplayEventTag;
                var key = new GameplayTagContainer(tags);
                gameplayEventTagContainerEvents.Add(key, gameplayEventTagEvent);
            }
        }

        public void UnregisterGameplayEventTagContainerEvent(GameplayTagContainer tags, GameplayEventTagDelegate onGameplayEventTag)
        {
            if (gameplayEventTagContainerEvents.TryGetValue(tags, out var gameplayEventTagEvent))
            {
                gameplayEventTagEvent -= onGameplayEventTag;
                if (gameplayEventTagEvent == null)
                {
                    gameplayEventTagContainerEvents.Remove(tags);
                }
                else
                {
                    gameplayEventTagContainerEvents[tags] = gameplayEventTagEvent;
                }
            }
        }

        public void RegisterGameplayEventExplicityEvent(GameplayTag gameplayTag, GameplayEventDelegate onGameplayEvent)
        {
            if (gameplayEventExplicitEvents.TryGetValue(gameplayTag, out var gameplayEventExplicityEvent))
            {
                gameplayEventExplicityEvent += onGameplayEvent;
            }
            else
            {
                gameplayEventExplicityEvent = onGameplayEvent;
            }

            gameplayEventExplicitEvents[gameplayTag] = gameplayEventExplicityEvent;
        }
        
        public void UnregisterGameplayEventExplicityEvent(GameplayTag gameplayTag, GameplayEventDelegate onGameplayEvent)
        {
            if (gameplayEventExplicitEvents.TryGetValue(gameplayTag, out var gameplayEventExplicityEvent))
            {
                gameplayEventExplicityEvent -= onGameplayEvent;
                if (gameplayEventExplicityEvent == null)
                {
                    gameplayEventExplicitEvents.Remove(gameplayTag);
                }
                else
                {
                    gameplayEventExplicitEvents[gameplayTag] = gameplayEventExplicityEvent;
                }
            }
        }

        public AttributeSet GetAttributeSet(GameplayAttribute attribute)
        {
            foreach (var attributeSet in attributeSets)
            {
                if (attributeSet.HasAttribute(attribute))
                {
                    return attributeSet;
                }
            }
            
            return null;
        }

        [MethodImpl((MethodImplOptions)256)]
        public void RegisterGameplayAbilityEndedEvent(GameplayAbilityGenericDelegate onGameplayAbilityEnded)
        {
            onGameplayAbilityEndedEvent += onGameplayAbilityEnded;
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public void UnregisterGameplayAbilityEndedEvent(GameplayAbilityGenericDelegate onGameplayAbilityEnded)
        {
            onGameplayAbilityEndedEvent -= onGameplayAbilityEnded;
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public void RegisterGameplayAbilityEndedWithDataEvent(GameplayAbilityEndedWithDataDelegate onGameplayAbilityEndedWithData)
        {
            onGameplayAbilityEndedWithDataEvent += onGameplayAbilityEndedWithData;
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public void UnregisterGameplayAbilityEndedWithDataEvent(GameplayAbilityEndedWithDataDelegate onGameplayAbilityEndedWithData)
        {
            onGameplayAbilityEndedWithDataEvent -= onGameplayAbilityEndedWithData;
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public void RegisterGameplayAbilityCommitedEvent(GameplayAbilityGenericDelegate onGameplayAbilityCommited)
        {
            onGameplayAbilityCommitedEvent += onGameplayAbilityCommited;
        }

        [MethodImpl((MethodImplOptions)256)]
        public void UnregisterGameplayAbilityCommitedEvent(GameplayAbilityGenericDelegate onGameplayAbilityCommited)
        {
            onGameplayAbilityCommitedEvent -= onGameplayAbilityCommited;
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public void RegisterGameplayAbilityActivatedEvent(GameplayAbilityGenericDelegate onGameplayAbilityActivated)
        {
            onGameplayAbilityActivatedEvent += onGameplayAbilityActivated;
        }

        [MethodImpl((MethodImplOptions)256)]
        public void UnregisterGameplayAbilityActivatedEvent(GameplayAbilityGenericDelegate onGameplayAbilityActivated)
        {
            onGameplayAbilityActivatedEvent -= onGameplayAbilityActivated;
        }

        [MethodImpl((MethodImplOptions)256)]
        public void RegisterGameplayAbilityFailedEvent(GameplayAbilityFailedDelegate onGameplayAbilityFailed)
        {
            onGameplayAbilityFailedEvent += onGameplayAbilityFailed;
        }

        [MethodImpl((MethodImplOptions)256)]
        public void UnregisterGameplayAbilityFailedEvent(GameplayAbilityFailedDelegate onGameplayAbilityFailed)
        {
            onGameplayAbilityFailedEvent -= onGameplayAbilityFailed;
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public void RegisterGameplayTagEvent(GameplayTag gameplayTag, GameplayTagEventType type, GameplayEffectTagCountChangeDelegate onGameplayEffectTagCountChange)
        {
            gameplayTagCountContainer.RegisterGameplayTagEvent(gameplayTag, type, onGameplayEffectTagCountChange);
        }

        [MethodImpl((MethodImplOptions)256)]
        public void UnregisterGameplayTagEvent(GameplayTag gameplayTag, GameplayTagEventType type, GameplayEffectTagCountChangeDelegate onGameplayEffectTagCountChange)
        {
            gameplayTagCountContainer.UnregisterGameplayTagEvent(gameplayTag, type, onGameplayEffectTagCountChange);
        }

        [MethodImpl((MethodImplOptions)256)]
        public void RegisterGenericGameplayTagEvent(GameplayTagEventType type, GameplayEffectTagCountChangeDelegate onGameplayEffectTagCountChange)
        {
            gameplayTagCountContainer.RegisterGenericGameplayEvent(type, onGameplayEffectTagCountChange);
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public void UnregisterGenericGameplayTagEvent(GameplayTagEventType type, GameplayEffectTagCountChangeDelegate onGameplayEffectTagCountChange)
        {
            gameplayTagCountContainer.UnregisterGenericGameplayEvent(type, onGameplayEffectTagCountChange);
        }

        [MethodImpl((MethodImplOptions)256)]
        public bool HasMatchingGameplayTag(GameplayTag gameplayTag)
        {
            return gameplayTagCountContainer.HasMatchingGameplayTag(gameplayTag);
        }

        [MethodImpl((MethodImplOptions)256)]
        public bool HasAllMatchingGameplayTags(GameplayTagContainer gameplayTags)
        {
            return gameplayTagCountContainer.HasAllMatchingGameplayTags(gameplayTags);
        }

        [MethodImpl((MethodImplOptions)256)]
        public bool HasAnyMatchingGameplayTags(GameplayTagContainer gameplayTags)
        {
            return gameplayTagCountContainer.HasAnyMatchingGameplayTags(gameplayTags);
        }

        [MethodImpl((MethodImplOptions)256)]
        public void GetOwnedGameplayTags(ref GameplayTagContainer tagContainer)
        {
            tagContainer.CopyFrom(gameplayTagCountContainer.GetExplicitGameplayTags());
        }

        public GameplayTagContainer GetOwnedGameplayTags()
        {
            return gameplayTagCountContainer.GetExplicitGameplayTags();
        }

        [MethodImpl((MethodImplOptions)256)]
        public int GetTagCount(GameplayTag gameplayTag)
        {
            return gameplayTagCountContainer.GetTagCount(gameplayTag);
        }

        [MethodImpl((MethodImplOptions)256)]
        public void AddLooseGameplayTag(GameplayTag gameplayTag, int count = 1)
        {
            UpdateTagMap(gameplayTag, count);
        }

        [MethodImpl((MethodImplOptions)256)]
        public void RemoveLooseGameplayTag(GameplayTag gameplayTag, int count = 1)
        {
            UpdateTagMap(gameplayTag, -count);
        }

        [MethodImpl((MethodImplOptions)256)]
        public void SetLooseGameplayTag(GameplayTag gameplayTag, int count = 1)
        {
            SetTagMap(gameplayTag, count);
        }

        [MethodImpl((MethodImplOptions)256)]
        public void AddLooseGameplayTags(GameplayTagContainer gameplayTags, int count = 1)
        {
            UpdateTagMap(gameplayTags, count);
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public void RemoveLooseGameplayTags(GameplayTagContainer gameplayTags, int count = 1)
        {
            UpdateTagMap(gameplayTags, -count);
        }

        [MethodImpl((MethodImplOptions)256)]
        internal void UpdateTagMap(GameplayTag gameplayTag, int count)
        {
            if (gameplayTagCountContainer.UpdateTagCount(gameplayTag, count))
            {
                OnTagUpdate(gameplayTag, count > 0);
            }
        }
        
        [MethodImpl((MethodImplOptions)256)]
        private void SetTagMap(GameplayTag gameplayTag, int count)
        {
            if (gameplayTagCountContainer.SetTagCount(gameplayTag, count))
            {
                OnTagUpdate(gameplayTag, count > 0);
            }
        }
        
        internal void UpdateTagMap(GameplayTagContainer gameplayTags, int count)
        {
            if (gameplayTags.IsEmpty)
            {
                return;
            }
            
            if (count > 0)
            {
                foreach (var gameplayTag in gameplayTags)
                {
                    if (gameplayTagCountContainer.UpdateTagCount(gameplayTag, count))
                    {
                        OnTagUpdate(gameplayTag, true);
                    }
                }
            }
            else if (count < 0)
            {
                var removedTags = ListPool<GameplayTag>.Get(gameplayTags.Count);
                var deferredChangeEventCaches = ListPool<GameplayTagCountContainer.DeferredChangeEvent>.Get(8);

                foreach (var gameplayTag in gameplayTags)
                {
                    if (gameplayTagCountContainer.UpdateTagMapDeferredParentRemoval_Internal(gameplayTag, count, deferredChangeEventCaches))
                    {
                        removedTags.Add(gameplayTag);
                    }
                }

                if (removedTags.Count > 0)
                {
                    gameplayTagCountContainer.FillParentTags();
                }
            
                foreach (var deferredChangeEvent in deferredChangeEventCaches)
                {
                    deferredChangeEvent.Execute();
                }

                ListPool<GameplayTagCountContainer.DeferredChangeEvent>.Release(deferredChangeEventCaches);

                foreach (var gameplayTag in removedTags)
                {
                    OnTagUpdate(gameplayTag, false);
                }
                
                ListPool<GameplayTag>.Release(removedTags);
            }
        }
        
        protected virtual void OnTagUpdate(GameplayTag gameplayTag, bool exist)
        {
            
        }

        private void OnGameplayEffectAppliedToSelf(AbilitySystemComponent source, GameplayEffectSpec spec, ActiveGameplayEffectHandle handle)
        {
            
        }

        private void OnGameplayEffectAppliedToTarget(AbilitySystemComponent target, GameplayEffectSpec spec, ActiveGameplayEffectHandle handle)
        {
            
        }

        public void ApplyAbilityBlockTags(GameplayTagContainer blockTags, bool enableBlockTags)
        {
            if (enableBlockTags)
            {
                BlockAbilitiesWithTags(blockTags);
            }
            else
            {
                UnBlockAbilitesWithTags(blockTags);
            }
        }

        public void ApplyAbilityCancelTags(GameplayAbility ability, GameplayTagContainer cancelTags)
        {
            CancelAbilities(cancelTags, GameplayTagContainer.Empty, ability);
        }

        private void BlockAbilitiesWithTags(GameplayTagContainer gameplayTags)
        {
            blockAbilityTags.UpdateTagCount(gameplayTags, 1);
        }

        private void UnBlockAbilitesWithTags(GameplayTagContainer gameplayTags)
        {
            blockAbilityTags.UpdateTagCount(gameplayTags, -1);
        }

        public bool AreAbilityTagsBlocked(GameplayTagContainer gamplayTags)
        {
            return gamplayTags.HasAny(blockAbilityTags.GetExplicitGameplayTags());
        }
        
        private static GameplayAbility CreateNewInstanceOfAbility(GameplayAbilitySpec spec, GameplayAbility ability)
        {
            var instance = GameplayAbility.CreateInstance(ability);
            spec.AddAbilityInstance(instance);

            return instance;
        }

        public GameplayAbilitySpec FindAbilitySpecFromHandle(GameplayAbilitySpecHandle handle)
        {
            if (handle.isValid)
            {
                foreach (var spec in activatableAbilities)
                {
                    if (spec.handle == handle)
                    {
                        return spec;
                    }
                }
            }

            return null;
        }

#if UNITY_EDITOR
        public IReadOnlyList<GameplayAbilitySpec> GetActivatableAbilities()
        {
            return activatableAbilities;
        }

        public ActiveGameplayEffectsContainer GetActiveGameplayEffects()
        {
            return activeGameplayEffects;
        }

        public GameplayTagCountContainer GetGetOwnedGameplayTagCountContainer()
        {
            return gameplayTagCountContainer;
        }

        public GameplayTagCountContainer GetBlockAbilityTags()
        {
            return blockAbilityTags;
        }
#endif

        //[MethodImpl((MethodImplOptions)256)]
        public void OnLocked()
        {
            
        }

        //[MethodImpl((MethodImplOptions)256)]
        public void OnUnlocked()
        {
            var count = abilityPendingAdds.Count;
            if (count > 0)
            {
                var specs = ListPool<GameplayAbilitySpec>.Get(count);
                specs.AddRange(abilityPendingAdds);
                abilityPendingAdds.Clear();

                for (var i = 0; i < count; i++)
                {
                    var spec = specs[i];
                    if (spec.activateOnce)
                    {
                        GiveAbilityAndActivateOnce(spec);
                    }
                    else
                    {
                        GiveAbility(spec);
                    }
                }

                ListPool<GameplayAbilitySpec>.Release(specs);
            }

            count = abilityPendingRemoves.Count;
            if (count > 0)
            {
                var handles = ListPool<GameplayAbilitySpecHandle>.Get(count);
                handles.AddRange(abilityPendingRemoves);
                abilityPendingRemoves.Clear();

                for (var i = 0; i < count; i++)
                {
                    ClearAbility(handles[i]);
                }

                ListPool<GameplayAbilitySpecHandle>.Release(handles);
            }
        }

        private void OnDestroy()
        {
            activeGameplayEffects.Unreigster();
            foreach (var attributeSet in attributeSets)
            {
                attributeSet.Unregister();
            }
            
            attributeSets.Clear();
        }
    }

    public struct GameplayEventData
    {
        public GameplayTag eventTag;
        public Actor instigator;
        public Actor target;

        public GameplayTagContainer instigatorTags;
        public GameplayTagContainer targetTags;

        public float eventMagnitude;

        public object optionalObject;
    }
}