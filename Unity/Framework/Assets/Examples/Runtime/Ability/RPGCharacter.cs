using Framework.GameplayAbilities;
using Framework.GameplayTags;
using Framework.Gameplay;
using Framework.Logger;
using UnityEngine;

namespace Examples
{
    public delegate void CharacterLevelChangedDelegate(int newLevel, int oldLevel);

    public class RPGCharacter : Character, IAbilitySystemInterface, IGenericTeamInterface
    {
        public GenericTeamId teamId;
        public RPGCharacterAbilitySet abilitySet;
        public Collider cachedCollider;
        public GameObject cachedModel;
        
        [GameplayTagFilter(filter = "A.B")]
        public GameplayTagContainer gameplayTagContainer;

        private int level;
        private GameplayAbilitySpecHandle[] abilitySpecHandles;
        private RPGAbilitySystemComponent abilitySystemComponent;
        private RPGCharacterHealthComponent healthComponent;
        private RPGCharacterMovement rpgCharacterMovement;

        private GameplayAbilitySpecHandle currentActivateAbilityHandle = GameplayAbilitySpecHandle.empty;
        
        public event CharacterLevelChangedDelegate onCharacterLevelChangedEvent;

        private void Awake()
        {
            cachedCollider.enabled = true;
            rpgCharacterMovement = GetComponent<RPGCharacterMovement>();
            
            abilitySystemComponent = GetComponent<RPGAbilitySystemComponent>();
            healthComponent = GetComponent<RPGCharacterHealthComponent>();
            
            abilitySystemComponent.InitAbilityActorInfo(this, this);
            abilitySystemComponent.AddAttributeSet(new RPGAttributeSet());
            
            InitializeAbilitySystem();
        }

        private void InitializeAbilitySystem()
        {
            abilitySet.InitializeFor(abilitySystemComponent, out abilitySpecHandles, out _, out _);
            OnAbilitySystemInitialized();
        }

        private void OnAbilitySystemInitialized()
        {
            healthComponent.InitializeWithAbilitySystem(abilitySystemComponent);
            healthComponent.onCharacterStartDeathEvent += OnDeath;
            healthComponent.onCharacterFinishDeathEvent += OnSpawn;

            rpgCharacterMovement.SetMovementSpeed(GetMovementSpeed());
            rpgCharacterMovement.SetTurnRate(GetTurnRate());
            OnExpChanged(abilitySystemComponent.GetAttributeValue(RPGAttributeSet.GetExpAttribute()));
        }
        
