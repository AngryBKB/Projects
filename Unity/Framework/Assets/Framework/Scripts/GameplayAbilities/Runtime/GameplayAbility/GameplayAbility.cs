using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Framework.Gameplay;
using Framework.GameplayTags;
using Framework.Pool;
using UnityEngine;

namespace Framework.GameplayAbilities
{
    [CreateAssetMenu(menuName = "GameplayAbilities/GameplayAbility", fileName = nameof(GameplayAbility))]
    public class GameplayAbility : ScriptableObject
    {
        [Header("Tags"), Tooltip("This ability has these tags")]
        public GameplayTagContainer abilityTags;
        
        [Tooltip("Abilities with these tags are cancelled when this ability is executed")]
        public GameplayTagContainer cancelAbilitiesWithTag;

        [Tooltip("Abilities with these tags are blocked while this ability is active")]
        public GameplayTagContainer blockAbilitiesWithTag;
        
        [Tooltip("Tags to apply to activating owner while this ability is active")]
        public GameplayTagContainer activationOwnedTags;
        
        [Tooltip("This ability can only be activated if the activating actor/component has all of these tags")]
        public GameplayTagContainer activationRequiredTags;
        
        [Tooltip("This ability is blocked if the activating actor/component has any of these tags")]
        public GameplayTagContainer activationBlockedTags;
        
        [Tooltip("This ability can only be activated if the source actor/component has all of these tags")]
        public GameplayTagContainer sourceRequiredTags;
        
        [Tooltip("This ability is blocked if the source actor/component has any of these tags")]
        public GameplayTagContainer sourceBlockedTags;
        
        [Tooltip("This ability can only be activated if the target actor/component has all of these tags")]
        public GameplayTagContainer targetRequiredTags;
        
        [Tooltip("This ability is blocked if the target actor/component has any of these tags")]
        public GameplayTagContainer targetBlockedTags;
        
        [Space, Header("Advanced"), Tooltip("if true, and trying to activate an already active instanced ability, end it and re-trigger it.")]        
        public bool retriggerInstancedAbility = true;
        
        [Tooltip("How the ability is instanced when executed. This limits what an ability can do in its implementation.")]
        public GameplayAbilityInstancingPolicy instancingPolicy = GameplayAbilityInstancingPolicy.InstancedPerExecution;
        
        [Space, Header("Triggers"), Tooltip("Triggers to determine if this ability should execute in response to an event")]
        public AbilityTriggerData[] abilityTriggers;
        
        [Space, Header("Costs"), Tooltip("This GameplayEffect represents the cost (mana, stamina, etc) of the ability. It will be applied when the ability is committed.")]
        public GameplayEffect costGameplayEffect;
        
        [Space, Header("Cooldowns"), Tooltip("This GameplayEffect represents the cooldown. It will be applied when the ability is committed and the ability cannot be used again until it is expired.")]
        public GameplayEffect cooldownGameplayEffect;

        private bool isInstance;
        private bool isActive;
        private bool isAbilityEnding;
        private bool isCancelable;
        private bool isBlockingOtherAbilities;
        private bool isMarkPendingKillOnAbilityEnd;
        protected GameplayAbilityActorInfo currentActorInfo;
        protected GameplayAbilitySpecHandle currentSpecHandle;
        private List<AbilityTask> activeTasks;

        public event GameplayAbilityGenericDelegate onGameplayAbilityEndedEvent;
        public event GameplayAbilityEndedWithDataDelegate onGameplayAbilityEndedWithDataEvent;
        public event GameplayAbilityGenericDelegate onGameplayAbilityCancelledEvent;

        public bool IsInstance
        {
            get
            {
                return isInstance;
            }
        }
        
        public void OnGiveAbility(GameplayAbilityActorInfo actorInfo, GameplayAbilitySpec spec)
        {
            SetCurrentActorInfo(spec.handle, actorInfo);
            if (actorInfo != null && actorInfo.ownerActor != null)
            {
                OnAvatarSet(actorInfo, spec);
            }
        }

        public void CallActivateAbility(GameplayAbilitySpecHandle handle, GameplayAbilityActorInfo actorInfo, in GameplayEventData eventData)
        {
            PreActivateAbility(handle, actorInfo, in eventData);
            ActivateAbility(handle, actorInfo, in eventData);
        }

        public void CancelAbility(GameplayAbilitySpecHandle handle, GameplayAbilityActorInfo actorInfo)
        {
            if (!CanBeCanceled())
            {
                return;
            }

            if (onGameplayAbilityCancelledEvent != null)
            {
                onGameplayAbilityCancelledEvent.Invoke(this);
            }

            EndAbility(handle, actorInfo, true);
        }

