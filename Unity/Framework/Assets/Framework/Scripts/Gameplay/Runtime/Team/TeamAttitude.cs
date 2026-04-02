namespace Framework.Gameplay
{
    [System.Flags]
    public enum TeamAttitude
    {
        Friendly = 1 << 0,
        Neutral = 1 << 1,
        Hostile = 1 << 2,
    }
}