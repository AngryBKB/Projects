namespace Platformer
{
    public enum Direction2
    {
        Left = -1,
        Right = 1
    }

    [System.Flags]
    public enum Direction4
    {
        Up = 1,
        Down = 2,
        Left = 4,
        Right = 8,
    }
}