        protected virtual void PreActivateAbility(GameplayAbilitySpecHandle handle, GameplayAbilityActorInfo actorInfo, in GameplayEventData eventData)
        {
            if (instancingPolicy != GameplayAbilityInstancingPolicy.NonInstanced)
            {
                isActive = true;
                isBlockingOtherAbilities = true;
                isCancelable = true;
            }

            SetCurrentActorInfo(handle, actorInfo);
            
            var abilitySystemComponent = actorInfo.abilitySystemComponent;
            abilitySystemComponent.HandleChangeAbilityCanBeCanceled(abilityTags, this, true);
            abilitySystemComponent.AddLooseGameplayTags(activationOwnedTags);

            abilitySystemComponent.NotifyAbilityActivated(handle, this);
            abilitySystemComponent.ApplyAbilityBlockTags(blockAbilitiesWithTag, true);
            abilitySystemComponent.ApplyAbilityCancelTags(this, cancelAbilitiesWithTag);
        }

        protected virtual void ActivateAbility(GameplayAbilitySpecHandle handle, GameplayAbilityActorInfo actorInfo, in GameplayEventData eventData)
        {

        }

        public bool CommitAbility(GameplayAbilitySpecHandle handle, GameplayAbilityActorInfo actorInfo)
        {
            GameplayTagContainer? relevantTags = null;
            return CommitAbility(handle, actorInfo, ref relevantTags);
        }

        public bool CommitAbility(GameplayAbilitySpecHandle handle, GameplayAbilityActorInfo actorInfo, ref GameplayTagContainer? relevantTags)
        {
            if (!CommitCheck(handle, actorInfo, ref relevantTags))
            {
                return false;
            }

            CommitExecute(handle, actorInfo);
            actorInfo.abilitySystemComponent.NotifyAbilityCommit(handle, this);
            return true;
        }

        public bool CommitCheck(GameplayAbilitySpecHandle handle, GameplayAbilityActorInfo actorInfo)
        {
            GameplayTagContainer? relevantTags = null;
            return CommitCheck(handle, actorInfo, ref relevantTags);
        }

        public bool CommitCheck(GameplayAbilitySpecHandle handle, GameplayAbilityActorInfo actorInfo, ref GameplayTagContainer? relevantTags)
        {
            var isValidHandle = handle.isValid;
            var isValidAbilitySystemComponent = actorInfo != null && actorInfo.abilitySystemComponent != null;
            var isValidSpecFound = isValidAbilitySystemComponent && actorInfo.abilitySystemComponent.FindAbilitySpecFromHandle(handle) != null;
            if (!isValidHandle || !isValidAbilitySystemComponent || !isValidSpecFound)
            {
                if (AbilitySystemLog.IsWarningAllowed())
                {
                    AbilitySystemLog.Warning("GameplayAbility.CommitCheck provided an invalid handle or actor info or couldn't find ability spec: {0} Handle Valid: {1} ActorInfo Valid: {2} Spec Not Found: {3}", name, isValidHandle, isValidAbilitySystemComponent, isValidSpecFound);
                }
                
                return false;
            }

            var abilitySystemGlobals = AbilitySystemGlobals.Get();
            if (!abilitySystemGlobals.ShouldIgnoreAbilitySystemCooldowns() && !CheckCooldown(handle, actorInfo, ref relevantTags))
            {
                return false;
            }

            if (!abilitySystemGlobals.ShouldIgnoreAbilitySystemCosts() && !CheckCost(handle, actorInfo, ref relevantTags))
            {
                return false;
            }
            
            return true;
        }

        public bool CheckCooldown(GameplayAbilitySpecHandle handle, GameplayAbilityActorInfo actorInfo)
        {
            GameplayTagContainer? relevantTags = null;
            return CheckCooldown(handle, actorInfo, ref relevantTags);
        }

        public bool CheckCooldown(GameplayAbilitySpecHandle handle, GameplayAbilityActorInfo actorInfo, ref GameplayTagContainer? relevantTags)
        {
            var cooldownTag = GetCooldownTags();
            if (!cooldownTag.IsEmpty)
            {
                if (actorInfo.abilitySystemComponent.HasAnyMatchingGameplayTags(cooldownTag))
                {
                    relevantTags.Add(AbilitySystemGlobals.Get().GetActivateFailCooldownTag());
                    return false;
                }
            }
            
            return true;
        }

        public GameplayTagContainer GetCooldownTags()
        {
            if (cooldownGameplayEffect != null)
            {
                return cooldownGameplayEffect.ownedTagsContainer;
            }
            
            return GameplayTagContainer.Empty;
        }
        
