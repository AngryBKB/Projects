namespace Framework.GameplayAbilities
{
    /** Describes how the targeting information is confirmed */
    public enum GameplayTargetingConfirmationType
    {
        /** The targeting happens instantly without special logic or user input deciding when to 'fire' */
        Instant,

        /** The targeting happens when the user confirms the targeting */
        UserConfirmed,

        /** The GameplayTargeting Ability is responsible for deciding when the targeting data is ready. Not supported by all TargetingActors */
        Custom,

        /** The GameplayTargeting Ability is responsible for deciding when the targeting data is ready. Not supported by all TargetingActors. Should not destroy upon data production */
        CustomMulti,
    }
}