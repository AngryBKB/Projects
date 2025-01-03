using System.Collections;
using System.Collections.Generic;
using Framework.Core;
using Framework.Core.Extention;
using Framework.GameplayAbilities;
using Framework.Pool;
using Framework.Core.Game;

namespace Examples
{
    public class BattleProcedure : ExampleProcedure
    {
        private SceneAsset sceneAsset;
        private List<Asset> loadedAsset;

        public override IEnumerator Enter()
        {
            yield return base.Enter();
            
            loadedAsset = ListPool<Asset>.Get();

            var asset = Assets.current.LoadAsset<AbilitySystemGlobals>("ScriptableAssets/AbilitySystemGlobals.asset");
            AddLoadedAsset(asset);

            var abilitySystemGlobals = (AbilitySystemGlobals)asset.asset;
            abilitySystemGlobals.GetGameplayCueManager().SetGameplayCueNotifyLoader(new GameplayCueNotifyLoader(this));
            AbilitySystemGlobals.Set(abilitySystemGlobals);
            
            asset = Assets.current.LoadAsset<RPGSystemGlobals>("ScriptableAssets/RPGSystemGlobals.asset");
            AddLoadedAsset(asset);
            
            //todo
            sceneAsset = Assets.current.LoadScene("Scenes/Ability/Scene1.unity") as SceneAsset;
            yield return sceneAsset;
            
            var rpgSystemGlobals = (RPGSystemGlobals)asset.asset;
            RPGSystemGlobals.Set(rpgSystemGlobals);

            //BattleManager.Instance.Init(1);
            yield return GameEntry.ui.OpenUI(UIType.Battle);
            yield return FadeOut();
        }

        protected override void OnEscape(params object[] args)
        {
        }

        public void AddLoadedAsset(Asset asset)
        {
            if (loadedAsset.Contains(asset))
            {
                asset.Release();
                return;
            }
            
            loadedAsset.Add(asset);
        }

        public override IEnumerator Leave()
        {
            yield return FadeIn();
            
            AbilitySystemGlobals.Get().Dispose();
            RPGSystemGlobals.Get().Dispose();

            foreach (var asset in loadedAsset)
            {
                asset.Release();
            }

            ListPool<Asset>.Release(loadedAsset);
            loadedAsset = null;

            //BattleManager.Instance.Dispose();
            GameEntry.ui.CloseAllUI(true);
            yield return sceneAsset.UnloadAsync();
            yield return base.Leave();
        }
    }
}