        public bool CheckCost(GameplayAbilitySpecHandle handle, GameplayAbilityActorInfo actorInfo, ref GameplayTagContainer? relevantTags)
        {
            if (costGameplayEffect != null)
            {
                var abilitySystemComponent = actorInfo.abilitySystemComponent;
                if (abilitySystemComponent != null)
                {
                    using var context = AbilitySystemGlobals.Get().GetGlobalCachedGameplayEffectContext();
                    MakeEffectContextInternal(handle, actorInfo, context);
                    
                    using var spec = AbilitySystemGlobals.Get().GetGlobalCachedGameplayEffectSpec();
                    spec.Initialize(costGameplayEffect, new GameplayEffectContextHandle(context), GetAbilityLevel(handle, actorInfo));
                    
                    //if (!abilitySystemComponent.CanApplyAttributeModifies(costGameplayEffect, GetAbilityLevel(handle, actorInfo), MakeEffectContextInternal(handle, actorInfo, context)))
                    if (!abilitySystemComponent.CanApplyAttributeModifies(spec))
                    {
                        relevantTags.Add(AbilitySystemGlobals.Get().GetActivateFailCostTag());
                        return false;
                    }
                }
            }
            
            return true;
        }

        protected void CommitExecute(GameplayAbilitySpecHandle handle, GameplayAbilityActorInfo actorInfo)
        {
            ApplyCooldown(handle, actorInfo);
            ApplyCost(handle, actorInfo);
        }

        protected ActiveGameplayEffectHandle ApplyCooldown(GameplayAbilitySpecHandle handle, GameplayAbilityActorInfo actorInfo)
        {
            if (cooldownGameplayEffect != null)
            {
                return ApplyGameplayEffectToOwner(handle, actorInfo, cooldownGameplayEffect, GetAbilityLevel(handle, actorInfo));
            }
            
            return ActiveGameplayEffectHandle.empty;
        }

        public float GetCooldownTimeRemaining(GameplayAbilityActorInfo actorInfo)
        {
            var abilitySystemComponent = actorInfo.abilitySystemComponent;
            if (abilitySystemComponent != null)
            {
                var tags = GetCooldownTags();
                var query = new GameplayEffectQuery();

                var expression = GameplayTagQueryExpressionPool.Get();
                expression.AnyTagsMatch();
                expression.AddTags(tags);

                var owningTagQuery = GameplayTagQueryPool.Get();
                owningTagQuery.Build(expression);

                query.owningTagQuery = owningTagQuery;
                GameplayTagQueryExpressionPool.Release(expression);

                var result = abilitySystemComponent.GetActiveGameplayEffectRemaining(query);
                GameplayTagQueryPool.Release(owningTagQuery);

                return result;
            }
        
            return 0;
        }

        private void ApplyCost(GameplayAbilitySpecHandle handle, GameplayAbilityActorInfo actorInfo)
        {
            if (costGameplayEffect != null)
            {
                using var context = AbilitySystemGlobals.Get().GetGlobalCachedGameplayEffectContext();
                MakeEffectContextInternal(handle, actorInfo, context);
                
                using var spec = AbilitySystemGlobals.Get().GetGlobalCachedGameplayEffectSpec();
                spec.Initialize(costGameplayEffect, new GameplayEffectContextHandle(context), GetAbilityLevel(handle, actorInfo));
                actorInfo.abilitySystemComponent.ApplyGameplayEffectSpecToSelf(spec);
            }
        }

        public void OnRemoveAbility(GameplayAbilityActorInfo actorInfo, GameplayAbilitySpec spec)
        {
            
        }

        private void SetCurrentActorInfo(GameplayAbilitySpecHandle handle, GameplayAbilityActorInfo actorInfo)
        {
            if (isInstance)
            {
                currentActorInfo = actorInfo;
                currentSpecHandle = handle;
            }
        }

        protected virtual void OnAvatarSet(GameplayAbilityActorInfo actorInfo, GameplayAbilitySpec spec)
        {
            
        }

        public static GameplayAbility CreateInstance(GameplayAbility ability)
        {
            var instance = Instantiate(ability);
            instance.isInstance = true;
            return instance;
        }

