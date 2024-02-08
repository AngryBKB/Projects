using Framework.GameplayAbilities;
using Framework.GameplayTags;
using UnityEngine;

namespace Examples
{
    public class Hero : Actor, IAbilitySystemInterface
    {
        public bool isPlayer;
        public GameplayAbility[] gameplayAbilities;
        public AttributeSet attributeSet;

        private GameplayAbilitySpecHandle[] gameplayAbilitySpecHandles;
        private AbilitySystemComponent abilitySystemComponent;

        private void Awake()
        {
            
            abilitySystemComponent = GetComponent<AbilitySystemComponent>();

            abilitySystemComponent.InitAbilityActorInfo(this, this);
            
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
        }

        private void OnEnable()
        {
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
                var data = new GameplayEventData();
                data.instigator = this;
                data.target = this;
                data.eventTag = GameplayTag.RequestGameplayTag("A.B.C");
                data.eventMagnitude = 1;
                AbilitySystemHelper.SendGameplayEventToActor(this, data.eventTag, data);
                //abilitySystemComponent.CancelAbility(gameplayAbilitySpecHandles[0]);
                //abilitySystemComponent.ClearAbility(gameplayAbilitySpecHandles[0]);
            }
        }

        public AbilitySystemComponent GetAbilitySystemComponent()
        {
            return abilitySystemComponent;
        }
    }
}