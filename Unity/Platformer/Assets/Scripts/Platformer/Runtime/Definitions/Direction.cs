using System;

namespace Platformer
{
    public enum Direction2
    {
        Left = -1,
        Right = 1,
    }

    [Flags]
    public enum Direction4
    {
        Up = 1,
        Down = 2,
        Left = 4,
        Right = 8,
    }

    [Flags]
    public enum Direction6
    {
        Up = 1,
        Down = 2,
        Left = 4,
        Right = 8,
        Forward = 16,
        Back = 32,
    }
}