        private void OnEnable()
        {
            abilitySystemComponent.RegisterGameplayTagEvent(RPGGameplayTags.Ability, GameplayTagEventType.NewOrRemoved, NewOrRemoved);
            abilitySystemComponent.RegisterGameplayTagEvent(RPGGameplayTags.Ability, GameplayTagEventType.AnyCountChange, OnAnyChange);
            abilitySystemComponent.RegisterGenericGameplayTagEvent(GameplayTagEventType.NewOrRemoved, GenericNewOrRemovedEvent);
            abilitySystemComponent.RegisterGenericGameplayTagEvent(GameplayTagEventType.AnyCountChange, GenericAnyChange);

            abilitySystemComponent.RegisterGameplayAbilityEndedEvent(OnGameplayAbilityEndedEvent);
            abilitySystemComponent.RegisterGameplayAbilityEndedWithDataEvent(OnGameplayAbilityEndedWithDataEvent);
            abilitySystemComponent.RegisterGameplayAbilityCommittedEvent(OnGameplayAbilityCommittedEvent);
            abilitySystemComponent.RegisterGameplayAbilityActivatedEvent(OnGameplayAbilityActivatedEvent);
            abilitySystemComponent.RegisterGameplayAbilityFailedEvent(OnGameplayAbilityFailedEvent);

            abilitySystemComponent.RegisterGameplayEventExplicityEvent(GameplayTag.RequestGameplayTag("A.B"), OnGameplayEventExplicityEvent);
            abilitySystemComponent.RegisterGameplayEventTagContainerEvent(gameplayTagContainer, OnGameplayEventTagContainerEvent);

            abilitySystemComponent.RegisterGameplayAttributeValueChangedEvent(RPGAttributeSet.GetHealthAttribute(), OnGameplayAttributeHealthValueChanged);
            abilitySystemComponent.RegisterGameplayAttributeValueChangedEvent(RPGAttributeSet.GetMovementSpeedAttribute(), OnGameplayAttributeMovementSpeedValueChanged);
            abilitySystemComponent.RegisterGameplayAttributeValueChangedEvent(RPGAttributeSet.GetTurnRateAttribute(), OnGameplayAttributeTurnRateValueChanged);
            abilitySystemComponent.RegisterGameplayAttributeValueChangedEvent(RPGAttributeSet.GetExpAttribute(), OnGameplayAttributeExpValueChanged);
            abilitySystemComponent.RegisterAnyGameplayAttributeValueChangedEvent(OnAnyGameplayAttributeValueChanged);
            abilitySystemComponent.RegisterGameplayEffectImmunityBlock(OnGameplayEffectImmunityBlock);
        
            abilitySystemComponent.RegisterActiveGameplayEffectAdded(OnActiveGameplayEffectAdded);
            abilitySystemComponent.RegisterActiveGameplayEffectRemoved(OnActiveGameplayEffectRemoved);
            abilitySystemComponent.RegisterActiveGameplayEffectStackCountChanged(OnActiveGameplayEffectStackCountChanged);
            abilitySystemComponent.RegisterActiveGameplayEffectTimeChanged(OnActiveGameplayEffectTimeChanged);
            abilitySystemComponent.RegisterActiveGameplayEffectInhibitionChanged(OnActiveGameplayEffectInhibitionChanged);
            
            abilitySystemComponent.RegisterGameplayAbilityTargetingStart(OnGameplayAbilityTargetingStart);
            abilitySystemComponent.RegisterGameplayAbilityTargetingEnd(OnGameplayAbilityTargetingEnd);

            var blockMoveTags = RPGSystemGlobals.Get().GetBlockMoveTags();
            foreach (var blockMoveTag in blockMoveTags)
            {
                abilitySystemComponent.RegisterGameplayTagEvent(blockMoveTag, GameplayTagEventType.NewOrRemoved, OnBlockedMoveTagChange);
            }
            
            var blockTurnTags = RPGSystemGlobals.Get().GetBlockTurnTags();
            foreach (var blockTurnTag in blockTurnTags)
            {
                abilitySystemComponent.RegisterGameplayTagEvent(blockTurnTag, GameplayTagEventType.NewOrRemoved, OnBlockedTurnTagChange);
            }
        }

        private void Update()
        {
            abilitySystemComponent.Tick(Time.deltaTime);
        }

        private void LateUpdate()
        {
            rpgCharacterMovement.Move(Time.deltaTime);
        }

        public void TryActivateAbilityByIndex(int index)
        {
            if (index < 0 || index >= abilitySpecHandles.Length)
            {
                return;
            }
            
            var handle = abilitySpecHandles[index];
            TryActivateAbility(handle);
        }

        public void TryActivateAbility(GameplayAbilitySpecHandle handle)
        {
            if (currentActivateAbilityHandle != GameplayAbilitySpecHandle.empty)
            {
                if (handle == currentActivateAbilityHandle)
                {
                    return;
                }
                
                abilitySystemComponent.TargetCancel();
                currentActivateAbilityHandle = GameplayAbilitySpecHandle.empty;
            }
            
            abilitySystemComponent.TryActivateAbility(handle);
        }

        public override void UnPossessed()
        {
            abilitySystemComponent.TargetCancel();
            currentActivateAbilityHandle = GameplayAbilitySpecHandle.empty;
            base.UnPossessed();
        }

        private void OnDeath()
        {
            cachedCollider.enabled = false;
            cachedModel.SetActive(false);
        }

        private void OnSpawn()
        {
            cachedCollider.enabled = true;
            cachedModel.SetActive(true);
        }

