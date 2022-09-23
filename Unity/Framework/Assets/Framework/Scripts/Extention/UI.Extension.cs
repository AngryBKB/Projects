using System;
using Framework.Core;

namespace Framework.Extention
{
    public static class UIExtension
    {
        public static void SendMessage(this UI ui, Enum to, object arg)
        {
            GameEntry.ui.SendMessage(to.GetHashCode(), arg, ui.id);
        }
    }
}