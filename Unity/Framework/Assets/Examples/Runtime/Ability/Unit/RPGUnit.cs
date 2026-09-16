using Framework.Gameplay;
using Framework.GameplayAbilities;
using Framework.GameplayTags;
using Framework.Logger;
using UnityEngine;

namespace Examples
{
    public delegate void UnitLevelChangedDelegate(int newLevel, int oldLevel);

    public abstract class RPGUnit :  Character, IAbilitySystemInterface, IGenericTeamInterface
    {
        [SerializeField]
        protected GenericTeamId teamId;
        
        [SerializeField]
        protected RPGUnitType unitType = RPGUnitType.None;

        [SerializeField]
        protected RPGUnitAbilitySet abilitySet;
        
        [SerializeField]
        protected Collider cachedCollider;
        
        [SerializeField]
        protected GameObject cachedModel;
        
        protected RPGAbilitySystemComponent abilitySystemComponent;
        protected RPGUnitHealthComponent healthComponent;
        protected GameplayAbilitySpecHandle[] abilitySpecHandles;
        private RPGUnitMovement movement;

        private int level;

        private GameplayAbilitySpecHandle currentActivateAbilityHandle = GameplayAbilitySpecHandle.empty;

        public event UnitLevelChangedDelegate onUnitLevelChangedEvent;

        public const int Layer = 10;
        public const int Mask = 1 << Layer;
        
        protected virtual void Awake()
        {
            gameObject.layer = Layer;
            cachedCollider.enabled = true;
            abilitySystemComponent = GetComponent<RPGAbilitySystemComponent>();
            healthComponent = GetComponent<RPGUnitHealthComponent>();
            movement = GetComponent<RPGUnitMovement>();

            healthComponent.onUnitStartDeathEvent += OnDeath;
            healthComponent.onUnitFinishDeathEvent += OnSpawn;
            
            Initialize();
        }

        protected virtual void Initialize()
        {
            abilitySystemComponent.AddAttributeSet(new RPGAttributeSet());
            abilitySystemComponent.InitAbilityActorInfo(this, this);
            abilitySet.InitializeFor(abilitySystemComponent, out abilitySpecHandles, out _, out _);

            healthComponent.InitializeWithAbilitySystem(abilitySystemComponent);

            movement.SetMovementSpeed(GetMovementSpeed());
            movement.SetTurnRate(GetTurnRate());
            OnExpChanged(abilitySystemComponent.GetAttributeValue(RPGAttributeSet.GetExpAttribute()));
        }
        
        protected virtual void OnEnable()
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
        
        protected virtual void OnDisable()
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
            
            abilitySystemComponent.UnregisterGameplayAbilityTargetingStart(OnGameplayAbilityTargetingStart);
            abilitySystemComponent.UnregisterGameplayAbilityTargetingEnd(OnGameplayAbilityTargetingEnd);
            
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
        
        private void Update()
        {
            abilitySystemComponent.Tick(Time.deltaTime);
        }
        
        private void LateUpdate()
        {
            movement.Move(Time.deltaTime);
        }
        
        public override void UnPossessed()
        {
            abilitySystemComponent.TargetCancel();
            currentActivateAbilityHandle = GameplayAbilitySpecHandle.empty;
            base.UnPossessed();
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
        
        public override Movement GetMovement()
        {
            return movement;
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

            if (onUnitLevelChangedEvent != null)
            {
                onUnitLevelChangedEvent.Invoke(level, oldLevel);
            }
            
            return true;
        }
        
        private void OnExpChanged(float value)
        {
            var newLevel = RPGSystemGlobals.Get().ExpToLevel(value);
            TrySetLevel(newLevel);
        }
        
        public RPGUnitHealthComponent GetHealthComponent()
        {
            return healthComponent;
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
        
        public void SetGenericTeamId(GenericTeamId newTeamId)
        {
            teamId = newTeamId;
        }

        public GenericTeamId GetGenericTeamId()
        {
            return teamId;
        }

        public RPGUnitType GetUnitType()
        {
            return unitType;
        }
        
        public Transform GetAuraAttachment()
        {
            return transform;
        }

        public GameplayAbilitySpecHandle[] GetAbilityHandles()
        {
            return abilitySpecHandles;
        }
        
        public AbilitySystemComponent GetAbilitySystemComponent()
        {
            return abilitySystemComponent;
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
        
        public void RegisterUnitLevelChangedEvent(UnitLevelChangedDelegate onUnitLevelChanged)
        {
            onUnitLevelChangedEvent += onUnitLevelChanged;
        }
        
        public void UnregisterUnitLevelChangedEvent(UnitLevelChangedDelegate onUnitLevelChanged)
        {
            onUnitLevelChangedEvent -= onUnitLevelChanged;
        }
        
        private void OnAnyChange(GameplayTag t, int count)
        {
            Log.DebugFormat("{0}_{1}:{2}...{3}", name, nameof(OnAnyChange), t, count);
        }

        private void NewOrRemoved(GameplayTag t, int count)
        {
            Log.DebugFormat("{0}_{1}:{2}...{3}", name, nameof(NewOrRemoved), t, count);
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
            movement.SetMovementSpeed(value);
        }

        private void OnGameplayAttributeTurnRateValueChanged(in GameplayAttributeValueChangedData data)
        {
            OnTurnRateChanged(data.newValue);
            Log.DebugFormat("{0}_{1}:{2}  {3}  {4}", name, nameof(OnGameplayAttributeTurnRateValueChanged), data.attribute.GetName(), data.oldValue, data.newValue);
        }
        
        private void OnTurnRateChanged(float value)
        {
            movement.SetTurnRate(value);
        }

        private void OnGameplayAttributeExpValueChanged(in GameplayAttributeValueChangedData data)
        {
            OnExpChanged(data.newValue);
            Log.DebugFormat("{0}_{1}:{2}  {3}  {4}", name, nameof(OnGameplayAttributeExpValueChanged), data.attribute.GetName(), data.oldValue, data.newValue);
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
        
        private void OnBlockedMoveTagChange(GameplayTag _, int count)
        {
            var isBlocked = count > 0 || abilitySystemComponent.HasAnyMatchingGameplayTags(RPGSystemGlobals.Get().GetBlockMoveTags());
            movement.SetBlockMovement(isBlocked);
            Log.DebugFormat("{0}_{1}:{2}", name, nameof(OnBlockedMoveTagChange), isBlocked);
        }
        
        private void OnBlockedTurnTagChange(GameplayTag _, int count)
        {
            var isBlocked = count > 0 || abilitySystemComponent.HasAnyMatchingGameplayTags(RPGSystemGlobals.Get().GetBlockTurnTags());
            movement.SetBlockTurn(isBlocked);
            
            Log.DebugFormat("{0}_{1}:{2}", name, nameof(OnBlockedTurnTagChange), isBlocked);
        }
    }
}