        public AbilitySystemComponent GetAbilitySystemComponent()
        {
            return abilitySystemComponent;
        }

        public override Movement GetMovement()
        {
            return rpgCharacterMovement;
        }

        private void OnDisable()
        {
            abilitySystemComponent.UnregisterGameplayTagEvent(GameplayTag.RequestGameplayTag("Ability"), GameplayTagEventType.NewOrRemoved, NewOrRemoved);
            abilitySystemComponent.UnregisterGameplayTagEvent(GameplayTag.RequestGameplayTag("Ability"), GameplayTagEventType.AnyCountChange, OnAnyChange);
            abilitySystemComponent.UnregisterGenericGameplayTagEvent(GameplayTagEventType.NewOrRemoved, GenericNewOrRemovedEvent);
            abilitySystemComponent.UnregisterGenericGameplayTagEvent(GameplayTagEventType.AnyCountChange, GenericAnyChange);
            
            abilitySystemComponent.UnregisterGameplayAbilityEndedEvent(OnGameplayAbilityEndedEvent);
            abilitySystemComponent.UnregisterGameplayAbilityEndedWithDataEvent(OnGameplayAbilityEndedWithDataEvent);
            abilitySystemComponent.UnregisterGameplayAbilityCommittedEvent(OnGameplayAbilityCommittedEvent);
            abilitySystemComponent.UnregisterGameplayAbilityActivatedEvent(OnGameplayAbilityActivatedEvent);
            abilitySystemComponent.UnregisterGameplayAbilityFailedEvent(OnGameplayAbilityFailedEvent);
            
            abilitySystemComponent.UnregisterGameplayEventExplicityEvent(GameplayTag.RequestGameplayTag("A.B"), OnGameplayEventExplicityEvent);
            abilitySystemComponent.UnregisterGameplayEventTagContainerEvent(gameplayTagContainer, OnGameplayEventTagContainerEvent);
            
            abilitySystemComponent.UnregisterGameplayAttributeValueChangedEvent(RPGAttributeSet.GetHealthAttribute(), OnGameplayAttributeHealthValueChanged);
            abilitySystemComponent.UnregisterGameplayAttributeValueChangedEvent(RPGAttributeSet.GetMovementSpeedAttribute(), OnGameplayAttributeMovementSpeedValueChanged);
            abilitySystemComponent.UnregisterGameplayAttributeValueChangedEvent(RPGAttributeSet.GetTurnRateAttribute(), OnGameplayAttributeTurnRateValueChanged);
            abilitySystemComponent.UnregisterGameplayAttributeValueChangedEvent(RPGAttributeSet.GetExpAttribute(), OnGameplayAttributeExpValueChanged);
            abilitySystemComponent.UnregisterAnyGameplayAttributeValueChangedEvent(OnAnyGameplayAttributeValueChanged);
            abilitySystemComponent.UnregisterGameplayEffectImmunityBlock(OnGameplayEffectImmunityBlock);
            
            abilitySystemComponent.UnregisterActiveGameplayEffectAdded(OnActiveGameplayEffectAdded);
            abilitySystemComponent.UnregisterActiveGameplayEffectRemoved(OnActiveGameplayEffectRemoved);
            abilitySystemComponent.UnregisterActiveGameplayEffectStackCountChanged(OnActiveGameplayEffectStackCountChanged);
            abilitySystemComponent.UnregisterActiveGameplayEffectTimeChanged(OnActiveGameplayEffectTimeChanged);
            abilitySystemComponent.UnregisterActiveGameplayEffectInhibitionChanged(OnActiveGameplayEffectInhibitionChanged);
            
            var blockedMoveTags = RPGSystemGlobals.Get().GetBlockMoveTags();
            foreach (var blockedMoveTag in blockedMoveTags)
            {
                abilitySystemComponent.UnregisterGameplayTagEvent(blockedMoveTag, GameplayTagEventType.NewOrRemoved, OnBlockedMoveTagChange);
            }
            
            var blockedTurnTags = RPGSystemGlobals.Get().GetBlockTurnTags();
            foreach (var blockedTurnTag in blockedTurnTags)
            {
                abilitySystemComponent.UnregisterGameplayTagEvent(blockedTurnTag, GameplayTagEventType.NewOrRemoved, OnBlockedTurnTagChange);
            }
        }

