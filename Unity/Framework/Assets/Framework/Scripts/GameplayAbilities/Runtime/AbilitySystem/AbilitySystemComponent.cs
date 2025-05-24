using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Framework.Extension;
using Framework.Gameplay;
using Framework.GameplayTags;
using Framework.Pool;
using UnityEngine;

namespace Framework.GameplayAbilities
{
    public class AbilitySystemComponent : MonoBehaviour, IEnumerable<GameplayAbilitySpec>, IScopeLockable
    {
        protected readonly List<GameplayAbilitySpec> activatableAbilities = new List<GameplayAbilitySpec>();
        protected readonly ActiveGameplayEffectsContainer activeGameplayEffects = new ActiveGameplayEffectsContainer();
        protected readonly List<AttributeSet> attributeSets = new List<AttributeSet>(4);
        protected GameplayAbilityActorInfo abilityActorInfo;

        private GameplayTagCountContainer gameplayTagCountContainer = new GameplayTagCountContainer();
        private GameplayTagCountContainer blockAbilityTags = new GameplayTagCountContainer();

        public int scopeLockCount { get; set; }
        private int pendingRemoves;
        private readonly List<GameplayAbilitySpec> abilityPendingAdds = new List<GameplayAbilitySpec>();

        /** Abilities that are triggered from a gameplay event */
        private readonly Dictionary<GameplayTag, List<GameplayAbilitySpecHandle>> gameplayEventTriggeredAbilities = new Dictionary<GameplayTag, List<GameplayAbilitySpecHandle>>(GameplayTag.comparer);

        /** Abilities that are triggered from a tag being added to the owner */
        private readonly Dictionary<GameplayTag, List<GameplayAbilitySpecHandle>> ownedTagTriggeredAbilities = new Dictionary<GameplayTag, List<GameplayAbilitySpecHandle>>(GameplayTag.comparer);

        private readonly Dictionary<GameplayTag, GameplayEventDelegate> gameplayEventExplicitEvents = new Dictionary<GameplayTag, GameplayEventDelegate>(GameplayTag.comparer);
        private readonly Dictionary<GameplayTagContainer, GameplayEventTagDelegate> gameplayEventTagContainerEvents = new Dictionary<GameplayTagContainer, GameplayEventTagDelegate>(GameplayTagContainer.comparer);

        private readonly List<GameplayAbilityTargetActor> spawnedTargetActors = new List<GameplayAbilityTargetActor>();
        /** Suppress all ability granting through GEs on this component */
        private bool suppressGrantAbility;
        
        /** Suppress all GameplayCues on this component */
        private bool suppressGameplayCues;
        
        private event GameplayAbilityGenericDelegate onGameplayAbilityEndedEvent;
        private event GameplayAbilityEndedWithDataDelegate onGameplayAbilityEndedWithDataEvent;
        private event GameplayAbilityGenericDelegate onGameplayAbilityCommittedEvent;
        private event GameplayAbilityGenericDelegate onGameplayAbilityActivatedEvent;
        private event GameplayAbilityFailedDelegate onGameplayAbilityFailedEvent;
        private event GameplayEffectImmunityBlockDelegate onGameplayEffectImmunityBlockEvent;
        private event ActiveGameplayEffectAddedOrRemovedDelegate onActiveGameplayEffectAddedEvent;
        private event ActiveGameplayEffectAddedOrRemovedDelegate onActiveGameplayEffectRemovedEvent;
        private event ActiveGameplayEffectStackCountChangedDelegate onActiveGameplayEffectStackCountChangedEvent;
        private event ActiveGameplayEffectTimeChangedDelegate onActiveGameplayEffectTimeChangedEvent;
        private event ActiveGameplayEffectInhibitionChangedDelegate onActiveGameplayEffectInhibitionChangedEvent;
        
        private event GameplayEffectAppliedDelegate onGameplayEffectAppliedToSelfEvent;

        /** Called on server whenever a GE is applied to someone else. This includes instant and duration based GEs. */
        private event GameplayEffectAppliedDelegate onGameplayEffectAppliedToTargetEvent;

        /** Called on server whenever a periodic GE executes on self */
        private event GameplayEffectAppliedDelegate onPeriodicGameplayEffectExecuteOnSelfEvent;

        /** Called on server whenever a periodic GE executes on target */
        private event GameplayEffectAppliedDelegate onPeriodicGameplayEffectExecuteOnTargetEvent;

        protected AbilitySystemComponent()
        {
            gameplayTagCountContainer.Init();
            blockAbilityTags.Init();
            activeGameplayEffects.RegisterWithOwner(this);            
        }

        public void InitAbilityActorInfo(Actor ownerActor, Actor avatarActor)
        {
            abilityActorInfo = AbilitySystemGlobals.Get().AllocGameplayAbilityActorInfo();
            abilityActorInfo.InitFromActor(ownerActor, avatarActor, this);
        }

        public void Tick(float deltaTime)
        {
            activeGameplayEffects.Tick(deltaTime);
        }

        public void AddAttributeSet<T>() where T : AttributeSet, new()
        {
            var attributeSet = new T();
            AddAttributeSet(attributeSet);
        }

        public void AddAttributeSet(AttributeSet attributeSet)
        {
            attributeSet.RegisterWithOwner(this);
            attributeSets.Add(attributeSet);
        }

        public void SetAttributeBaseValue(in GameplayAttribute attribute, float value)
        {
            activeGameplayEffects.SetAttributeBaseValue(in attribute, value);
        }

        public float GetAttributeBaseValue(in GameplayAttribute attribute)
        {
            float value;
            var attributeSet = GetAttributeSet(in attribute);
            if (attributeSet == null)
            {
                value = 0;
                if (AbilitySystemLog.IsWarningAllowed())
                {
                    AbilitySystemLog.Warning("Unable to get attribute set for attribute {0}", attribute.GetName());
                }
            }
            else
            {
                value = attributeSet.GetAttributeBaseValue(in attribute);
            }
            
            return value;
        }
        
        public float GetAttributeValue(in GameplayAttribute attribute)
        {
            var attributeSet = GetAttributeSet(in attribute);
            if (attributeSet != null)
            {
                return attributeSet.GetAttributeValue(in attribute);
            }

            return 0;
        }
        
        public float GetFilteredAttributeValue(in GameplayAttribute attribute, GameplayTagContainer sourceTags, GameplayTagContainer targetTags, List<ActiveGameplayEffectHandle> handlesToIgnore)
        {
            float attributeValue;
            if (sourceTags.IsEmpty && (handlesToIgnore == null || handlesToIgnore.Count == 0))
            {
                // No qualifiers so we can just read this attribute normally
                attributeValue = GetAttributeValue(in attribute);
            }
            else
            {
                var captureDefinition = new GameplayEffectAttributeCaptureDefinition(in attribute, GameplayEffectAttributeCaptureSource.Source, false);
                var captureSpec = new GameplayEffectAttributeCaptureSpec(in captureDefinition);

                CaptureAttributeForGameplayEffect(ref captureSpec);

                var gameplayTags = GameplayTagContainerPool.Get();
                GetOwnedGameplayTags(ref gameplayTags);
                gameplayTags.AddTags(sourceTags);
                
                var parameters = new AggregatorEvaluateParameters(gameplayTags, targetTags, GameplayTagContainer.Empty, GameplayTagContainer.Empty, handlesToIgnore);

                if (!captureSpec.AttemptCalculateAttributeMagnitude(parameters, out attributeValue))
                {
                    if (AbilitySystemLog.IsWarningAllowed())
                    {
                        AbilitySystemLog.Warning("Failed to calculate Attribute {0}. On: {1}", attribute.GetName(), name);
                    }
                }

                GameplayTagContainerPool.Release(gameplayTags);
            }

            return attributeValue;
        }
        
        public AttributeSet GetAttributeSet(in GameplayAttribute attribute)
        {
            if (attribute.IsValid())
            {
                var attributeSetClass = attribute.GetAttributeSetClass();
                foreach (var attributeSet in attributeSets)
                {
                    if (attributeSet.IsAttributeSetClass(attributeSetClass))
                    {
                        return attributeSet;
                    }
                }
            }
            
            return null;
        }

        public T GetAttributeSet<T>() where T : AttributeSet
        {
            var type = typeof(T);
            foreach (var attributeSet in attributeSets)
            {
                if (attributeSet.IsAttributeSetClass(type))
                {
                    return attributeSet as T;
                }
            }
            return null;
        }

        public bool HasAttributeSet(in GameplayAttribute attribute)
        {
            if (attribute.IsValid())
            {
                var attributeSetClass = attribute.GetAttributeSetClass();
                foreach (var attributeSet in attributeSets)
                {
                    if (attributeSet.IsAttributeSetClass(attributeSetClass))
                    {
                        return true;
                    }
                }
            }

            return false;
        }
        
        public IReadOnlyList<AttributeSet> GetAttributeSets()
        {
            return attributeSets;
        }

        [MethodImpl((MethodImplOptions)256)]
        public void OnAttributeAggregatorDirty(Aggregator aggregator, in GameplayAttribute attribute, bool fromRecursiveCall)
        {
            activeGameplayEffects.OnAttributeAggregatorDirty(aggregator, attribute, fromRecursiveCall);
        }
        
        public void AddSpawnedTargetActor(GameplayAbilityTargetActor targetActor)
        {
            spawnedTargetActors.Add(targetActor);
        }