        public bool CanActivateAbility(GameplayAbilitySpecHandle handle, GameplayAbilityActorInfo actorInfo, GameplayTagContainer? sourceTags, GameplayTagContainer? targetTags, ref GameplayTagContainer? relevantTags)
        {
            var actor = actorInfo.avatarActor;
            if (actor == null)
            {
                return false;
            }

            var abilitySystemComponent = actorInfo.abilitySystemComponent;
            if (abilitySystemComponent == null)
            {
                return false;
            }

            var spec = abilitySystemComponent.FindAbilitySpecFromHandle(handle);
            if (spec == null)
            {
                if (AbilitySystemLog.IsWarningAllowed())
                {
                    AbilitySystemLog.Warning("CanActivateAbility called with invalid Handle:{0}", handle.ToString());
                }
                
                return false;
            }

            var abilitySystemGlobals = AbilitySystemGlobals.Get();
            if (!abilitySystemGlobals.ShouldIgnoreAbilitySystemCooldowns() && !CheckCooldown(handle, actorInfo, ref relevantTags))
            {
                return false;
            }

            if (!abilitySystemGlobals.ShouldIgnoreAbilitySystemCosts() && !CheckCost(handle, actorInfo, ref relevantTags))
            {
                return false;
            }

            if (!DoesAbilitySatisfyTagRequirements(abilitySystemComponent, sourceTags, targetTags, ref relevantTags))
            {
                return false;
            }
            
            return true;
        }

        public bool DoesAbilitySatisfyTagRequirements(AbilitySystemComponent abilitySystemComponent)
        {
            GameplayTagContainer? relevantTags = null;
            return DoesAbilitySatisfyTagRequirements(abilitySystemComponent, null, null, ref relevantTags);
        }

        public virtual bool DoesAbilitySatisfyTagRequirements(AbilitySystemComponent abilitySystemComponent, GameplayTagContainer? sourceTags, GameplayTagContainer? targetTags, ref GameplayTagContainer? relevantTags)
        {
            var blocked = false;
            var missed = false;

            if (abilitySystemComponent.AreAbilityTagsBlocked(abilityTags))
            {
                blocked = true;
            }

            if (!activationBlockedTags.IsEmpty || !activationRequiredTags.IsEmpty)
            {
                //using var ownerTags = GameplayTagContainerPool.Get();
                //abilitySystemComponent.GetOwnedGameplayTags(ref tags);
                //ownerTags.CopyFrom(abilitySystemComponent.GetOwnedGameplayTags());

                var ownerTags = abilitySystemComponent.GetOwnedGameplayTags();
                if (ownerTags.HasAny(activationBlockedTags))
                {
                    blocked = true;
                }

                if (!ownerTags.HasAll(activationRequiredTags))
                {
                    missed = true;
                }

                //GameplayTagContainerPool.Release(tags);
            }

            if (sourceTags.HasValue)
            {
                if (!sourceBlockedTags.IsEmpty || !sourceRequiredTags.IsEmpty)
                {
                    var tags = sourceTags.Value;
                    if (tags.HasAny(sourceBlockedTags))
                    {
                        blocked = true;
                    }

                    if (!tags.HasAll(sourceRequiredTags))
                    {
                        missed = true;
                    }
                }
            }

            if (targetTags.HasValue)
            {
                if (!targetBlockedTags.IsEmpty || !targetRequiredTags.IsEmpty)
                {
                    var tags = targetTags.Value;
                    if (tags.HasAny(targetBlockedTags))
                    {
                        blocked = true;
                    }

                    if (!tags.HasAll(targetRequiredTags))
                    {
                        missed = true;
                    }
                }
            }
            
            if (blocked)
            {
                relevantTags.Add(AbilitySystemGlobals.Get().GetActivateFailTagsBlockedTag());
                return false;
            }

            if (missed)
            {
                relevantTags.Add(AbilitySystemGlobals.Get().GetActivateFailTagsMissingTag());
                return false;
            }
            
            return true;
        }

        public void EndAbility(GameplayAbilitySpecHandle handle, GameplayAbilityActorInfo actorInfo, bool wasCancelled = false)
        {
            if (!IsEndAbilityValid(handle, actorInfo))
            {
                return;
            }

            if (instancingPolicy != GameplayAbilityInstancingPolicy.NonInstanced)
            {
                isAbilityEnding = true;
            }

            OnEndAbility(handle, actorInfo, wasCancelled);

            if (onGameplayAbilityEndedEvent != null)
            {
                onGameplayAbilityEndedEvent.Invoke(this);
            }

            if (onGameplayAbilityEndedWithDataEvent != null)
            {
                var data = new AbilityEndedData
                {
                    ability = this,
                    handle = handle,
                    wasCancelled = wasCancelled
                };
                
                onGameplayAbilityEndedWithDataEvent.Invoke(data);
            }
            
            if (instancingPolicy != GameplayAbilityInstancingPolicy.NonInstanced)
            {
                isActive = false;
                isAbilityEnding = false;
            }

            if (activeTasks != null)
            {
                for (var i = activeTasks.Count - 1; i >= 0; i--)
                {
                    activeTasks[i].EndTask();
                }
            }
            
            var abilitySystemComponent = actorInfo.abilitySystemComponent;
            if (abilitySystemComponent != null)
            {
                abilitySystemComponent.RemoveLooseGameplayTags(activationOwnedTags);

                if (CanBeCanceled())
                {
                    abilitySystemComponent.HandleChangeAbilityCanBeCanceled(abilityTags, this, false);
                }
                
                if (IsBlockingOtherAbilities())
                {
                    // If we're still blocking other abilities, cancel now
                    abilitySystemComponent.ApplyAbilityBlockTags(blockAbilitiesWithTag, false);
                }

                abilitySystemComponent.NotifyAbilityEnded(handle, this, wasCancelled);
            }
        }