        public void SetGenericTeamId(GenericTeamId newTeamId)
        {
            teamId = newTeamId;
        }

        public GenericTeamId GetGenericTeamId()
        {
            return teamId;
        }

        public int GetLevel()
        {
            return level;
        }

        private bool TrySetLevel(int newLevel)
        {
            if (level == newLevel)
            {
                return false;
            }

            var oldLevel = level;
            level = newLevel;

            var parameters = new GameplayCueParameters();
            parameters.rawMagnitude = level;
            parameters.normalizedMagnitude = (float)level / RPGSystemGlobals.Get().GetMaxLevel();
            AbilitySystemGlobals.Get().GetGameplayCueManager().HandleGameplayCue(this, RPGGameplayTags.GameplayCue_LevelUp, GameplayCueEvent.Executed, in parameters);

            if (onCharacterLevelChangedEvent != null)
            {
                onCharacterLevelChangedEvent.Invoke(level, oldLevel);
            }
            
            return true;
        }

        public Transform GetAuraAttachment()
        {
            return transform;
        }

        public GameplayAbilitySpecHandle[] GetAbilityHandles()
        {
            return abilitySpecHandles;
        }

        public RPGCharacterHealthComponent GetHealthComponent()
        {
            return healthComponent;
        }

        public float GetHealth()
        {
            return abilitySystemComponent.GetAttributeValue(RPGAttributeSet.GetHealthAttribute());
        }

        public float GetMaxHealth()
        {
            return abilitySystemComponent.GetAttributeValue(RPGAttributeSet.GetMaxHealthAttribute());
        }
        
        public float GetMana()
        {
            return abilitySystemComponent.GetAttributeValue(RPGAttributeSet.GetManaAttribute());
        }
        
        public float GetMaxMana()
        {
            return abilitySystemComponent.GetAttributeValue(RPGAttributeSet.GetMaxManaAttribute());
        }

        public float GetPhysicalShield()
        {
            return abilitySystemComponent.GetAttributeValue(RPGAttributeSet.GetPhysicalShieldAttribute());
        }
        
        public float GetMaxPhysicalShield()
        {
            return abilitySystemComponent.GetAttributeValue(RPGAttributeSet.GetMaxPhysicalShieldAttribute());
        }
        
        public float GetMagicalShield()
        {
            return abilitySystemComponent.GetAttributeValue(RPGAttributeSet.GetMagicalShieldAttribute());
        }
        
        public float GetMaxMagicalShield()
        {
            return abilitySystemComponent.GetAttributeValue(RPGAttributeSet.GetMaxMagicalShieldAttribute());
        }

        public float GetMovementSpeed()
        {
            return abilitySystemComponent.GetAttributeValue(RPGAttributeSet.GetMovementSpeedAttribute());
        }

        public float GetTurnRate()
        {
            return abilitySystemComponent.GetAttributeValue(RPGAttributeSet.GetTurnRateAttribute());
        }

        public bool IsReincarnate()
        {
            return abilitySystemComponent.HasMatchingGameplayTag(RPGGameplayTags.Status_Reincarnate);
        }

        public void RegisterCharacterLevelChangedEvent(CharacterLevelChangedDelegate onCharacterLevelChanged)
        {
            onCharacterLevelChangedEvent += onCharacterLevelChanged;
        }
        
        public void UnregisterCharacterLevelChangedEvent(CharacterLevelChangedDelegate onCharacterLevelChanged)
        {
            onCharacterLevelChangedEvent -= onCharacterLevelChanged;
        }
        
        private void OnAnyChange(GameplayTag t, int count)
        {
            Log.DebugFormat("{0}_{1}:{2}...{3}", name, nameof(OnAnyChange), t, count);
        }

        private void NewOrRemoved(GameplayTag t, int count)
        {
            Log.DebugFormat("{0}_{1}:{2}...{3}", name, nameof(NewOrRemoved), t, count);
        }

