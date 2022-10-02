namespace Platformer.Common
{
    [System.Flags]
    public enum JumpBehaviour
    {
        CanJumpOnPlatform = 1 << 1,
        CanJumpOnAir = 1 << 2,
        CanJumpDownOnOneWayPlatform = 1 << 3,
        CanJumpWhenJumpFromOneWayPlatform = 1 << 4,
        Default = CanJumpOnPlatform | CanJumpOnAir | CanJumpDownOnOneWayPlatform | CanJumpWhenJumpFromOneWayPlatform
    }
}