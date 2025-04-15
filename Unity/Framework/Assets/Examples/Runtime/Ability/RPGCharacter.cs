using Framework.GameplayAbilities;
using Framework.GameplayTags;
using Framework.Gameplay;
using Framework.Logger;
using UnityEngine;

namespace Examples
{
    public delegate void CharacterLevelChangedDelegate(int newLevel, int oldLevel);
    
    [DefaultExecutionOrder(-1)]
    public class RPGCharacter : Character, IAbilitySystemInterface
    {
        public RPGCharacterAbilitySet abilitySet;
        public Collider cachedCollider;
        public GameObject cachedModel;
        
        [GameplayTagFilter(filter = "A.B")]
        public GameplayTagContainer gameplayTagContainer;

        private int level = 1;
        private GameplayAbilitySpecHandle[] abilitySpecHandles;
        private AbilitySystemComponent abilitySystemComponent;
        private RPGCharacterHealthComponent healthComponent;
        private Transform cachedTransform;
        private Quaternion targetRotation = Quaternion.identity;

        private GameplayAbilitySpecHandle currentActivateAbilityHandle = GameplayAbilitySpecHandle.empty;
        
        public event CharacterLevelChangedDelegate onCharacterLevelChangedEvent;

        private void Awake()
        {
            cachedTransform = transform;
            cachedCollider.enabled = true;
            
            abilitySystemComponent = GetComponent<AbilitySystemComponent>();
            healthComponent = GetComponent<RPGCharacterHealthComponent>();
            
            abilitySystemComponent.AddAttributeSet(new RPGAttributeSet());
            abilitySystemComponent.InitAbilityActorInfo(this, this);
            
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

            abilitySystemComponent.RegisterGameplayAttributeValueChangedEvent(RPGAttributeSet.GetHealthAttribute(), OnGameplayAttributeValueChanged);
            abilitySystemComponent.RegisterAnyGameplayAttributeValueChangedEvent(OnAnyGameplayAttributeValueChanged);
            abilitySystemComponent.RegisterGameplayEffectImmunityBlock(OnGameplayEffectImmunityBlock);
        
            abilitySystemComponent.RegisterActiveGameplayEffectAdded(OnActiveGameplayEffectAdded);
            abilitySystemComponent.RegisterActiveGameplayEffectRemoved(OnActiveGameplayEffectRemoved);
            abilitySystemComponent.RegisterActiveGameplayEffectStackCountChanged(OnActiveGameplayEffectStackCountChanged);
            abilitySystemComponent.RegisterActiveGameplayEffectTimeChanged(OnActiveGameplayEffectTimeChanged);
            abilitySystemComponent.RegisterActiveGameplayEffectInhibitionChanged(OnActiveGameplayEffectInhibitionChanged);
        }

        private void Update()
        {
            abilitySystemComponent.Tick(Time.deltaTime);
        }

        public void Move(Vector3 input)
        {
            var speed = GetSpeed();
            var position = cachedTransform.position + input * (speed * Time.deltaTime);

            if (Vector3.SqrMagnitude(input) > 0)
            {
                targetRotation = Quaternion.LookRotation(input, Vector3.up);
            }

            var currentRotation = Quaternion.RotateTowards(cachedTransform.rotation, targetRotation, 360f * Time.deltaTime);

            cachedTransform.SetPositionAndRotation(position, currentRotation);
        }
        