        private void OnBlockedMoveTagChange(GameplayTag _, int count)
        {
            var isBlocked = count > 0 || abilitySystemComponent.HasAnyMatchingGameplayTags(RPGSystemGlobals.Get().GetBlockMoveTags());
            rpgCharacterMovement.SetBlockMovement(isBlocked);
            Log.DebugFormat("{0}_{1}:{2}", name, nameof(OnBlockedMoveTagChange), isBlocked);
        }
        
        private void OnBlockedTurnTagChange(GameplayTag _, int count)
        {
            var isBlocked = count > 0 || abilitySystemComponent.HasAnyMatchingGameplayTags(RPGSystemGlobals.Get().GetBlockTurnTags());
            rpgCharacterMovement.SetBlockTurn(isBlocked);
            
            Log.DebugFormat("{0}_{1}:{2}", name, nameof(OnBlockedTurnTagChange), isBlocked);
        }

        private void GenericNewOrRemovedEvent(GameplayTag t, int count)
        {
            Log.DebugFormat("{0}_{1}:{2}...{3}", name, nameof(GenericNewOrRemovedEvent), t, count);
        }

        private void GenericAnyChange(GameplayTag t, int count)
        {
            Log.DebugFormat("{0}_{1}:{2}...{3}", name, nameof(GenericAnyChange), t, count);
        }

        private void OnGameplayAbilityEndedEvent(GameplayAbilitySpecHandle handle, GameplayAbility ability)
        {
            Log.DebugFormat("{0}_{1}:{2}", name, nameof(OnGameplayAbilityEndedEvent), ability.name);
        }

        private void OnGameplayAbilityEndedWithDataEvent(in AbilityEndedData data)
        {
            Log.DebugFormat("{0}_{1}:{2} {3}", name, nameof(OnGameplayAbilityEndedWithDataEvent), data.ability.name, data.wasCancelled);
        }

        private void OnGameplayAbilityCommittedEvent(GameplayAbilitySpecHandle handle, GameplayAbility ability)
        {
            Log.DebugFormat("{0}_{1}:{2}", name, nameof(OnGameplayAbilityCommittedEvent), ability.name);
        }

        private void OnGameplayAbilityActivatedEvent(GameplayAbilitySpecHandle handle, GameplayAbility ability)
        {
            Log.DebugFormat("{0}_{1}:{2}", name, nameof(OnGameplayAbilityActivatedEvent), ability.name);
        }

        private void OnGameplayAbilityFailedEvent(GameplayAbility ability, GameplayTagContainer failuerReason)
        {
            Log.DebugFormat("{0}_{1}:{2} {3}", name, nameof(OnGameplayAbilityFailedEvent), ability.name, failuerReason);
            RPGTipsView.Instance.ShowTip(failuerReason);
        }

        private void OnGameplayEventExplicityEvent(in GameplayEventData data)
        {
            Log.DebugFormat("{0}_{1}:{2}", name, nameof(OnGameplayEventExplicityEvent), data.eventTag.ToString());
        }

        private void OnGameplayEventTagContainerEvent(in GameplayEventData data)
        {
            Log.DebugFormat("{0}_{1}:{2}", name, nameof(OnGameplayEventTagContainerEvent), data.eventTag.ToString());
        }
        
        private void OnGameplayAttributeHealthValueChanged(in GameplayAttributeValueChangedData data)
        {
            Log.DebugFormat("{0}_{1}:{2}  {3}  {4}", name, nameof(OnGameplayAttributeHealthValueChanged), data.attribute.GetName(), data.oldValue, data.newValue);
        }

        private void OnGameplayAttributeMovementSpeedValueChanged(in GameplayAttributeValueChangedData data)
        {
            OnMovementSpeedChanged(data.newValue);
            Log.DebugFormat("{0}_{1}:{2}  {3}  {4}", name, nameof(OnGameplayAttributeMovementSpeedValueChanged), data.attribute.GetName(), data.oldValue, data.newValue);
        }