        public void RemoveSpawnedTargetActor(GameplayAbilityTargetActor targetActor)
        {
            spawnedTargetActors.Remove(targetActor);
        }

        public virtual void TargetConfirm()
        {
            var targetActors = ListPool<GameplayAbilityTargetActor>.Get();
            targetActors.AddRange(spawnedTargetActors);
            spawnedTargetActors.Clear();

            foreach (var targetActor in targetActors)
            {
                if (targetActor == null)
                {
                    continue;
                }
                
                if (targetActor.IsConfirmTargetingAllowed())
                {
                    targetActor.ConfirmTargeting(false);
                    if (!targetActor.destroyOnConfirmation)
                    {
                        spawnedTargetActors.Add(targetActor);
                    }
                }
                else
                {
                    spawnedTargetActors.Add(targetActor);
                }
            }
            
            ListPool<GameplayAbilityTargetActor>.Release(targetActors);
        }

        public virtual void TargetCancel()
        {
            var targetActors = ListPool<GameplayAbilityTargetActor>.Get();
            targetActors.AddRange(spawnedTargetActors);
            spawnedTargetActors.Clear();
            
            foreach (var targetActor in targetActors)
            {
                if (targetActor != null)
                {
                    targetActor.CancelTargeting();
                }
            }
            
            ListPool<GameplayAbilityTargetActor>.Release(targetActors);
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
            // if (spec.ability.instancingPolicy == GameplayAbilityInstancingPolicy.InstancedPerActor)
            // {
            //     CreateNewInstanceOfAbility(spec, spec.ability);
            // }
            
            OnGiveAbility(spec);

            if (AbilitySystemLog.IsDebugAllowed())
            {
                AbilitySystemLog.Debug("GiveAbility {0}", spec.ability.name);
            }
            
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
                if (AbilitySystemLog.IsErrorAllowed())
                {
                    AbilitySystemLog.Error("GiveAbilityAndActivateOnce called on ability {0} that is non instanced, not allowed!", spec.ability.name);
                }
                
                return GameplayAbilitySpecHandle.empty;
            }

            spec.activateOnce = true;
            var handle = GiveAbility(spec);