        public void TryActivateAbilityByIndex(int index)
        {
            if (index < 0 || index >= abilitySpecHandles.Length)
            {
                return;
            }

            var handle = abilitySpecHandles[index];
            if (currentActivateAbilityHandle != GameplayAbilitySpecHandle.empty)
            {
                if (handle == currentActivateAbilityHandle)
                {
                    return;
                }
                
                abilitySystemComponent.CancelAbility(currentActivateAbilityHandle);
                currentActivateAbilityHandle = GameplayAbilitySpecHandle.empty;
            }
            
            if (abilitySystemComponent.TryActivateAbility(handle))
            {
                currentActivateAbilityHandle = handle;
            }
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
            
            abilitySystemComponent.UnregisterGameplayAttributeValueChangedEvent(RPGAttributeSet.GetHealthAttribute(), OnGameplayAttributeValueChanged);
            abilitySystemComponent.UnregisterAnyGameplayAttributeValueChangedEvent(OnAnyGameplayAttributeValueChanged);
            abilitySystemComponent.UnregisterGameplayEffectImmunityBlock(OnGameplayEffectImmunityBlock);
            
            abilitySystemComponent.UnregisterActiveGameplayEffectAdded(OnActiveGameplayEffectAdded);
            abilitySystemComponent.UnregisterActiveGameplayEffectRemoved(OnActiveGameplayEffectRemoved);
            abilitySystemComponent.UnregisterActiveGameplayEffectStackCountChanged(OnActiveGameplayEffectStackCountChanged);
            abilitySystemComponent.UnregisterActiveGameplayEffectTimeChanged(OnActiveGameplayEffectTimeChanged);
            abilitySystemComponent.UnregisterActiveGameplayEffectInhibitionChanged(OnActiveGameplayEffectInhibitionChanged);
        }

        public int GetLevel()
        {
            return level;
        }

        public bool TrySetLevel(int newLevel)
        {
            if (level == newLevel)
            {
                return false;
            }

            var oldLevel = level;
            level = newLevel;

            if (onCharacterLevelChangedEvent != null)
            {
                onCharacterLevelChangedEvent.Invoke(level, oldLevel);
            }
            
            return true;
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

        public float GetSpeed()
        {
            return abilitySystemComponent.GetAttributeValue(RPGAttributeSet.GetSpeedAttribute());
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

        private void OnGameplayAbilityEndedWithDataEvent(AbilityEndedData data)
        {
            if (data.wasCancelled && currentActivateAbilityHandle == data.handle)
            {
                currentActivateAbilityHandle = GameplayAbilitySpecHandle.empty;
            }
            
            Log.DebugFormat("{0}_{1}:{2} {3}", name, nameof(OnGameplayAbilityEndedWithDataEvent), data.ability.name, data.wasCancelled);
        }

        private void OnGameplayAbilityCommittedEvent(GameplayAbilitySpecHandle handle, GameplayAbility ability)
        {
            if (currentActivateAbilityHandle == handle)
            {
                currentActivateAbilityHandle = GameplayAbilitySpecHandle.empty;
            }
            
            Log.DebugFormat("{0}_{1}:{2}", name, nameof(OnGameplayAbilityCommittedEvent), ability.name);
        }

        private void OnGameplayAbilityActivatedEvent(GameplayAbilitySpecHandle handle, GameplayAbility ability)
        {
            Log.DebugFormat("{0}_{1}:{2}", name, nameof(OnGameplayAbilityActivatedEvent), ability.name);
        }

        private void OnGameplayAbilityFailedEvent(GameplayAbility ability, GameplayTagContainer failuerReason)
        {
            Log.DebugFormat("{0}_{1}:{2} {3}", name, nameof(OnGameplayAbilityFailedEvent), ability.name, failuerReason.Count);
            foreach (var gt in failuerReason)
            {
                Log.Debug(gt);
            }
        }

        private void OnGameplayEventExplicityEvent(in GameplayEventData data)
        {
            Log.DebugFormat("{0}_{1}:{2}", name, nameof(OnGameplayEventExplicityEvent), data.eventTag.ToString());
        }

        private void OnGameplayEventTagContainerEvent(in GameplayEventData data)
        {
            Log.DebugFormat("{0}_{1}:{2}", name, nameof(OnGameplayEventTagContainerEvent), data.eventTag.ToString());
        }
        
        private void OnGameplayAttributeValueChanged(in GameplayAttributeValueChangedData data)
        {
            Log.DebugFormat("{0}_{1}:{2}  {3}  {4}", name, nameof(OnGameplayAttributeValueChanged), data.attribute.GetName(), data.oldValue, data.newValue);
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

        public void OnActiveGameplayEffectInhibitionChanged(ActiveGameplayEffect activeEffect, bool isInhibited)
        {
            Log.DebugFormat("{0}_{1}:{2} {3}", name, nameof(OnActiveGameplayEffectInhibitionChanged), activeEffect.spec.GetGameplayEffect().name, isInhibited);
        }
    }
}