        protected virtual void OnEndAbility(GameplayAbilitySpecHandle handle, GameplayAbilityActorInfo actorInfo, bool wasCancelled)
        {
            
        }

        [MethodImpl((MethodImplOptions)256)]
        internal void EndAbilityInstance()
        {
            if (isInstance)
            {
                EndAbility(currentSpecHandle, currentActorInfo);
            }
        }

        private bool IsEndAbilityValid(GameplayAbilitySpecHandle handle, GameplayAbilityActorInfo actorInfo)
        {
            if ((isActive == false || isAbilityEnding) && instancingPolicy != GameplayAbilityInstancingPolicy.NonInstanced)
            {
                if (AbilitySystemLog.IsDebugAllowed())
                {
                    AbilitySystemLog.Debug("IsEndAbilityValid returning false on Ability {0} due to EndAbility being called multiple times", name);
                }
                
                return false;
            }

            // check if ability has valid owner
            AbilitySystemComponent abilitySystemComponent;
            if (actorInfo == null)
            {
                abilitySystemComponent = null;
            }
            else
            {
                abilitySystemComponent = actorInfo.abilitySystemComponent;
            }
            
            if (abilitySystemComponent == null)
            {
                if (AbilitySystemLog.IsDebugAllowed())
                {
                    AbilitySystemLog.Debug("IsEndAbilityValid returning false on Ability {0} due to AbilitySystemComponent being invalid", name);
                }
                
                return false;
            }

            // check to see if this is an NonInstanced or if the ability is active.
            var spec = abilitySystemComponent.FindAbilitySpecFromHandle(handle);
            bool isSpecActive;
            if (spec == null)
            {
                isSpecActive = IsActive();
            }
            else
            {
                isSpecActive = spec.IsActive();
            }

            if (!isSpecActive)
            {
                if (AbilitySystemLog.IsDebugAllowed())
                {
                    AbilitySystemLog.Debug("IsEndAbilityValid returning false on Ability {0} due spec not being active", name);
                }
                
                return false;
            }

            return true;
        }
        
        public GameplayEffectContextHandle MakeEffectContext(GameplayAbilitySpecHandle handle, GameplayAbilityActorInfo actorInfo)
        {
            if (actorInfo == null)
            {
                return GameplayEffectContextHandle.empty;
            }

            //var context = actorInfo.abilitySystemComponent.MakeEffectContext();
            var context = AbilitySystemGlobals.Get().AllocGameplayEffectContext();
            if (context != null)
            {
                return MakeEffectContextInternal(handle, actorInfo, context);
            }

            return GameplayEffectContextHandle.empty;
        }

        private GameplayEffectContextHandle MakeEffectContextInternal(GameplayAbilitySpecHandle handle, GameplayAbilityActorInfo actorInfo, GameplayEffectContext context)
        {
            context.AddInstigator(actorInfo.ownerActor, actorInfo.avatarActor);
            context.SetAbility(this);

            var spec = actorInfo.abilitySystemComponent.FindAbilitySpecFromHandle(handle);
            if (spec != null)
            {
                context.SetSource(spec.source);
            }

            return new GameplayEffectContextHandle(context);
        }

        public GameplayEffectSpecHandle MakeOutgoingGameplayEffectSpec(GameplayAbilitySpecHandle handle, GameplayAbilityActorInfo actorInfo, GameplayEffect gameplayEffect, int level, int stacks = 1)
        {
            if (actorInfo == null)
            {
                return GameplayEffectSpecHandle.empty;
            }

            var effectSpecHandle = actorInfo.abilitySystemComponent.MakeOutgoingSpec(gameplayEffect, level, MakeEffectContext(handle, actorInfo), stacks);
            if (effectSpecHandle.IsValid())
            {
                var abilitySpec = actorInfo.abilitySystemComponent.FindAbilitySpecFromHandle(handle);
                ApplyAbilityTagsToGameplayEffectSpec(effectSpecHandle.Get(), abilitySpec);
            }

            return effectSpecHandle;
        }

