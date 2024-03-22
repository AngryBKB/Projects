using System;

namespace Framework.GameplayAbilities
{
    public interface IGameplayCueNotifyLoader
    {
        object LoadGameplayCueNotify(string gameplayCueNotifyPath);
        void LoadGameplayCueNotifyAsync(string gameplayCueNotifyPath, Action<object> onLoaded);
    }
}