        private void OnMovementSpeedChanged(float value)
        {
            rpgCharacterMovement.SetMovementSpeed(value);
        }

        private void OnGameplayAttributeTurnRateValueChanged(in GameplayAttributeValueChangedData data)
        {
            OnTurnRateChanged(data.newValue);
            Log.DebugFormat("{0}_{1}:{2}  {3}  {4}", name, nameof(OnGameplayAttributeTurnRateValueChanged), data.attribute.GetName(), data.oldValue, data.newValue);
        }

        private void OnTurnRateChanged(float value)
        {
            rpgCharacterMovement.SetTurnRate(value);
        }

        private void OnGameplayAttributeExpValueChanged(in GameplayAttributeValueChangedData data)
        {
            OnExpChanged(data.newValue);
            Log.DebugFormat("{0}_{1}:{2}  {3}  {4}", name, nameof(OnGameplayAttributeExpValueChanged), data.attribute.GetName(), data.oldValue, data.newValue);
        }

        private void OnExpChanged(float value)
        {
            var newLevel = RPGSystemGlobals.Get().ExpToLevel(value);
            TrySetLevel(newLevel);
        }

        private void OnAnyGameplayAttributeValueChanged(in GameplayAttribute attribute, in GameplayAttributeValueChangedData data)
        {
            Log.DebugFormat("{0}_{1}:{2}  {3}  {4}", name, nameof(OnAnyGameplayAttributeValueChanged), data.attribute.GetName(), data.oldValue, data.newValue);
        }

        private void OnGameplayEffectImmunityBlock(GameplayEffectSpec spec, ActiveGameplayEffect immunityEffect)
        {
            Log.DebugFormat("{0}_{1}:{2} {3}", name, nameof(OnGameplayEffectImmunityBlock), spec.GetGameplayEffect().name, immunityEffect.spec.GetGameplayEffect().name);
        }

        private void OnActiveGameplayEffectAdded(ActiveGameplayEffect activeEffect)
        {
            Log.DebugFormat("{0}_{1}:{2}", name, nameof(OnActiveGameplayEffectAdded), activeEffect.spec.GetGameplayEffect().name);
        }
        
        private void OnActiveGameplayEffectRemoved(ActiveGameplayEffect activeEffect)
        {
            Log.DebugFormat("{0}_{1}:{2}", name, nameof(OnActiveGameplayEffectRemoved), activeEffect.spec.GetGameplayEffect().name);
        }
        
        private void OnActiveGameplayEffectStackCountChanged(ActiveGameplayEffect activeEffect, int newCount, int previousCount)
        {
            Log.DebugFormat("{0}_{1}:{2} {3} {4}", name, nameof(OnActiveGameplayEffectStackCountChanged), activeEffect.spec.GetGameplayEffect().name, newCount, previousCount);
        }

        private void OnActiveGameplayEffectTimeChanged(ActiveGameplayEffect activeEffect, float duration, float leftDuration)
        {
            Log.DebugFormat("{0}_{1}:{2} {3} {4}", name, nameof(OnActiveGameplayEffectTimeChanged), activeEffect.spec.GetGameplayEffect().name, duration, leftDuration);
        }

        private void OnActiveGameplayEffectInhibitionChanged(ActiveGameplayEffect activeEffect, bool isInhibited)
        {
            Log.DebugFormat("{0}_{1}:{2} {3}", name, nameof(OnActiveGameplayEffectInhibitionChanged), activeEffect.spec.GetGameplayEffect().name, isInhibited);
        }

        private void OnGameplayAbilityTargetingStart(GameplayAbilitySpecHandle handle)
        {
            currentActivateAbilityHandle = handle;
            Log.DebugFormat("{0}_{1}:{2}", name, nameof(OnGameplayAbilityTargetingStart), handle);
        }
        
        private void OnGameplayAbilityTargetingEnd(GameplayAbilitySpecHandle handle)
        {
            currentActivateAbilityHandle = GameplayAbilitySpecHandle.empty;
            Log.DebugFormat("{0}_{1}:{2}", name, nameof(OnGameplayAbilityTargetingEnd), handle);
        }
    }
}