        private void ApplyAbilityTagsToGameplayEffectSpec(GameplayEffectSpec effectSpec, GameplayAbilitySpec abilitySpec)
        {
            effectSpec.capturedSourceTags.AddSpecTags(abilityTags);
            if (abilitySpec != null)
            {
                effectSpec.capturedSourceTags.AddSpecTags(abilitySpec.dynamicAbilityTags);
                if (abilitySpec.source is IGameplayTagAssetInterface gameplayTagAssetInterface)
                {
                    var tags = GameplayTagContainerPool.Get();
                    gameplayTagAssetInterface.GetOwnedGameplayTags(ref tags);
                    effectSpec.capturedSourceTags.AddSpecTags(tags);
                    GameplayTagContainerPool.Release(tags);
                }
                
                effectSpec.MergeSetByCallerMagnitudes(abilitySpec.GetSetByCallerTagMagnitudes());
            }
        }

        protected ActiveGameplayEffectHandle ApplyGameplayEffectToOwner(GameplayAbilitySpecHandle handle, GameplayAbilityActorInfo actorInfo, GameplayEffect gameplayEffect, int level, int stacks = 1)
        {
            if (gameplayEffect != null)
            {
                var specHandle = MakeOutgoingGameplayEffectSpec(handle, actorInfo, gameplayEffect, level, stacks);
                if (specHandle.IsValid())
                {
                    return ApplyGameplayEffectToOwner(handle, actorInfo, specHandle);
                }
            }

            return ActiveGameplayEffectHandle.empty;
        }

        protected ActiveGameplayEffectHandle ApplyGameplayEffectToOwner(GameplayAbilitySpecHandle handle, GameplayAbilityActorInfo actorInfo, GameplayEffectSpecHandle effectSpecHandle)
        {
            if (effectSpecHandle.IsValid())
            {
                var abilitySystemComponent = actorInfo.abilitySystemComponent;
                return abilitySystemComponent.ApplyGameplayEffectSpecToSelf(effectSpecHandle.Get());
            }
            
            return ActiveGameplayEffectHandle.empty;
        }

        public ActiveGameplayEffectHandle ApplyGameplayEffectToTarget(GameplayAbilitySpecHandle handle, GameplayAbilityActorInfo actorInfo, AbilitySystemComponent target, GameplayEffect gameplayEffect, int level, int stacks = 1)
        {
            if (target != null && gameplayEffect != null)
            {
                var specHandle = MakeOutgoingGameplayEffectSpec(handle, actorInfo, gameplayEffect, level, stacks);
                if (specHandle.IsValid())
                {
                    return actorInfo.abilitySystemComponent.ApplyGameplayEffectSpecToTarget(specHandle.Get(), target);
                }
            }
            
            return ActiveGameplayEffectHandle.empty;
        }

        public void SendGameplayEvent(in GameplayEventData payload)
        {
            if (currentActorInfo != null)
            {
                var abilitySystemComponent = currentActorInfo.abilitySystemComponent;
                if (abilitySystemComponent != null)
                {
                    abilitySystemComponent.HandleGameplayEvent(in payload);
                }
            }
        }
        
        public bool CanBeCanceled()
        {
            if (instancingPolicy != GameplayAbilityInstancingPolicy.NonInstanced)
            {
                return isCancelable;
            }

            // Non instanced are always cancelable
            return true;
        }

        public void SetCanBeCanceled(bool canBeCanceled)
        {
            if (instancingPolicy != GameplayAbilityInstancingPolicy.NonInstanced && canBeCanceled != isCancelable)
            {
                isCancelable = canBeCanceled;

                var abilitySystemComponent = currentActorInfo.abilitySystemComponent;
                if (abilitySystemComponent != null)
                {
                    abilitySystemComponent.HandleChangeAbilityCanBeCanceled(abilityTags, this, canBeCanceled);
                }
            }
        }

        public bool IsActive()
        {
            if (instancingPolicy == GameplayAbilityInstancingPolicy.InstancedPerActor)
            {
                return isActive;
            }
            
            if (instancingPolicy == GameplayAbilityInstancingPolicy.NonInstanced)
            {
                if (AbilitySystemLog.IsWarningAllowed())
                {
                    AbilitySystemLog.Warning("GameplayAbility.IsActive() called on {0} NonInstanced ability, call IsActive on the Ability Spec instead", name);
                }
            }

            return this != null;
        }

        public void OnTaskActivated(AbilityTask task)
        {
            if (activeTasks == null)
            {
                activeTasks = ListPool<AbilityTask>.Get();
            }
            
            activeTasks.Add(task);
        }

        public void OnTaskDeactivated(AbilityTask task)
        {
            if (activeTasks != null)
            {
                activeTasks.Remove(task);
                if (activeTasks.Count == 0)
                {
                    ListPool<AbilityTask>.Release(activeTasks);
                    activeTasks = null;
                }
            }
        }

