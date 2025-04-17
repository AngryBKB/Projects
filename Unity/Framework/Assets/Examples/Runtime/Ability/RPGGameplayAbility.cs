using Framework.GameplayAbilities;
using UnityEngine;

namespace Examples
{
    public abstract class RPGGameplayAbility : GameplayAbility
    {
        [Header("Activation")]
        public RPGAbilityActivationPolicy activationPolicy = RPGAbilityActivationPolicy.None;
        
        [Header("UI")]
        public string abilityName;
        public string description;
        public Sprite sprite;

        protected override void OnAvatarSet(GameplayAbilityActorInfo actorInfo, GameplayAbilitySpec spec)
        {
            base.OnAvatarSet(actorInfo, spec);
            if (activationPolicy == RPGAbilityActivationPolicy.OnSpawn && !spec.IsActive())
            {
                actorInfo.abilitySystemComponent.TryActivateAbility(spec.handle);
            }
        }

        protected override void OnDestroyFromInstance()
        {
            base.OnDestroyFromInstance();
            Clear();
        }
    }
}