            var foundSpec = FindAbilitySpecFromHandle(handle);
            if (foundSpec != null)
            {
                foundSpec.removeAfterActivation = true;
                if (!TryActivateAbilityInternal(handle, GameplayEventData.empty))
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
                //ability = spec.GetPrimaryInstance();
                //if (ability == null)
                //{
                    ability = CreateNewInstanceOfAbility(spec, specAbility);
                //}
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
                        specHandles = ListPool<GameplayAbilitySpecHandle>.Get();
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

        public void GetAllAbilities(List<GameplayAbilitySpecHandle> outAbilityHandles)
        {
            if (outAbilityHandles == null)
            {
                return;
            }

            foreach (var abilitySpec in this)
            {
                outAbilityHandles.Add(abilitySpec.handle);
            }
        }
        
        public void GetAllAbilities(List<GameplayAbilitySpec> outAbilities)
        {
            if (outAbilities == null)
            {
                return;
            }

            foreach (var abilitySpec in this)
            {
                outAbilities.Add(abilitySpec);
            }
        }
        
        public void FindAllAbilitiesWithTag(List<GameplayAbilitySpecHandle> outAbilityHandles, GameplayTag gameplayTag, bool exactMatch = true, bool matchDynamicTags = true)
        {
            if (outAbilityHandles == null)
            {
                return;
            }
            
            foreach (var abilitySpec in this)
            {
                if (exactMatch)
                {
                    if (abilitySpec.ability.abilityTags.HasTagExact(gameplayTag) || matchDynamicTags && abilitySpec.dynamicAbilityTags.HasTagExact(gameplayTag))
                    {
                        outAbilityHandles.Add(abilitySpec.handle);
                    }
                }
                else
                {
                    if (abilitySpec.ability.abilityTags.HasTag(gameplayTag) || matchDynamicTags && abilitySpec.dynamicAbilityTags.HasTag(gameplayTag))
                    {
                        outAbilityHandles.Add(abilitySpec.handle);
                    }
                }
            }
        }
        
        public void FindAllAbilitiesWithTag(List<GameplayAbilitySpec> outAbilities, GameplayTag gameplayTag, bool exactMatch = true, bool matchDynamicTags = true)
        {
            if (outAbilities == null)
            {
                return;
            }
            
            foreach (var abilitySpec in this)
            {
                if (exactMatch)
                {
                    if (abilitySpec.ability.abilityTags.HasTagExact(gameplayTag) || matchDynamicTags && abilitySpec.dynamicAbilityTags.HasTagExact(gameplayTag))
                    {
                        outAbilities.Add(abilitySpec);
                    }
                }
                else
                {
                    if (abilitySpec.ability.abilityTags.HasTag(gameplayTag) || matchDynamicTags && abilitySpec.dynamicAbilityTags.HasTag(gameplayTag))
                    {
                        outAbilities.Add(abilitySpec);
                    }
                }
            }
        }

        public void FindAllAbilitiesWithTags(List<GameplayAbilitySpecHandle> outAbilityHandles, GameplayTagContainer gameplayTags, bool exactMatch = true, bool matchDynamicTags = true)
        {
            if (outAbilityHandles == null)
            {
                return;
            }
            
            foreach (var abilitySpec in this)
            {
                if (exactMatch)
                {
                    if (abilitySpec.ability.abilityTags.HasAll(gameplayTags) || matchDynamicTags && abilitySpec.dynamicAbilityTags.HasAll(gameplayTags))
                    {
                        outAbilityHandles.Add(abilitySpec.handle);
                    }
                }
                else
                {
                    if (abilitySpec.ability.abilityTags.HasAny(gameplayTags) || matchDynamicTags && abilitySpec.dynamicAbilityTags.HasAny(gameplayTags))
                    {
                        outAbilityHandles.Add(abilitySpec.handle);
                    }
                }
            }
        }
        
        public void FindAllAbilitiesWithTags(List<GameplayAbilitySpec> outAbilities, GameplayTagContainer gameplayTags, bool exactMatch = true, bool matchDynamicTags = true)
        {
            if (outAbilities == null)
            {
                return;
            }
            
            foreach (var abilitySpec in this)
            {
                if (exactMatch)
                {
                    if (abilitySpec.ability.abilityTags.HasAll(gameplayTags) || matchDynamicTags && abilitySpec.dynamicAbilityTags.HasAll(gameplayTags))
                    {
                        outAbilities.Add(abilitySpec);
                    }
                }
                else
                {
                    if (abilitySpec.ability.abilityTags.HasAny(gameplayTags) || matchDynamicTags && abilitySpec.dynamicAbilityTags.HasAny(gameplayTags))
                    {
                        outAbilities.Add(abilitySpec);
                    }
                }
            }
        }

        public void FindAllAbilitiesMatchingQuery(List<GameplayAbilitySpecHandle> outAbilityHandles, GameplayTagQuery query, bool matchDynamicTags = true)
        {
            if (outAbilityHandles == null)
            {
                return;
            }
            
            foreach (var abilitySpec in this)
            {
                if (abilitySpec.ability.abilityTags.MatchesQuery(query) || matchDynamicTags && abilitySpec.dynamicAbilityTags.MatchesQuery(query))
                {
                    outAbilityHandles.Add(abilitySpec.handle);
                }
            }
        }

        private void MonitoredTagChanged(GameplayTag gameplayTag, int count)
        {
            if (!ownedTagTriggeredAbilities.TryGetValue(gameplayTag, out var specHandles))
            {
                return;
            }

            var handlesCount = specHandles.Count;
            if (handlesCount <= 0)
            {
                return;
            }

            using var locker = new ScopeLocker(this);

            var handles = ListPool<GameplayAbilitySpecHandle>.Get();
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
                            if (count > 0 /*&& abilityTrigger.triggerSource == GameplayAbilityTriggerSource.OwnedTagAdded*/)
                            {
                                var eventData = new GameplayEventData(eventTag, abilityActorInfo.ownerActor, abilityActorInfo.ownerActor, GameplayTagContainer.Empty, GameplayTagContainer.Empty, count);
                                TryActivateAbilityInternal(spec.handle, in eventData);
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

        public void GetActivatableGameplayAbilitySpecsByAllMatchingTags(GameplayTagContainer gameplayTags, List<GameplayAbilitySpec> matchingGameplayAbilities, bool onlyAbilitiesThatSatisfyTagRequirements = false)
        {
            if (gameplayTags.IsEmpty || matchingGameplayAbilities == null)
            {
                return;
            }

            foreach (var spec in this)
            {
                if (spec.ability != null && spec.ability.abilityTags.HasAll(gameplayTags))
                {
                    if (!onlyAbilitiesThatSatisfyTagRequirements || spec.ability.DoesAbilitySatisfyTagRequirements(this))
                    {
                        matchingGameplayAbilities.Add(spec);
                    }
                }
            }
        }
        
        public bool TryActivateAbilities(GameplayTag gameplayTag)
        {
            if (!gameplayTag.IsValid)
            {
                return false;
            }
            
            var gameplayTags = GameplayTagContainerPool.Get();
            gameplayTags.AddTag(gameplayTag);
            
            var abilitiesToActivate = ListPool<GameplayAbilitySpec>.Get();
            GetActivatableGameplayAbilitySpecsByAllMatchingTags(gameplayTags, abilitiesToActivate);

            var success = false;
            foreach (var abilitySpec in abilitiesToActivate)
            {
                success |= TryActivateAbility(abilitySpec.handle);
            }

            ListPool<GameplayAbilitySpec>.Release(abilitiesToActivate);
            GameplayTagContainerPool.Release(gameplayTags);
            return success;
        }

        public bool TryActivateAbilities(GameplayTagContainer gameplayTags)
        {
            var abilitiesToActivate = ListPool<GameplayAbilitySpec>.Get();
            GetActivatableGameplayAbilitySpecsByAllMatchingTags(gameplayTags, abilitiesToActivate);

            var success = false;
            foreach (var abilitySpec in abilitiesToActivate)
            {
                success |= TryActivateAbility(abilitySpec.handle);
            }

            ListPool<GameplayAbilitySpec>.Release(abilitiesToActivate);
            return success;
        }
        
        public bool TryActivateAbility(GameplayAbility abilityToActive)
        {
            foreach (var abilitySpec in this)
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

            return TryActivateAbilityInternal(handle, GameplayEventData.empty, false);
        }

        private bool TryActivateAbilityInternal(GameplayAbilitySpecHandle handle, in GameplayEventData eventData, bool needCheck = true)
        {
            if (needCheck && !CheckActivateAbility(handle))
            {
                return false;
            }
            
            var spec = FindAbilitySpecFromHandle(handle);
            if (spec == null)
            {
                if (AbilitySystemLog.IsWarningAllowed())
                {
                    AbilitySystemLog.Warning("TryActivateAbility called with invalid Handle:{0}", handle);
                }
                
                return false;
            }
            
            var ability = spec.ability;
            var instance = spec.GetPrimaryInstance();

            {
                using var tags = GameplayTagContainerPool.Get();
                GameplayTagContainer? failureTags = tags;
                
                var canActivateAbilitySource = instance;
                if (canActivateAbilitySource == null)
                {
                    canActivateAbilitySource = ability;
                }

                GameplayTagContainer? sourceTags = null;
                GameplayTagContainer? targetTas = null;
                
                if (eventData.eventTag.IsValid)
                {
                    sourceTags = eventData.instigatorTags;
                    targetTas = eventData.targetTags;
                }

                var canActivate = canActivateAbilitySource.CanActivateAbility(handle, abilityActorInfo, sourceTags, targetTas, ref failureTags);
                if (!canActivate)
                {
                    NotifyAbilityFailed(handle, canActivateAbilitySource, failureTags.GetValueOrDefault());
                    return false;
                }
            }

            if (ability.instancingPolicy == GameplayAbilityInstancingPolicy.InstancedPerActor)
            {
                if (instance == null)
                {
                    if (AbilitySystemLog.IsWarningAllowed())
                    {
                        AbilitySystemLog.Warning("TryActivateAbilityInternal called but instanced ability is missing! Ability: {0}", ability.name);
                    }
                    
                    return false;
                }

                if (spec.IsActive())
                {
                    if (ability.retriggerInstancedAbility)
                    {
                        instance.EndAbility(handle, abilityActorInfo);
                    }
                    else
                    {
                        if (AbilitySystemLog.IsDebugAllowed())
                        {
                            AbilitySystemLog.Debug("Can't activate instanced per actor ability {0} when their is already a currently active instance for this actor.", ability.name);
                        }
                        
                        return false;
                    }
                }
            }

            spec.activeCount += 1;

            if (ability.instancingPolicy == GameplayAbilityInstancingPolicy.InstancedPerExecution)
            {
                instance = CreateNewInstanceOfAbility(spec, ability);
                instance.CallActivateAbility(handle, abilityActorInfo, in eventData);
            }
            else if (instance != null)
            {
                instance.CallActivateAbility(handle, abilityActorInfo, in eventData);
            }
            else
            {
                ability.CallActivateAbility(handle, abilityActorInfo, in eventData);
            }
            
            return true;
        }

        private bool CheckActivateAbility(GameplayAbilitySpecHandle handle, bool checkRemove = false)
        {
            var spec = FindAbilitySpecFromHandle(handle);
            if (spec == null)
            {
                if (AbilitySystemLog.IsWarningAllowed())
                {
                    AbilitySystemLog.Warning("TryActivateAbility called with invalid Handle:{0}", handle);
                }
                
                return false;
            }

            var ability = spec.ability;
            if (ability == null)
            {
                if (AbilitySystemLog.IsWarningAllowed())
                {
                    AbilitySystemLog.Warning("TryActivateAbility called with invalid Ability");
                }
                
                return false;
            }

            if (abilityActorInfo.ownerActor == null || abilityActorInfo.avatarActor == null)
            {
                return false;
            }

            if (checkRemove && (spec.isPendingRemove || spec.removeAfterActivation))
            {
                return false;
            }
            
            return true;
        }

        public void CancelAllAbilities(GameplayAbility ignore = null)
        {
            using var locker = new ScopeLocker(this);

            foreach (var spec in this)
            {
                CancelAbility(spec, ignore);
            }
        }

        public void CancelAbility(GameplayAbility ability)
        {
            using var locker = new ScopeLocker(this);

            foreach (var spec in this)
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

            foreach (var spec in this)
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

            foreach (var spec in this)
            {
                var withTagPass = spec.ability.abilityTags.HasAny(withTags);
                var withoutTagPass = !spec.ability.abilityTags.HasAny(withoutTags);
                if (withTagPass && withoutTagPass)
                {
                    CancelAbility(spec, ignore);
                }
            }
        }
        
        public void CancelAbility(GameplayAbilitySpec spec, GameplayAbility ignore = null)
        {
            if (!spec.IsActive())
            {
                return;
            }
            
            if (spec.ability.instancingPolicy == GameplayAbilityInstancingPolicy.NonInstanced)
            {
                spec.ability.CancelAbility(spec.handle, abilityActorInfo);
            }
            else
            {
                var count = spec.GetAbilityInstanceCount();
                if (count > 0)
                {
                    var instances = ListPool<GameplayAbility>.Get();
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

        public void ClearAllAbilities()
        {
            if (scopeLockCount != 0)
            {
                if (AbilitySystemLog.IsErrorAllowed())
                {
                    AbilitySystemLog.Error("should never be calling this from a scoped lock situation");
                }
                
                return;
            }

            using var locker = new ScopeLocker(this);

            foreach (var spec in this)
            {
                OnRemoveAbility(spec);
            }

            activatableAbilities.Clear();
            abilityPendingAdds.Clear();
            pendingRemoves = 0;
            CheckForClearedAbilities();
        }
        
        public void ClearAbility(GameplayAbilitySpecHandle handle)
        {
            var isLocked = this.IsLocked();
            using var locker = new ScopeLocker(this);
            
            for (var i = 0; i < abilityPendingAdds.Count; i++)
            {
                if (abilityPendingAdds[i].handle == handle)
                {
                    abilityPendingAdds.RemoveAtSwap(i);
                    return;
                }
            }

            for (var i = 0; i < activatableAbilities.Count; i++)
            {
                var spec = activatableAbilities[i];
                if (spec.handle == handle)
                {
                    if (spec.isPendingRemove)
                    {
                        return;
                    }

                    OnRemoveAbility(spec);
                    if (isLocked)
                    {
                        pendingRemoves += 1;
                    }
                    else
                    {
                        activatableAbilities.RemoveAtSwap(i);
                    }

                    CheckForClearedAbilities();
                    return;

                    // if (scopeLockCount > 0)
                    // {
                    //     if (!spec.pendingRemove)
                    //     {
                    //         spec.pendingRemove = true;
                    //         abilityPendingRemoves.Add(handle);
                    //         pendingRemoves += 1;
                    //     }
                    // }
                    // else
                    // {
                    //     {
                    //         using var locker = new ScopeLocker(this);
                    //
                    //         OnRemoveAbility(spec);
                    //         activatableAbilities.RemoveAt(i);
                    //         i -= 1;
                    //     }
                    //
                    //     CheckForClearedAbilities();
                    // }
                }
            }
        }

        private void CheckForClearedAbilities()
        {
            var removeTags = ListPool<GameplayTag>.Get();
            foreach (var kv in gameplayEventTriggeredAbilities)
            {
                var triggered = kv.Value;
                for (var i = 0; i < triggered.Count; i++)
                {
                    var spec = FindAbilitySpecFromHandle(triggered[i]);
                    if (spec == null)
                    {
                        triggered.RemoveAtSwap(i);
                        i -= 1;
                    }
                }
                
                if (triggered.Count == 0)
                {
                    removeTags.Add(kv.Key);
                }
            }

            foreach (var gameplayTag in removeTags)
            {
                ListPool<GameplayAbilitySpecHandle>.Release(gameplayEventTriggeredAbilities[gameplayTag]);
                gameplayEventTriggeredAbilities.Remove(gameplayTag);
            }

            removeTags.Clear();
            
            foreach (var kv in ownedTagTriggeredAbilities)
            {
                var triggered = kv.Value;
                for (var i = 0; i < triggered.Count; i++)
                {
                    var spec = FindAbilitySpecFromHandle(triggered[i]);
                    if (spec == null)
                    {
                        triggered.RemoveAtSwap(i);
                        i -= 1;
                    }
                }
                
                if (triggered.Count == 0)
                {
                    removeTags.Add(kv.Key);
                }
            }
            
            foreach (var gameplayTag in removeTags)
            {
                ListPool<GameplayAbilitySpecHandle>.Release(ownedTagTriggeredAbilities[gameplayTag]);
                ownedTagTriggeredAbilities.Remove(gameplayTag);
                
                UnregisterGameplayTagEvent(gameplayTag, GameplayTagEventType.NewOrRemoved, MonitoredTagChanged);
            }

            ListPool<GameplayTag>.Release(removeTags);

            foreach (var activeEffect in activeGameplayEffects)
            {
                var spec = activeEffect.spec;
                if (!spec.HasGrantedAbilities())
                {
                    continue;
                }

                var num = spec.NumGrantedAbilities();
                for (var i = 0; i < num; i++)
                {
                    var def = spec.GetGrantedAbilityUnsafe(i);
                    if (def.assignedHandle.isValid && FindAbilitySpecFromHandle(def.assignedHandle) == null)
                    {
                        def.assignedHandle = GameplayAbilitySpecHandle.empty;
                        spec.SetGrantedAbilityUnsafe(i, def);
                    }
                }
            }
        }

        private void OnRemoveAbility(GameplayAbilitySpec spec)
        {
            if (spec.ability == null || spec.isPendingRemove)
            {
                return;
            }

            spec.isPendingRemove = true;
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
                            ListPool<GameplayAbilitySpecHandle>.Release(specHandles);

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
                    if (AbilitySystemLog.IsWarningAllowed())
                    {
                        AbilitySystemLog.Warning("Remove non instanced ability {0} while spec is active", spec.ability.name);
                    }
                    
                    spec.ability.EndAbility(spec.handle, abilityActorInfo);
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
                        primaryInstance.EndAbilityInstance();
                    }
                    
                    primaryInstance.OnRemoveAbility(abilityActorInfo, spec);
                    AbilitySystemGlobals.Get().DestroyGameplayAbilityInstance(primaryInstance);
                }

                spec.ClearAbilityInstances();
            }
            else if (spec.ability.instancingPolicy == GameplayAbilityInstancingPolicy.InstancedPerExecution)
            {
                var count = spec.GetAbilityInstanceCount();
                if (count > 0)
                {
                    var instances = ListPool<GameplayAbility>.Get();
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
                            AbilitySystemGlobals.Get().DestroyGameplayAbilityInstance(instance);
                        }
                    }

                    ListPool<GameplayAbility>.Release(instances);
                }

                spec.ability.OnRemoveAbility(abilityActorInfo, spec);
                spec.ClearAbilityInstances();
            }
        }

        public int HandleGameplayEvent(in GameplayEventData payload)
        {
            using var locker = new ScopeLocker(this);

            var triggeredCount = 0;

            var eventTag = payload.eventTag;
            var currTag = eventTag;
            while (currTag.IsValid)
            {
                if (gameplayEventTriggeredAbilities.TryGetValue(currTag, out var handles))
                {
                    var count = handles.Count;
                    if (count > 0)
                    {
                        var specHandles = ListPool<GameplayAbilitySpecHandle>.Get();
                        specHandles.AddRange(handles);
                        foreach (var handle in specHandles)
                        {
                            if (TriggerAbilityFromGameplayEvent(handle, in payload))
                            {
                                triggeredCount += 1;
                            }
                        }

                        ListPool<GameplayAbilitySpecHandle>.Release(specHandles);
                    }
                }
                
                currTag = currTag.RequestDirectParent();
            }

            if (gameplayEventExplicitEvents.TryGetValue(eventTag, out var explicitEvent))
            {
                if (explicitEvent != null)
                {
                    explicitEvent.Invoke(in payload);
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
                    del.Invoke(in payload);
                }

                ListPool<GameplayEventTagDelegate>.Release(delegates);
            }
            
            return triggeredCount;
        }

        private bool TriggerAbilityFromGameplayEvent(GameplayAbilitySpecHandle handle, in GameplayEventData payload)
        {
            var spec = FindAbilitySpecFromHandle(handle);
            if (spec == null)
            {
                if (AbilitySystemLog.IsErrorAllowed())
                {
                    AbilitySystemLog.Error("Failed to find gameplay ability spec, eventTag: {0}", payload.eventTag.ToString());
                }
                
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

            if (!TryActivateAbilityInternal(handle, payload))
            {
                return false;
            }

            return true;
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public void OnMagnitudeDependencyChange(ActiveGameplayEffectHandle handle, Aggregator aggregator)
        {
            activeGameplayEffects.OnMagnitudeDependencyChange(handle, aggregator);
        }

        [MethodImpl((MethodImplOptions)256)]
        public void ApplyModToAttribute(in GameplayAttribute attribute, GameplayModOp modOp, float magnitude)
        {
            activeGameplayEffects.ApplyModToAttribute(attribute, modOp, magnitude);
        }
        
        public void CaptureAttributeForGameplayEffect(ref GameplayEffectAttributeCaptureSpec spec)
        {
            var attribute = spec.backingDefinition.attributeToCapture;
            if (attribute.IsValid() && HasAttributeSet(attribute))
            {
                activeGameplayEffects.CaptureAttributeForGameplayEffect(ref spec);
            }
        }

        public GameplayEffectSpecHandle MakeOutgoingSpec(GameplayEffect gameplayEffect, int level, int stacks = 1)
        {
            if (gameplayEffect != null)
            {
                var context = MakeEffectContext();
                return MakeOutgoingSpecInternal(gameplayEffect, level, context, stacks);
            }

            return GameplayEffectSpecHandle.empty;
        }
        
        public GameplayEffectSpecHandle MakeOutgoingSpec(GameplayEffect gameplayEffect, int level, GameplayEffectContextHandle context, int stacks = 1)
        {
            if (gameplayEffect != null)
            {
                if (!context.IsValid())
                {
                    context = MakeEffectContext();
                }
                
                return MakeOutgoingSpecInternal(gameplayEffect, level, context, stacks);
            }
            
            return GameplayEffectSpecHandle.empty;
        }
        
        private static GameplayEffectSpecHandle MakeOutgoingSpecInternal(GameplayEffect gameplayEffect, int level, GameplayEffectContextHandle context, int stacks)
        {
            var spec = new GameplayEffectSpec();
            spec.Initialize(gameplayEffect, context, level);
            spec.SetStackCount(stacks);
            return new GameplayEffectSpecHandle(spec);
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

        public ActiveGameplayEffectHandle ApplyGameplayEffectToSelf(GameplayEffect gameplayEffect, int level, int stacks = 1)
        {
            if (gameplayEffect != null)
            {
                var spec = MakeOutgoingSpecInternal(gameplayEffect, level, MakeEffectContext(), stacks);
                return ApplyGameplayEffectSpecToSelf(spec.Get());
            }

            return ActiveGameplayEffectHandle.empty;
        }
        
        public ActiveGameplayEffectHandle ApplyGameplayEffectToSelf(GameplayEffect gameplayEffect, int level, GameplayEffectContextHandle context, int stacks = 1)
        {
            if (gameplayEffect != null)
            {
                if (!context.IsValid())
                {
                    context = MakeEffectContext();
                }
                
                var spec = MakeOutgoingSpecInternal(gameplayEffect, level, context, stacks);
                return ApplyGameplayEffectSpecToSelf(spec.Get());
            }

            return ActiveGameplayEffectHandle.empty;
        }

        public ActiveGameplayEffectHandle ApplyGameplayEffectToTarget(GameplayEffect gameplayEffect, AbilitySystemComponent target, int level, int stacks = 1)
        {
            if (gameplayEffect != null && target != null)
            {
                var spec = MakeOutgoingSpecInternal(gameplayEffect, level, MakeEffectContext(), stacks);
                return target.ApplyGameplayEffectSpecToSelf(spec.Get());
            }
            
            return ActiveGameplayEffectHandle.empty;
        }
        
        public ActiveGameplayEffectHandle ApplyGameplayEffectToTarget(GameplayEffect gameplayEffect, AbilitySystemComponent target, int level, GameplayEffectContextHandle context, int stacks = 1)
        {
            if (gameplayEffect != null && target != null)
            {
                if (!context.IsValid())
                {
                    context = MakeEffectContext();
                }
                
                var spec = MakeOutgoingSpecInternal(gameplayEffect, level, context, stacks);
                return target.ApplyGameplayEffectSpecToSelf(spec.Get());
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
                if (!modifierInfo.attribute.IsValid())
                {
                    if (AbilitySystemLog.IsWarningAllowed())
                    {
                        AbilitySystemLog.Warning("{0} has a null modifier attribute.", spec.gameplayEffect.name);
                    }
                    
                    return ActiveGameplayEffectHandle.empty;
                }
            }
            
            if (activeGameplayEffects.HasApplicationImmunityToSpec(spec, out var immunityEffect))
            {
                NotifyGameplayEffectImmunityBlock(spec, immunityEffect);
                return ActiveGameplayEffectHandle.empty;
            }

            var chanceToApply = spec.GetChanceToApplyToTarget();
            if (!AbilitySystemHelper.CanChanceApply(chanceToApply))
            {
                return ActiveGameplayEffectHandle.empty;
            }

            {
                //GetOwnedGameplayTags(ref tags);
                var ownerTags = GetOwnedGameplayTags();
                if (!spec.gameplayEffect.applicationTagRequirements.RequirementsMet(ownerTags))
                {
                    return ActiveGameplayEffectHandle.empty;
                }

                if (!spec.gameplayEffect.removalTagRequirements.IsEmpty() && spec.gameplayEffect.removalTagRequirements.RequirementsMet(ownerTags))
                {
                    return ActiveGameplayEffectHandle.empty;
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

            if (!spec.gameplayEffect.CanApply(activeGameplayEffects, spec))
            {
                return ActiveGameplayEffectHandle.empty;
            }
            
            GameplayEffectSpec appliedSpec;
            ActiveGameplayEffectHandle appliedHandle;
            if (spec.gameplayEffect.durationPolicy != GameplayEffectDurationType.Instant)
            {
                var appliedEffect = activeGameplayEffects.ApplyGameplayEffectSpec(spec, out var foundExistingStackableGE);
                if (appliedEffect == null)
                {
                    return ActiveGameplayEffectHandle.empty;
                }
                
                appliedSpec = appliedEffect.spec;
                appliedHandle = appliedEffect.handle;
                
                // if (!suppressGameplayCues && !appliedEffect.isInhibited && (!foundExistingStackableGE || !spec.gameplayEffect.suppressStackingCues))
                // {
                //     if (appliedSpec.GetStackCount() > spec.GetStackCount())
                //     {
                //     
                //     }
                //     else
                //     {
                //         InvokeGameplayCueEvent(appliedSpec, GameplayCueEvent.OnActive);
                //         InvokeGameplayCueEvent(appliedSpec, GameplayCueEvent.WhileActive);
                //     }
                // }
            }
            else
            {
                appliedHandle = ActiveGameplayEffectHandle.empty;
                appliedSpec = ReferencePool<GameplayEffectSpec>.Get();
                appliedSpec.CopyFrom(spec);
                appliedSpec.CaptureAttributeDataFromTarget(this);
            }
            
            if (spec.gameplayEffect.durationPolicy == GameplayEffectDurationType.Instant)
            {
                if (appliedSpec.gameplayEffect.ongoingTagRequirements.IsEmpty())
                {
                    ExecuteGameplayEffect(appliedSpec);
                }
                else
                {
                    if (AbilitySystemLog.IsWarningAllowed())
                    {
                        AbilitySystemLog.Warning("{0} is instant but has tag requirements. Tag requirements can only be used with gameplay effects that have a duration. This gameplay effect will be ignored.", spec.gameplayEffect.name);
                    }
                }
            }
            
            activeGameplayEffects.AttemptRemoveActiveEffectsOnEffectApplication(spec, appliedHandle);

            spec.CreateTargetEffectSpecs(ConditionalGameplayEffectCreatePolicy.Application);
            if (spec.HasTargetEffectSpecs())
            {
                if (spec.GetPeriod() > GameplayEffect.NO_PERIOD)
                {
                    if (AbilitySystemLog.IsWarningAllowed())
                    {
                        AbilitySystemLog.Warning("{0} is periodic but also applies GameplayEffects to its target. GameplayEffects will only be applied once, not every period.", spec.gameplayEffect.name);
                    }
                }

                var num = spec.NumTargetEffectSpecs();
                for (var i = 0; i < num; i++)
                {
                    var targetEffectSpec = spec.GetTargetEffectSpecUnsafe(i);
                    if (targetEffectSpec.IsValid())
                    {
                        ApplyGameplayEffectSpecToSelf(targetEffectSpec.Get());
                    }
                }
            }
            
            spec.gameplayEffect.OnApplied(activeGameplayEffects, appliedSpec);
            
            var instigatorASC = spec.GetContext().GetInstigatorAbilitySystemComponent();
            OnGameplayEffectAppliedToSelf(instigatorASC, appliedSpec, appliedHandle);

            if (instigatorASC != null)
            {
                instigatorASC.OnGameplayEffectAppliedToTarget(this, appliedSpec, appliedHandle);
            }

            if (spec.gameplayEffect.durationPolicy == GameplayEffectDurationType.Instant)
            {
                ReferencePool<GameplayEffectSpec>.Release(appliedSpec);
            }
            
            return appliedHandle;
        }

        public bool CanApplyAttributeModifies(GameplayEffect gameplayEffect, int level, GameplayEffectContextHandle context)
        {
            return activeGameplayEffects.CanApplyAttributeModifies(gameplayEffect, level, context);
        }

        public bool CanApplyAttributeModifies(GameplayEffectSpec spec)
        {
            return activeGameplayEffects.CanApplyAttributeModifies(spec);
        }
        
        public ActiveGameplayEffect GetActiveGameplayEffect(ActiveGameplayEffectHandle handle)
        {
            return activeGameplayEffects.GetActiveGameplayEffect(handle);
        }

        public void GetAllActiveGameplayEffects(List<ActiveGameplayEffectHandle> outActiveEffectHandles)
        {
            activeGameplayEffects.GetAllActiveGameplayEffects(outActiveEffectHandles);
        }
        
        public void GetAllActiveGameplayEffects(List<ActiveGameplayEffect> outActiveEffects)
        {
            activeGameplayEffects.GetAllActiveGameplayEffects(outActiveEffects);
        }
        
        public void FindAllActiveGameplayEffectsWithTag(List<ActiveGameplayEffectHandle> outActiveEffectHandles, GameplayTag gameplayTag, bool exactMatch = true, bool matchDynamicTags = true)
        {
            activeGameplayEffects.FindAllActiveGameplayEffectsWithTag(outActiveEffectHandles, gameplayTag, exactMatch, matchDynamicTags);
        }
        
        public ActiveGameplayEffectHandle FindActiveGameplayEffectWithTag(GameplayTag gameplayTag, bool exactMatch = true, bool matchDynamicTags = true)
        {
            return activeGameplayEffects.FindActiveGameplayEffectWithTag(gameplayTag, exactMatch, matchDynamicTags);
        }
        
        public void FindAllActiveGameplayEffectsWithTag(List<ActiveGameplayEffect> outActiveEffects, GameplayTag gameplayTag, bool exactMatch = true, bool matchDynamicTags = true)
        {
            activeGameplayEffects.FindAllActiveGameplayEffectsWithTag(outActiveEffects, gameplayTag, exactMatch, matchDynamicTags);
        }

        public void FindAllActiveGameplayEffectsWithTags(List<ActiveGameplayEffectHandle> outActiveEffectHandles, GameplayTagContainer gameplayTags, bool exactMatch = true, bool matchDynamicTags = true)
        {
            activeGameplayEffects.FindAllActiveGameplayEffectsWithTags(outActiveEffectHandles, gameplayTags, exactMatch, matchDynamicTags);
        }
        
        public void FindAllActiveGameplayEffectsWithTags(List<ActiveGameplayEffect> outActiveEffecs, GameplayTagContainer gameplayTags, bool exactMatch = true, bool matchDynamicTags = true)
        {
            activeGameplayEffects.FindAllActiveGameplayEffectsWithTags(outActiveEffecs, gameplayTags, exactMatch, matchDynamicTags);
        }
        
        public void FindAllActiveGameplayEffectsMatchingQuery(List<ActiveGameplayEffectHandle> outActiveEffectHandles, GameplayTagQuery query, bool matchDynamicTags = true)
        {
            activeGameplayEffects.FindAllActiveGameplayEffectsMatchingQuery(outActiveEffectHandles, query, matchDynamicTags);
        }

        public GameplayTagContainer GetActiveGameplayEffectSourceTagsFromHandle(ActiveGameplayEffectHandle handle)
        {
            return activeGameplayEffects.GetActiveGameplayEffectSourceTagsFromHandle(handle);
        }

        public GameplayTagContainer GetActiveGameplayEffectTargetTagsFromHandle(ActiveGameplayEffectHandle handle)
        {
            return activeGameplayEffects.GetActiveGameplayEffectTargetTagsFromHandle(handle);
        }
        
        public virtual bool RemoveActiveGameplayEffect(ActiveGameplayEffectHandle handle, int stacksToRemove = -1)
        {
            return activeGameplayEffects.RemoveActiveGameplayEffect(handle, stacksToRemove);
        }

        public int RemoveActiveGameplayEffects(GameplayEffect gameplayEffect, Actor instigator, int stacksToRemove = -1)
        {
            if (gameplayEffect == null)
            {
                return 0;
            }

            var query = new GameplayEffectQuery();
            query.customMatchDelegate += spec =>
            {
                if (spec.gameplayEffect == gameplayEffect)
                {
                    if (instigator != null)
                    {
                        return instigator == spec.GetContext().GetInstigator();
                    }
                    
                    return true;
                }
                
                return false;
            };

            return activeGameplayEffects.RemoveActiveGameplayEffects(query, stacksToRemove);
        }
        
        public int RemoveActiveGameplayEffects(GameplayEffect gameplayEffect, AbilitySystemComponent instigator, int stacksToRemove = -1)
        {
            if (gameplayEffect == null)
            {
                return 0;
            }

            var query = new GameplayEffectQuery();
            query.customMatchDelegate += spec =>
            {
                if (spec.gameplayEffect == gameplayEffect)
                {
                    if (instigator != null)
                    {
                        return instigator == spec.GetContext().GetInstigatorAbilitySystemComponent();
                    }
                    
                    return true;
                }
                
                return false;
            };

            return activeGameplayEffects.RemoveActiveGameplayEffects(query, stacksToRemove);
        }
        
        public int RemoveActiveGameplayEffects(GameplayEffectQuery query, int stacksToRemove = -1)
        {
            return activeGameplayEffects.RemoveActiveGameplayEffects(query, stacksToRemove);
        }

        public void InvokeGameplayCueEvent(GameplayEffectSpec spec, GameplayCueEvent type)
        {
            var avatar = abilityActorInfo.avatarActor;
            if (avatar == null || suppressGameplayCues)
            {
                return;
            }

            var level = spec.GetLevel();
            var parameters = new GameplayCueParameters();
            parameters.spec = spec;
            foreach (var gameplayCue in spec.gameplayEffect.gameplayCues)
            {
                if (gameplayCue.magnitudeAttribute.IsValid())
                {
                    if (spec.GetModifiedAttribute(gameplayCue.magnitudeAttribute, out var magnitude))
                    {
                        parameters.rawMagnitude = magnitude;
                    }
                    else
                    {
                        parameters.rawMagnitude = 0;
                    }
                }
                else
                {
                    parameters.rawMagnitude = 0;
                }

                parameters.normalizedMagnitude = gameplayCue.NormalizeLevel(level);
                AbilitySystemGlobals.Get().GetGameplayCueManager().HandleGameplayCues(avatar, gameplayCue.gameplayCueTags, type, in parameters);
            }
        }
        
        public float GetGameplayAbilityCooldownRemaining(GameplayAbilitySpecHandle handle)
        {
            foreach (var abilitySpec in this)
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
        internal void ExecutePeriodicEffect(ActiveGameplayEffectHandle handle)
        {
            activeGameplayEffects.ExecutePeriodicGameplayEffect(handle);
        }

        [MethodImpl((MethodImplOptions)256)]
        internal void CheckDurationExpired(ActiveGameplayEffectHandle handle)
        {
            activeGameplayEffects.CheckDurationExpired(handle);
        }
        
        protected internal virtual void HandleChangeAbilityCanBeCanceled(GameplayTagContainer abilityTags, GameplayAbility ability, bool canBecanceled)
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
                UnBlockAbilitiesWithTags(blockTags);
            }
        }

        [MethodImpl((MethodImplOptions)256)]
        public void ApplyAbilityCancelTags(GameplayAbility ability, GameplayTagContainer cancelTags)
        {
            if (cancelTags.IsEmpty)
            {
                return;
            }
            
            CancelAbilities(cancelTags, GameplayTagContainer.Empty, ability);
        }

        [MethodImpl((MethodImplOptions)256)]
        private void BlockAbilitiesWithTags(GameplayTagContainer gameplayTags)
        {
            blockAbilityTags.UpdateTagCount(gameplayTags, 1);
        }

        [MethodImpl((MethodImplOptions)256)]
        private void UnBlockAbilitiesWithTags(GameplayTagContainer gameplayTags)
        {
            blockAbilityTags.UpdateTagCount(gameplayTags, -1);
        }

        [MethodImpl((MethodImplOptions)256)]
        public bool AreAbilityTagsBlocked(GameplayTagContainer gameplayTags)
        {
            return gameplayTags.HasAny(blockAbilityTags.GetExplicitGameplayTags());
        }
        
        private static GameplayAbility CreateNewInstanceOfAbility(GameplayAbilitySpec spec, GameplayAbility ability)
        {
            var instance = AbilitySystemGlobals.Get().CreateGameplayAbilityInstance(ability);
            spec.AddAbilityInstance(instance);

            return instance;
        }

        public GameplayAbilitySpec FindAbilitySpecFromHandle(GameplayAbilitySpecHandle handle)
        {
            if (handle.isValid)
            {
                foreach (var spec in this)
                {
                    if (spec.handle == handle)
                    {
                        return spec;
                    }
                }
            }

            return null;
        }

        public GameplayAbilitySpec FindAbilitySpecFromGameplayEffectHandle(ActiveGameplayEffectHandle handle)
        {
            if (handle.isValid)
            {
                foreach (var spec in this)
                {
                    if (spec.GetGameplayEffectHandle() == handle)
                    {
                        return spec;
                    }
                }
            }
            
            return null;
        }

        [MethodImpl((MethodImplOptions)256)]
        public ActiveGameplayEffectHandle FindActiveGameplayEffectHandle(GameplayAbilitySpecHandle handle)
        {
            return activeGameplayEffects.FindActiveGameplayEffectHandle(handle);
        }

        /** original ScriptableObject GameplayAbility */
        public GameplayAbilitySpec FindAbilitySpecFromClass(GameplayAbility abilityClass)
        {
            if (abilityClass != null)
            {
                foreach (var spec in this)
                {
                    if (spec.ability == abilityClass)
                    {
                        return spec;
                    }
                }
            }
            
            return null;
        }

        /** original ScriptableObject GameplayAbility */
        public GameplayAbilitySpecHandle FindAbilitySpecHandleFromClass(GameplayAbility abilityClass)
        {
            if (abilityClass != null)
            {
                foreach (var spec in this)
                {
                    if (spec.ability == abilityClass)
                    {
                        return spec.handle;
                    }
                }
            }
            
            return GameplayAbilitySpecHandle.empty;
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public void UpdateGameplayAbilitySetByCallerMagnitude(GameplayAbilitySpecHandle handle, GameplayTag setByCallerTag, float value)
        {
            var spec = FindAbilitySpecFromHandle(handle);
            if (spec != null)
            {
                spec.SetSetByCallerTagMagnitude(setByCallerTag, value);
            }
        }

        [MethodImpl((MethodImplOptions)256)]
        public void UpdateGameplayAbilitySetByCallerMagnitude(GameplayAbilitySpecHandle handle, Dictionary<GameplayTag, float> newSetByCallerValues)
        {
            var spec = FindAbilitySpecFromHandle(handle);
            if (spec != null)
            {
                spec.MergeSetByCallerMagnitudes(newSetByCallerValues);
            }
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public void SetActiveGameplayEffectLevel(ActiveGameplayEffectHandle handle, int level)
        {
            activeGameplayEffects.SetActiveGameplayEffectLevel(handle, level);
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public bool AttemptCalculateAttributeMagnitude(in GameplayAttribute attribute, in AggregatorEvaluateParameters parameters, out float value)
        {
            return activeGameplayEffects.AttemptCalculateAttributeMagnitude(attribute, parameters, out value);
        }

        [MethodImpl((MethodImplOptions)256)]
        public bool AttemptCalculateAttributeMagnitudeWithBase(in GameplayAttribute attribute, in AggregatorEvaluateParameters parameters, float baseValue, out float value)
        {
            return activeGameplayEffects.AttemptCalculateAttributeMagnitudeWithBase(attribute, parameters, baseValue, out value);
        }

        [MethodImpl((MethodImplOptions)256)]
        public void UpdateActiveGameplayEffectSetByCallerMagnitude(ActiveGameplayEffectHandle handle, GameplayTag setByCallerTag, float value)
        {
            activeGameplayEffects.UpdateActiveGameplayEffectSetByCallerMagnitude(handle, setByCallerTag, value);
        }

        [MethodImpl((MethodImplOptions)256)]
        public void UpdateActiveGameplayEffectSetByCallerMagnitudes(ActiveGameplayEffectHandle handle, Dictionary<GameplayTag, float> newSetByCallerValues)
        {
            activeGameplayEffects.UpdateActiveGameplayEffectSetByCallerMagnitudes(handle, newSetByCallerValues);
        }
        
        [MethodImpl((MethodImplOptions)256)]
        private void NotifyAbilityFailed(GameplayAbilitySpecHandle handle, GameplayAbility ability, GameplayTagContainer failureTags)
        {
            if (onGameplayAbilityFailedEvent != null)
            {
                onGameplayAbilityFailedEvent.Invoke(ability, failureTags);
            }
        }

        [MethodImpl((MethodImplOptions)256)]
        internal void NotifyAbilityActivated(GameplayAbilitySpecHandle handle, GameplayAbility ability)
        {
            if (AbilitySystemLog.IsDebugAllowed())
            {
                AbilitySystemLog.Debug("Ability activate: {0}", ability.name);
            }
            
            if (onGameplayAbilityActivatedEvent != null)
            {
                onGameplayAbilityActivatedEvent.Invoke(handle, ability);
            }
        }

        [MethodImpl((MethodImplOptions)256)]
        internal void NotifyAbilityCommit(GameplayAbilitySpecHandle handle, GameplayAbility ability)
        {
            if (onGameplayAbilityCommittedEvent != null)
            {
                onGameplayAbilityCommittedEvent.Invoke(handle, ability);
            }
        }

        [MethodImpl((MethodImplOptions)256)]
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
                onGameplayAbilityEndedEvent.Invoke(handle, ability);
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

            if (ability.instancingPolicy == GameplayAbilityInstancingPolicy.InstancedPerExecution && ability.IsInstance)
            {
                spec.RemoveAbilityInstance(ability);
                AbilitySystemGlobals.Get().DestroyGameplayAbilityInstance(ability);
            }

            if (spec.removeAfterActivation && !spec.IsActive())
            {
                ClearAbility(handle);
            }

            if (AbilitySystemLog.IsDebugAllowed())
            {
                AbilitySystemLog.Debug("Ability end: {0}", spec.ability.name);
            }
        }

        [MethodImpl((MethodImplOptions)256)]
        internal void NotifyTagMapStackCountChange(GameplayTagContainer gameplayTags)
        {
            foreach (var gameplayTag in gameplayTags)
            {
                gameplayTagCountContainer.NotifyStackCountChange(gameplayTag);
            }
        }

        [MethodImpl((MethodImplOptions)256)]
        internal void NotifyActiveGameplayEffectStackCountChange(ActiveGameplayEffect activeEffect, int newCount, int previousCount)
        {
            if (onActiveGameplayEffectStackCountChangedEvent != null)
            {
                onActiveGameplayEffectStackCountChangedEvent.Invoke(activeEffect, newCount, previousCount);
            }
        }

        [MethodImpl((MethodImplOptions)256)]
        internal void NotifyActiveGameplayEffectDurationChange(ActiveGameplayEffect activeEffect, float duration, float leftDuration)
        {
            if (onActiveGameplayEffectTimeChangedEvent != null)
            {
                onActiveGameplayEffectTimeChangedEvent.Invoke(activeEffect, duration, leftDuration);
            }
        }

        [MethodImpl((MethodImplOptions)256)]
        internal void NotifyActiveGameplayEffectAdded(ActiveGameplayEffect activeEffect)
        {
            if (onActiveGameplayEffectAddedEvent != null)
            {
                onActiveGameplayEffectAddedEvent.Invoke(activeEffect);
            }
        }

        [MethodImpl((MethodImplOptions)256)]
        internal void NotifyActiveGameplayEffectRemoved(ActiveGameplayEffect activeEffect)
        {
            if (onActiveGameplayEffectRemovedEvent != null)
            {
                onActiveGameplayEffectRemovedEvent.Invoke(activeEffect);
            }
        }

        [MethodImpl((MethodImplOptions)256)]
        internal void NotifyActiveGameplayEffectInhibitedChange(ActiveGameplayEffect activeEffect, bool isInhibited)
        {
            if (onActiveGameplayEffectInhibitionChangedEvent != null)
            {
                onActiveGameplayEffectInhibitionChangedEvent.Invoke(activeEffect, isInhibited);
            }
        }
        
        [MethodImpl((MethodImplOptions)256)]
        protected virtual void OnGameplayEffectAppliedToSelf(AbilitySystemComponent source, GameplayEffectSpec spec, ActiveGameplayEffectHandle handle)
        {
            if (onGameplayEffectAppliedToSelfEvent != null)
            {
                onGameplayEffectAppliedToSelfEvent.Invoke(source, spec, handle);
            }
        }

        [MethodImpl((MethodImplOptions)256)]
        protected virtual void OnGameplayEffectAppliedToTarget(AbilitySystemComponent target, GameplayEffectSpec spec, ActiveGameplayEffectHandle handle)
        {
            if (onGameplayEffectAppliedToTargetEvent != null)
            {
                onGameplayEffectAppliedToTargetEvent.Invoke(target, spec, handle);
            }
        }

        [MethodImpl((MethodImplOptions)256)]
        internal void NotifyPeriodicGameplayEffectExecuteOnSelf(AbilitySystemComponent source, GameplayEffectSpec spec, ActiveGameplayEffectHandle handle)
        {
            if (onPeriodicGameplayEffectExecuteOnSelfEvent != null)
            {
                onPeriodicGameplayEffectExecuteOnSelfEvent.Invoke(source, spec, handle);
            }
        }

        [MethodImpl((MethodImplOptions)256)]
        internal void NotifyPeriodicGameplayEffectExecuteOnTarget(AbilitySystemComponent target, GameplayEffectSpec spec, ActiveGameplayEffectHandle handle)
        {
            if (onPeriodicGameplayEffectExecuteOnTargetEvent != null)
            {
                onPeriodicGameplayEffectExecuteOnTargetEvent.Invoke(target, spec, handle);
            }
        }
        
        [MethodImpl((MethodImplOptions)256)]
        private void NotifyGameplayEffectImmunityBlock(GameplayEffectSpec spec, ActiveGameplayEffect immunityEffect)
        {
            if (onGameplayEffectImmunityBlockEvent != null)
            {
                onGameplayEffectImmunityBlockEvent.Invoke(spec, immunityEffect);
            }
        }

        [MethodImpl((MethodImplOptions)256)]
        public void RegisterGameplayEffectImmunityBlock(GameplayEffectImmunityBlockDelegate onGameplayEffectImmunityBlock)
        {
            onGameplayEffectImmunityBlockEvent += onGameplayEffectImmunityBlock;
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public void UnregisterGameplayEffectImmunityBlock(GameplayEffectImmunityBlockDelegate onGameplayEffectImmunityBlock)
        {
            onGameplayEffectImmunityBlockEvent -= onGameplayEffectImmunityBlock;
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public void RegisterActiveGameplayEffectAdded(ActiveGameplayEffectAddedOrRemovedDelegate onActiveGameplayEffectAdded)
        {
            onActiveGameplayEffectAddedEvent += onActiveGameplayEffectAdded;
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public void UnregisterActiveGameplayEffectAdded(ActiveGameplayEffectAddedOrRemovedDelegate onActiveGameplayEffectAdded)
        {
            onActiveGameplayEffectAddedEvent -= onActiveGameplayEffectAdded;
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public void RegisterActiveGameplayEffectRemoved(ActiveGameplayEffectAddedOrRemovedDelegate onActiveGameplayEffectRemoved)
        {
            onActiveGameplayEffectRemovedEvent += onActiveGameplayEffectRemoved;
        }

        [MethodImpl((MethodImplOptions)256)]
        public void UnregisterActiveGameplayEffectRemoved(ActiveGameplayEffectAddedOrRemovedDelegate onActiveGameplayEffectRemoved)
        {
            onActiveGameplayEffectRemovedEvent -= onActiveGameplayEffectRemoved;
        }

        [MethodImpl((MethodImplOptions)256)]
        public void RegisterActiveGameplayEffectStackCountChanged(ActiveGameplayEffectStackCountChangedDelegate onActiveGameplayEffectStackCountChanged)
        {
            onActiveGameplayEffectStackCountChangedEvent += onActiveGameplayEffectStackCountChanged;
        }

        [MethodImpl((MethodImplOptions)256)]
        public void UnregisterActiveGameplayEffectStackCountChanged(ActiveGameplayEffectStackCountChangedDelegate onActiveGameplayEffectStackCountChanged)
        {
            onActiveGameplayEffectStackCountChangedEvent -= onActiveGameplayEffectStackCountChanged;
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public void RegisterActiveGameplayEffectTimeChanged(ActiveGameplayEffectTimeChangedDelegate onActiveGameplayEffectTimeChanged)
        {
            onActiveGameplayEffectTimeChangedEvent += onActiveGameplayEffectTimeChanged;
        }

        [MethodImpl((MethodImplOptions)256)]
        public void UnregisterActiveGameplayEffectTimeChanged(ActiveGameplayEffectTimeChangedDelegate onActiveGameplayEffectTimeChanged)
        {
            onActiveGameplayEffectTimeChangedEvent -= onActiveGameplayEffectTimeChanged;
        }

        [MethodImpl((MethodImplOptions)256)]
        public void RegisterActiveGameplayEffectInhibitionChanged(ActiveGameplayEffectInhibitionChangedDelegate onActiveGameplayEffectInhibitionChanged)
        {
            onActiveGameplayEffectInhibitionChangedEvent += onActiveGameplayEffectInhibitionChanged;
        }

        [MethodImpl((MethodImplOptions)256)]
        public void UnregisterActiveGameplayEffectInhibitionChanged(ActiveGameplayEffectInhibitionChangedDelegate onActiveGameplayEffectInhibitionChanged)
        {
            onActiveGameplayEffectInhibitionChangedEvent -= onActiveGameplayEffectInhibitionChanged;
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public virtual void RegisterGameplayEffectAppliedToSelf(GameplayEffectAppliedDelegate onGameplayEffectAppliedToSelf)
        {
            onGameplayEffectAppliedToSelfEvent += onGameplayEffectAppliedToSelf;
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public virtual void UnregisterGameplayEffectAppliedToSelf(GameplayEffectAppliedDelegate onGameplayEffectAppliedToSelf)
        {
            onGameplayEffectAppliedToSelfEvent -= onGameplayEffectAppliedToSelf;
        }

        [MethodImpl((MethodImplOptions)256)]
        public virtual void RegisterGameplayEffectAppliedToTarget(GameplayEffectAppliedDelegate onGameplayEffectAppliedToTarget)
        {
            onGameplayEffectAppliedToTargetEvent += onGameplayEffectAppliedToTarget;
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public virtual void UnregisterGameplayEffectAppliedToTarget(GameplayEffectAppliedDelegate onGameplayEffectAppliedToTarget)
        {
            onGameplayEffectAppliedToTargetEvent -= onGameplayEffectAppliedToTarget;
        }

        [MethodImpl((MethodImplOptions)256)]
        public void RegisterPeriodicGameplayEffectExecuteOnSelf(GameplayEffectAppliedDelegate onPeriodicGameplayEffectExecuteOnSelf)
        {
            onPeriodicGameplayEffectExecuteOnSelfEvent += onPeriodicGameplayEffectExecuteOnSelf;
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public void UnregisterPeriodicGameplayEffectExecuteOnSelf(GameplayEffectAppliedDelegate onPeriodicGameplayEffectExecuteOnSelf)
        {
            onPeriodicGameplayEffectExecuteOnSelfEvent -= onPeriodicGameplayEffectExecuteOnSelf;
        }

        [MethodImpl((MethodImplOptions)256)]
        public void RegisterPeriodicGameplayEffectExecuteOnTarget(GameplayEffectAppliedDelegate onPeriodicGameplayEffectExecuteOnTarget)
        {
            onPeriodicGameplayEffectExecuteOnTargetEvent += onPeriodicGameplayEffectExecuteOnTarget;
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public void UnregisterPeriodicGameplayEffectExecuteOnTarget(GameplayEffectAppliedDelegate onPeriodicGameplayEffectExecuteOnTarget)
        {
            onPeriodicGameplayEffectExecuteOnTargetEvent -= onPeriodicGameplayEffectExecuteOnTarget;
        }

        [MethodImpl((MethodImplOptions)256)]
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
                key.Sort();
                gameplayEventTagContainerEvents.Add(key, gameplayEventTagEvent);
            }
        }

        [MethodImpl((MethodImplOptions)256)]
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

        [MethodImpl((MethodImplOptions)256)]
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
        
        [MethodImpl((MethodImplOptions)256)]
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
        
        [MethodImpl((MethodImplOptions)256)]
        public void RegisterGameplayAttributeValueChangedEvent(GameplayAttribute attribute, GameplayAttributeValueChangedDelegate onGameplayAttributeChanged)
        {
            activeGameplayEffects.RegisterGameplayAttributeValueChangedEvent(attribute, onGameplayAttributeChanged);
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public void UnregisterGameplayAttributeValueChangedEvent(GameplayAttribute attribute, GameplayAttributeValueChangedDelegate onGameplayAttributeChanged)
        {
            activeGameplayEffects.UnregisterGameplayAttributeValueChangedEvent(attribute, onGameplayAttributeChanged);
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public void RegisterAnyGameplayAttributeValueChangedEvent(AnyGameplayAttributeValueChangedDelegate onAnyGameplayAttributeChanged)
        {
            activeGameplayEffects.RegisterAnyGameplayAttributeValueChangedEvent(onAnyGameplayAttributeChanged);
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public void UnregisterAnyGameplayAttributeValueChangedEvent(AnyGameplayAttributeValueChangedDelegate onAnyGameplayAttributeChanged)
        {
            activeGameplayEffects.UnregisterAnyGameplayAttributeValueChangedEvent(onAnyGameplayAttributeChanged);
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
        public void RegisterGameplayAbilityCommittedEvent(GameplayAbilityGenericDelegate onGameplayAbilityCommitted)
        {
            onGameplayAbilityCommittedEvent += onGameplayAbilityCommitted;
        }

        [MethodImpl((MethodImplOptions)256)]
        public void UnregisterGameplayAbilityCommittedEvent(GameplayAbilityGenericDelegate onGameplayAbilityCommitted)
        {
            onGameplayAbilityCommittedEvent -= onGameplayAbilityCommitted;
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
        public void RegisterGameplayTagEvent(GameplayTag gameplayTag, GameplayTagEventType type, GameplayEffectTagCountChangedDelegate onGameplayEffectTagCountChanged)
        {
            gameplayTagCountContainer.RegisterGameplayTagEvent(gameplayTag, type, onGameplayEffectTagCountChanged);
        }

        [MethodImpl((MethodImplOptions)256)]
        public void UnregisterGameplayTagEvent(GameplayTag gameplayTag, GameplayTagEventType type, GameplayEffectTagCountChangedDelegate onGameplayEffectTagCountChanged)
        {
            gameplayTagCountContainer.UnregisterGameplayTagEvent(gameplayTag, type, onGameplayEffectTagCountChanged);
        }

        [MethodImpl((MethodImplOptions)256)]
        public void RegisterGenericGameplayTagEvent(GameplayTagEventType type, GameplayEffectTagCountChangedDelegate onGameplayEffectTagCountChanged)
        {
            gameplayTagCountContainer.RegisterGenericGameplayEvent(type, onGameplayEffectTagCountChanged);
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public void UnregisterGenericGameplayTagEvent(GameplayTagEventType type, GameplayEffectTagCountChangedDelegate onGameplayEffectTagCountChanged)
        {
            gameplayTagCountContainer.UnregisterGenericGameplayEvent(type, onGameplayEffectTagCountChanged);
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

        [MethodImpl((MethodImplOptions)256)]
        public GameplayTagContainer GetOwnedGameplayTags()
        {
            return gameplayTagCountContainer.GetExplicitGameplayTags();
        }

        [MethodImpl((MethodImplOptions)256)]
        public int GetTagCount(GameplayTag gameplayTag)
        {
            return gameplayTagCountContainer.GetGameplayTagCountInternal(gameplayTag);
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
                var removedTags = ListPool<GameplayTag>.Get();
                var deferredChangeEventCaches = ListPool<GameplayTagCountContainer.DeferredChangeEvent>.Get();

                foreach (var gameplayTag in gameplayTags)
                {
                    if (gameplayTagCountContainer.UpdateTagMapDeferredParentTags_Internal(gameplayTag, count, deferredChangeEventCaches))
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

        public int GetCurrentStackCount(ActiveGameplayEffectHandle handle)
        {
            var activeEffect = activeGameplayEffects.GetActiveGameplayEffect(handle);
            if (activeEffect != null)
            {
                return activeEffect.spec.GetStackCount();
            }

            return 0;
        }

        public int GetCurrentStackCount(GameplayAbilitySpecHandle handle)
        {
            var activeEffectHandle = FindActiveGameplayEffectHandle(handle);
            if (activeEffectHandle.isValid)
            {
                return GetCurrentStackCount(activeEffectHandle);
            }
            
            return 0;
        }
        
        public Actor GetAbilityOwnerActor()
        {
            return abilityActorInfo.ownerActor;
        }
        
        public Actor GetAbilityAvatarActor()
        {
            return abilityActorInfo.avatarActor;
        }

        public GameplayAbilityActorInfo GetAbilityActorInfo()
        {
            return abilityActorInfo;
        }
        
        public bool ShouldSuppressGrantAbility()
        {
            return suppressGrantAbility;
        }

        public bool ShouldSuppressGameplayCues()
        {
            return suppressGameplayCues;
        }
        
        public bool IsSuppressGrantAbility()
        {
            return suppressGrantAbility;
        }

        public bool IsSuppressGameplayCues()
        {
            return suppressGameplayCues;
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

        public ref GameplayTagCountContainer GetOwnedGameplayTagCountContainer()
        {
            return ref gameplayTagCountContainer;
        }

        public ref GameplayTagCountContainer GetBlockAbilityTags()
        {
            return ref blockAbilityTags;
        }

        public ref GameplayTagCountContainer GetImmunityEffectTags()
        {
            return ref activeGameplayEffects.applicationImmunityGameplayTagCountContainer;
        }
#endif

        public void OnLocked()
        {
            
        }

        public void OnUnlocked()
        {
            var count = abilityPendingAdds.Count;
            if (count > 0)
            {
                var specs = ListPool<GameplayAbilitySpec>.Get();
                specs.AddRange(abilityPendingAdds);
                abilityPendingAdds.Clear();

                for (var i = 0; i < count; i++)
                {
                    var spec = specs[i];
                    if (spec.isPendingRemove)
                    {
                        pendingRemoves -= 1;
                    }
                    else if (spec.activateOnce)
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

            if (pendingRemoves > 0)
            {
                for (var i = activatableAbilities.Count - 1; i >= 0 && pendingRemoves > 0; i--)
                {
                    var spec = activatableAbilities[i];
                    if (spec.isPendingRemove)
                    {
                        activatableAbilities.RemoveAtSwap(i);
                        pendingRemoves -= 1;

                    }
                }
            }
            
            if (pendingRemoves != 0)
            {
                if (AbilitySystemLog.IsErrorAllowed())
                {
                    AbilitySystemLog.Error("AbilitySystemComponent has {0} pending removes after a scope lock removal", pendingRemoves);
                }
                
                pendingRemoves = 0;
            }
        }

        private void OnDestroy()
        {
            activeGameplayEffects.Unregister();
            foreach (var attributeSet in attributeSets)
            {
                attributeSet.Unregister();
            }
            
            attributeSets.Clear();
        }
        
        public Enumerator GetEnumerator()
        {
            return new Enumerator(this);
        }
        
        IEnumerator<GameplayAbilitySpec> IEnumerable<GameplayAbilitySpec>.GetEnumerator()
        {
            return new Enumerator(this);
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return new Enumerator(this);
        }
        
        public struct Enumerator : IEnumerator<GameplayAbilitySpec>
        {
            private readonly AbilitySystemComponent abilitySystemComponent;
            private int index;

            internal Enumerator(AbilitySystemComponent abilitySystemComponent)
            {
                this.abilitySystemComponent = abilitySystemComponent;
                index = 0;
                Current = null;
            }

            public bool MoveNext()
            {
                var count = abilitySystemComponent.activatableAbilities.Count;

                while (index >= 0 && index < count)
                {
                    Current = abilitySystemComponent.activatableAbilities[index];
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

            public GameplayAbilitySpec Current { get; private set; }

            object IEnumerator.Current => Current;

            public void Dispose()
            {
                
            }
        }
    }
}