        [MethodImpl((MethodImplOptions)256)]
        public bool IsBlockingOtherAbilities()
        {
            if (instancingPolicy != GameplayAbilityInstancingPolicy.NonInstanced)
            {
                return isBlockingOtherAbilities;
            }

            return true;
        }

        public void SetShouldBlockOtherAbilities(bool shouldBlockOtherAbilities)
        {
            if (isActive && isBlockingOtherAbilities != shouldBlockOtherAbilities && instancingPolicy != GameplayAbilityInstancingPolicy.NonInstanced)
            {
                isBlockingOtherAbilities = shouldBlockOtherAbilities;
                var abilitySystemComponent = currentActorInfo.abilitySystemComponent;
                if (abilitySystemComponent != null)
                {
                    abilitySystemComponent.ApplyAbilityBlockTags(blockAbilitiesWithTag, isBlockingOtherAbilities);
                }
            }
        }

        [MethodImpl((MethodImplOptions)256)]
        public void SetMarkPendingKillOnAbilityEnd(bool markPendingKillOnAbilityEnd)
        {
            isMarkPendingKillOnAbilityEnd = markPendingKillOnAbilityEnd; 
        }

        [MethodImpl((MethodImplOptions)256)]
        public bool IsMarkPendingKillOnAbilityEnd()
        {
            return isMarkPendingKillOnAbilityEnd;
        }

        public Actor GetOwningActorFromActorInfo()
        {
            if (!isInstance)
            {
                if (AbilitySystemLog.IsWarningAllowed())
                {
                    AbilitySystemLog.Warning("{0}: GetOwningActorFromActorInfo can not be called on a non-instanced ability", name);
                }
                
                return null;
            }
            
            if (currentActorInfo != null)
            {
                return currentActorInfo.ownerActor;
            }
            
            return null;
        }
        
        public Actor GetAvatarActorFromActorInfo()
        {
            if (!isInstance)
            {
                if (AbilitySystemLog.IsWarningAllowed())
                {
                    AbilitySystemLog.Warning("{0}: GetAvatarActorFromActorInfo can not be called on a non-instanced ability", name);
                }
                
                return null;
            }
            
            if (currentActorInfo != null)
            {
                return currentActorInfo.avatarActor;
            }
            
            return null;
        }

        public AbilitySystemComponent GetAbilitySystemComponentFromActorInfo()
        {
            if (!isInstance)
            {
                if (AbilitySystemLog.IsWarningAllowed())
                {
                    AbilitySystemLog.Warning("{0}: GetAbilitySystemComponentFromActorInfo can not be called on a non-instanced ability", name);
                }
                
                return null;
            }
            
            if (currentActorInfo != null)
            {
                return currentActorInfo.abilitySystemComponent;
            }
            
            return null;
        }

        public GameplayAbilityActorInfo GetCurrentActorInfo()
        {
            if (isInstance)
            {
                return currentActorInfo;
            }

            return null;
        }
        
        public GameplayAbilitySpecHandle GetCurrentAbilitySpecHandle()
        {
            if (isInstance)
            {
                return currentSpecHandle;
            }
            
            return GameplayAbilitySpecHandle.empty;
        }
        
        public GameplayAbilitySpec GetCurrentAbilitySpec()
        {
            if (isInstance)
            {
                var abilitySystemComponent = currentActorInfo.abilitySystemComponent;
                return abilitySystemComponent.FindAbilitySpecFromHandle(currentSpecHandle);
            }

            return null;
        }

        public object GetCurrentSource()
        {
            var spec = GetCurrentAbilitySpec();
            if (spec != null)
            {
                return spec.source;
            }

            return null;
        }

        [MethodImpl((MethodImplOptions)256)]
        public int GetAbilityLevel()
        {
            if (!isInstance)
            {
                return 1;
            }

            return GetAbilityLevel(currentSpecHandle, currentActorInfo);
        }

        [MethodImpl((MethodImplOptions)256)]
        public int GetAbilityLevel(GameplayAbilitySpecHandle handle, GameplayAbilityActorInfo actorInfo)
        {
            return AbilitySystemHelper.GetAbilityLevel(handle, actorInfo);
        }

        public void Dispose()
        {
            if (this != null)
            {
                Destroy(this);
            }
        }
    }
    
    public class GameplayAbilityTargetData
    {
        private static readonly GameplayAbilityTargetData emptyData = new GameplayAbilityTargetData();

        public static GameplayAbilityTargetData empty
        {
            [MethodImpl((MethodImplOptions)256)]
            get
            {
                return emptyData;
            }
        }

