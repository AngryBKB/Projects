namespace Framework.GameplayAbilities
{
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