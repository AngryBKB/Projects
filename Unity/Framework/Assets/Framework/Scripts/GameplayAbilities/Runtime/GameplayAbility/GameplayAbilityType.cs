using System;
using Framework.Gameplay;
using Framework.GameplayTags;
using UnityEngine;

namespace Framework.GameplayAbilities
{
    /// <summary> 
    ///	How the ability is instanced when executed. This limits what an ability can do in its implementation. For example, a NonInstanced
    ///  Ability cannot have state. It is probably unsafe for an InstancedPerActor ability to have latent actions, etc.
    /// </summary>
    public enum GameplayAbilityInstancingPolicy
    {
        // This ability is never instanced. Anything that executes the ability is operating on the CDO.
        NonInstanced,

        // Each actor gets their own instance of this ability. State can be saved, replication is possible.
        InstancedPerActor,

        // We instance this ability each time it is executed. Replication possible but not recommended.
        InstancedPerExecution,
    }

    /// <summary>
    /// Structure that defines how an ability will be triggered by external events 
    /// </summary>
    [Serializable]
    public struct AbilityTriggerData
    {
        [Tooltip("The tag to respond to")]
        public GameplayTag triggerTag;
        
        [Tooltip("The type of trigger to respond to")]
        public GameplayAbilityTriggerSource triggerSource;
    }
    
    /// <summary>
    /// Defines what type of trigger will activate the ability, paired to a tag
    /// </summary>
    public enum GameplayAbilityTriggerSource
    {
        // Triggered from a gameplay event, will come with payload
        GameplayEvent,

        // Triggered if the ability's owner gets a tag added, triggered once whenever it's added
        OwnedTagAdded,

        // Triggered if the ability's owner gets tag added, removed when the tag is removed
        OwnedTagPresent,
    }
    
    public class GameplayAbilityActorInfo
    {
        public Actor ownerActor;
        public Actor avatarActor;
        public AbilitySystemComponent abilitySystemComponent;

        public void InitFromActor(Actor inOwnerActor, Actor inAvatarActor, AbilitySystemComponent inAbilitySystemComponent)
        {
            ownerActor = inOwnerActor;
            avatarActor = inAvatarActor;
            abilitySystemComponent = inAbilitySystemComponent;
        }
    }
}