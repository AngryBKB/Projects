using Framework.GameplayAbilities;
using Framework.GameplayTags;
using Framework.Gameplay;
using UnityEngine;

namespace Examples
{
    public delegate void CharacterLevelChangedDelegate(int newLevel, int oldLevel);
    
    public class RPGCharacter : Character, IAbilitySystemInterface
    {
        public bool isPlayer;
        public RPGCharacterAbilitySet abilitySet;
        
        [GameplayTagFilter(filter = "A.B")]
        public GameplayTagContainer gameplayTagContainer;

        private int level = 1;
        private GameplayAbilitySpecHandle[] abilitySpecHandles;
        private AbilitySystemComponent abilitySystemComponent;
        private RPGCharacterHealthComponent healthComponent;

        public event CharacterLevelChangedDelegate onCharacterLevelChangedEvent;

        private void Awake()
        {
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

            if (!isPlayer)
            {
                return;
            }
            
            if (Input.GetKeyDown(KeyCode.Q))
            {
                TryActivateAbility(0);
            }
            else if (Input.GetKeyDown(KeyCode.W))
            {
                TryActivateAbility(1);
            }
            else if (Input.GetKeyDown(KeyCode.E))
            {
                TryActivateAbility(2);
            }
            else if (Input.GetKeyDown(KeyCode.R))
            {
                TryActivateAbility(3);
            }
            
            //var data = new GameplayEventData(GameplayTag.RequestGameplayTag("A.B.C"), this, this);
            //AbilitySystemHelper.SendGameplayEventToActor(this, data);
            //abilitySystemComponent.HandleGameplayEvent(data);
            
            //if (Input.GetKeyDown(KeyCode.S))
            //{
                //var data = new GameplayEventData(GameplayTag.RequestGameplayTag("A.B.C"), this, this, 1);
                //AbilitySystemHelper.SendGameplayEventToActor(this,in data);
                //abilitySystemComponent.CancelAbility(gameplayAbilitySpecHandles[0]);
                //abilitySystemComponent.ClearAbility(gameplayAbilitySpecHandles[0]);
            //}

            if (Input.GetMouseButtonDown(0))
            {
                abilitySystemComponent.TargetConfirm();
            }
            else if (Input.GetMouseButtonDown(1))
            {
                abilitySystemComponent.TargetCancel();
            }
        }

        private void TryActivateAbility(int index)
        {
            if (index < 0 || index >= abilitySpecHandles.Length)
            {
                return;
            }
            
            abilitySystemComponent.TryActivateAbility(abilitySpecHandles[index]);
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
            //Log.Debug("{0}:{1}...{2}", name + nameof(OnAnyChange), t, count);
        }

        private void NewOrRemoved(GameplayTag t, int count)
        {
            //Log.Debug("{0}:{1}...{2}", name + nameof(NewOrRemoved), t, count);
        }

        private void GenericNewOrRemovedEvent(GameplayTag t, int count)
        {
            //Log.Debug("{0}:{1}...{2}", name + nameof(GenericNewOrRemovedEvent), t, count);
        }

        private void GenericAnyChange(GameplayTag t, int count)
        {
            //Log.Debug("{0}:{1}...{2}", name + nameof(GenericAnyChange), t, count);
        }

        private void OnGameplayAbilityEndedEvent(GameplayAbility ability)
        {
            //Log.Debug("{0}:{1}", ability.name, name + nameof(OnGameplayAbilityEndedEvent));
        }

        private void OnGameplayAbilityEndedWithDataEvent(AbilityEndedData data)
        {
            //Log.Debug("{0}:{1} {2}", data.ability.name, name + nameof(OnGameplayAbilityEndedWithDataEvent), data.wasCancelled);
        }

        private void OnGameplayAbilityCommittedEvent(GameplayAbility ability)
        {
            //Log.Debug("{0}:{1}", ability.name, name + nameof(OnGameplayAbilityCommittedEvent));
        }

        private void OnGameplayAbilityActivatedEvent(GameplayAbility ability)
        {
            //Log.Debug("{0}:{1}", ability.name, name + nameof(OnGameplayAbilityActivatedEvent));
        }

        private void OnGameplayAbilityFailedEvent(GameplayAbility ability, GameplayTagContainer failuerReason)
        {
            // Log.Debug("{0}:{1} {2}", ability.name, name + nameof(OnGameplayAbilityFailedEvent), failuerReason.Count);
            // foreach (var gt in failuerReason)
            // {
            //     Log.Debug(gt);
            // }
        }

        private void OnGameplayEventExplicityEvent(in GameplayEventData data)
        {
            //Log.Debug("{0}:{1}", name + nameof(OnGameplayEventExplicityEvent), data.eventTag.ToString());
        }

        private void OnGameplayEventTagContainerEvent(in GameplayEventData data)
        {
            //Log.Debug("{0}:{1}, {2}", name + nameof(OnGameplayEventTagContainerEvent), gt, data.eventTag.ToString());
        }
        
        private void OnGameplayAttributeValueChanged(in GameplayAttributeValueChangedData data)
        {
            //Log.Error("{0}:{1}  {2}  {3}", name + nameof(OnGameplayAttributeValueChanged), data.attribute.GetName(), data.oldValue, data.newValue);
        }

        private void OnAnyGameplayAttributeValueChanged(in GameplayAttribute attribute, in GameplayAttributeValueChangedData data)
        {
            //Log.Error("{0}:{1}  {2}  {3}", name + nameof(OnAnyGameplayAttributeValueChanged), data.attribute.GetName(), data.oldValue, data.newValue);
        }

        private void OnGameplayEffectImmunityBlock(GameplayEffectSpec spec, ActiveGameplayEffect immunityEffect)
        {
            //Log.Debug("{0}:{1} {2}", name + nameof(OnGameplayEffectImmunityBlock), spec.GetGameplayEffect().name, immunityEffect.spec.GetGameplayEffect().name);
        }

        private void OnActiveGameplayEffectAdded(ActiveGameplayEffect activeEffect)
        {
            //Log.Debug("{0}:{1}", name + nameof(OnActiveGameplayEffectAdded), activeEffect.spec.GetGameplayEffect().name);
        }
        
        private void OnActiveGameplayEffectRemoved(ActiveGameplayEffect activeEffect)
        {
            //Log.Debug("{0}:{1}", name + nameof(OnActiveGameplayEffectRemoved), activeEffect.spec.GetGameplayEffect().name);
        }
        
        private void OnActiveGameplayEffectStackCountChanged(ActiveGameplayEffect activeEffect, int newCount, int previousCount)
        {
            //Log.Debug("{0}:{1} {2} {3}", name + nameof(OnActiveGameplayEffectStackCountChanged), activeEffect.spec.GetGameplayEffect().name, newCount, previousCount);
        }

        private void OnActiveGameplayEffectTimeChanged(ActiveGameplayEffect activeEffect, float duration, float leftDuration)
        {
            //Log.Debug("{0}:{1} {2} {3}", name + nameof(OnActiveGameplayEffectTimeChanged), activeEffect.spec.GetGameplayEffect().name, duration, leftDuration);
        }

        public void OnActiveGameplayEffectInhibitionChanged(ActiveGameplayEffect activeEffect, bool isInhibited)
        {
            //Log.Debug("{0}:{1} {2}", name + nameof(OnActiveGameplayEffectInhibitionChanged), activeEffect.spec.GetGameplayEffect().name, isInhibited);
        }
    }
}