        public virtual void ApplyGameplayEffect(GameplayEffect gameplayEffect, GameplayEffectContextHandle context, int level, int stacks = 1, List<ActiveGameplayEffectHandle> appliedHandles = null)
        {
            if (!HasActor())
            {
                return;
            }

            using var spec = ReferencePool<GameplayEffectSpec>.Get();
            spec.Initialize(gameplayEffect, context, level);
            spec.SetStackCount(stacks);

            ApplyGameplayEffectSpec(spec, appliedHandles);

            ReferencePool<GameplayEffectSpec>.Release(spec);
        }

        protected virtual void ApplyGameplayEffectSpec(GameplayEffectSpec spec, List<ActiveGameplayEffectHandle> appliedHandles = null)
        {
            var actors = GetActors();
            if (actors == null)
            {
                return;
            }
            
            foreach (var actor in actors)
            {
                var targetComponent = AbilitySystemHelper.GetAbilitySystemComponentFromActor(actor);
                if (targetComponent == null)
                {
                    continue;
                }
                
                using var applySpec = ReferencePool<GameplayEffectSpec>.Get();
                var context = spec.GetContext().Duplicate();
                applySpec.CopyFrom(spec);
                applySpec.SetContext(context);
                
                AddTargetDataToContext(context);

                var handle = context.GetInstigatorAbilitySystemComponent().ApplyGameplayEffectSpecToTarget(applySpec, targetComponent);
                if (appliedHandles != null)
                {
                    appliedHandles.Add(handle);
                }
                
                ReferencePool<GameplayEffectSpec>.Release(spec);
            }
        }

        protected ActiveGameplayEffectHandle ApplyGameplayEffectSpecToTarget(Actor target, GameplayEffectSpec spec)
        {
            var targetComponent = AbilitySystemHelper.GetAbilitySystemComponentFromActor(target);
            if (targetComponent == null)
            {
                return ActiveGameplayEffectHandle.empty;
            }
                
            using var applySpec = ReferencePool<GameplayEffectSpec>.Get();
            var context = spec.GetContext().Duplicate();
            applySpec.CopyFrom(spec);
            applySpec.SetContext(context);
                
            AddTargetDataToContext(context);

            var handle = context.GetInstigatorAbilitySystemComponent().ApplyGameplayEffectSpecToTarget(applySpec, targetComponent);
            ReferencePool<GameplayEffectSpec>.Release(spec);

            return handle;
        }
        
        protected virtual void AddTargetDataToContext(GameplayEffectContextHandle context)
        {
            if (HasOrigin())
            {
                context.AddOrigin(GetOrigin());
            }
            
            if (HasEndPoint())
            {
                context.AddEndPoint(GetEndPoint());
            }

            if (HasHitResult())
            {
                context.AddHitResult(GetHitResult());
            }
        }

        public virtual bool HasOrigin()
        {
            return false;
        }

        public virtual Vector3 GetOrigin()
        {
            return Vector3.zero;
        }

        public virtual bool HasEndPoint()
        {
            return false;
        }

        public virtual Vector3 GetEndPoint()
        {
            return Vector3.zero;
        }

        public virtual bool HasHitResult()
        {
            return false;
        }

        public virtual RaycastHit GetHitResult()
        {
            return new RaycastHit();
        }

        public bool HasActor()
        {
            var actors = GetActors();
            return actors != null && actors.Count > 0;
        }
        
        public virtual List<Actor> GetActors()
        {
            return null;
        }
    }
    
    public struct GameplayAbilityTargetDataHandle
    {
        private List<GameplayAbilityTargetData> datas;

        public GameplayAbilityTargetDataHandle(GameplayAbilityTargetData data)
        {
            datas = new List<GameplayAbilityTargetData>(1) { data };
        }
        
        public GameplayAbilityTargetDataHandle(IEnumerable<GameplayAbilityTargetData> datas)
        {
            this.datas = new List<GameplayAbilityTargetData>(datas);
        }

        public int Num()
        {
            return datas != null ? datas.Count : 0;
        }

        public GameplayAbilityTargetData Get(int index)
        {
            return IsValid(index) ? datas[index] : GameplayAbilityTargetData.empty;
        }

        public void Add(GameplayAbilityTargetData data)
        {
            if (datas == null)
            {
                datas = new List<GameplayAbilityTargetData>(1);
            }

            datas.Add(data);
        }
        
        public void Append(GameplayAbilityTargetDataHandle other)
        {
            if (other.datas != null)
            {
                if (datas == null)
                {
                    datas = new List<GameplayAbilityTargetData>(other.datas);
                }
                else
                {
                    datas.AddRange(other.datas);
                }
            }
        }

        public bool IsValid(int index)
        {
            if (datas != null && index >= 0 && index < datas.Count)
            {
                return true;
            }
            
            return false;
        }

        public void Clear()
        {
            if (datas != null)
            {
                datas.Clear();
            }
        }
    }
}