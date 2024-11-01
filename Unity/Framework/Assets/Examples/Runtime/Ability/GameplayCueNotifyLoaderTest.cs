#if UNITY_EDITOR
using System;
using Framework.GameplayAbilities;

namespace Examples
{
    public class GameplayCueNotifyLoaderTest : IGameplayCueNotifyLoader
    {
        public object LoadGameplayCueNotify(string gameplayCueNotifyPath)
        {
            return UnityEditor.AssetDatabase.LoadMainAssetAtPath("Assets/Contents/" + gameplayCueNotifyPath);
        }

        public void LoadGameplayCueNotifyAsync(string gameplayCueNotifyPath, Action<object> onLoaded)
        {
            var asset = UnityEditor.AssetDatabase.LoadMainAssetAtPath("Assets/Contents/" + gameplayCueNotifyPath);
            onLoaded.Invoke(asset);
        }
    }
}
#endif