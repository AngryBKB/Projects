using System;
using Framework.Core;
using Framework.GameplayAbilities;

namespace Examples
{
    public class GameplayCueNotifyLoader : IGameplayCueNotifyLoader
    {
        private readonly BattleProcedure procedure;

        public GameplayCueNotifyLoader(BattleProcedure procedure)
        {
            this.procedure = procedure;
        }
        
        public object LoadGameplayCueNotify(string gameplayCueNotifyPath)
        {
            var asset = GameEntry.assets.LoadAsset(gameplayCueNotifyPath);
            procedure.AddLoadedAsset(asset);
            return asset.asset;
        }

        public void LoadGameplayCueNotifyAsync(string gameplayCueNotifyPath, Action<object> onLoaded)
        {
            var asset = GameEntry.assets.LoadAssetAsync(gameplayCueNotifyPath);
            procedure.AddLoadedAsset(asset);

            asset.OnComplete += _ => onLoaded.Invoke(asset.asset);
        }
    }
}