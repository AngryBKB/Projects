using System;
using Framework.GameplayAbilities;
using Framework.GameplayTags;
using Framework.Logger;
using UnityEngine;

namespace Examples
{
    public class Hero : Actor, IAbilitySystemInterface
    {
        public bool isPlayer;
        public GameplayAbility[] gameplayAbilities;
        public GameplayEffect[] initializeGameplayEffects;
        
        [GameplayTagFilter(filter = "A.B")]
        public GameplayTagContainer gameplayTagContainer;

        private GameplayAbilitySpecHandle[] gameplayAbilitySpecHandles;
        private AbilitySystemComponent abilitySystemComponent;

        private void Awake()
        {
            abilitySystemComponent = GetComponent<AbilitySystemComponent>();
            abilitySystemComponent.AddAttributeSet(new RPGAttributeSet());
            abilitySystemComponent.InitAbilityActorInfo(this, this);
        }

        private void OnEnable()
        {
            abilitySystemComponent.RegisterGameplayTagEvent(GameplayTag.RequestGameplayTag("Ability"), GameplayTagEventType.NewOrRemoved, NewOrRemoved);
            abilitySystemComponent.RegisterGameplayTagEvent(GameplayTag.RequestGameplayTag("Ability"), GameplayTagEventType.AnyCountChange, OnAnyChange);
            abilitySystemComponent.RegisterGenericGameplayTagEvent(GameplayTagEventType.NewOrRemoved, GenericNewOrRemovedEvent);
            abilitySystemComponent.RegisterGenericGameplayTagEvent(GameplayTagEventType.AnyCountChange, GenericAnyChange);

            abilitySystemComponent.RegisterGameplayAbilityEndedEvent(OnGameplayAbilityEndedEvent);
            abilitySystemComponent.RegisterGameplayAbilityEndedWithDataEvent(OnGameplayAbilityEndedWithDataEvent);
            abilitySystemComponent.RegisterGameplayAbilityCommitedEvent(OnGameplayAbilityCommitedEvent);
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

        private void Start()
        {
            if (gameplayAbilities != null)
            {
                var count = gameplayAbilities.Length;
                if (count > 0)
                {
                    gameplayAbilitySpecHandles = new GameplayAbilitySpecHandle[count];
                    for (var i = 0; i < count; i++)
                    {
                        gameplayAbilitySpecHandles[i] = abilitySystemComponent.GiveAbility(new GameplayAbilitySpec(gameplayAbilities[i], 1, this));
                    }
                }
            }

            if (initializeGameplayEffects != null)
            {
                foreach (var gameplayEffect in initializeGameplayEffects)
                {
                    abilitySystemComponent.ApplyGameplayEffectToSelf(gameplayEffect, 1);
                }
            }
        }

        private void Update()
        {
            abilitySystemComponent.Tick(Time.deltaTime);

            if (!isPlayer)
            {
                return;
            }
            
            if (Input.GetKeyDown(KeyCode.Space) && gameplayAbilitySpecHandles != null)
            {
                abilitySystemComponent.TryActivateAbility(gameplayAbilitySpecHandles[0]);
                // var data = new GameplayEventData();
                // data.instigator = this;
                // data.target = this;
                // data.eventTag = GameplayTag.RequestGameplayTag("A.B.C");
                // data.eventMagnitude = 1;
                // AbilitySystemHelper.SendGameplayEventToActor(this, data.eventTag, data);
            }

            if (Input.GetKeyDown(KeyCode.S))
            {
                var data = new GameplayEventData(GameplayTag.RequestGameplayTag("A.B.C"), this, this, 1);
                AbilitySystemHelper.SendGameplayEventToActor(this,in data);
                //abilitySystemComponent.CancelAbility(gameplayAbilitySpecHandles[0]);
                //abilitySystemComponent.ClearAbility(gameplayAbilitySpecHandles[0]);
            }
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
            abilitySystemComponent.UnregisterGameplayAbilityCommitedEvent(OnGameplayAbilityCommitedEvent);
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

        private void OnGameplayAbilityCommitedEvent(GameplayAbility ability)
        {
            //Log.Debug("{0}:{1}", ability.name, name + nameof(OnGameplayAbilityCommitedEvent));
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

        private void OnGameplayEventTagContainerEvent(GameplayTag gt, in GameplayEventData data)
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