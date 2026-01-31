using System;

namespace Framework.Core.Game
{
    [Flags]
    public enum ScrollDirtyType
    {
        None = 0,
        Refill = 1 << 0,
        Scroll = 1 << 1,
        Dimensions = 1 << 2,
        All = Refill | Scroll | Dimensions,
    }
}