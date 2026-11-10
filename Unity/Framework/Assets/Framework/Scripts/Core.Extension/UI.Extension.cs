using System;
using Framework.Core.Game;

namespace Framework.Core.Extension
{
    public static partial class Extensions
    {
        public static void SendMessage(this UI ui, Enum to, object arg)
        {
            GameContext.ui.SendMessage(to.GetHashCode(), arg, ui.id);
        }
    }
}