using System.Collections;
using System.Collections.Generic;
using Examples.Cursor;
using Framework.Core;
using Framework.Core.Extension;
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

            loadedAsset = ListPool.Get<Asset>();
            
            var asset = Assets.current.LoadAsset<AbilitySystemGlobals>("ScriptableAssets/AbilitySystem/RPGAbilitySystemGlobals.asset");
            AddLoadedAsset(asset);

            var abilitySystemGlobals = (AbilitySystemGlobals)asset.asset;
            abilitySystemGlobals.GetGameplayCueManager().SetGameplayCueNotifyLoader(new GameplayCueNotifyLoader(this));
            AbilitySystemGlobals.Set(abilitySystemGlobals);

            asset = Assets.current.LoadAsset<RPGSystemGlobals>("ScriptableAssets/AbilitySystem/RPGSystemGlobals.asset");
            AddLoadedAsset(asset);
            
            var rpgSystemGlobals = (RPGSystemGlobals)asset.asset;
            RPGSystemGlobals.Set(rpgSystemGlobals);
            
            asset = Assets.current.LoadAsset<CursorDatas>("ScriptableAssets/AbilitySystem/CursorDatas.asset");
            AddLoadedAsset(asset);
            GameCursor.Instance.Init((CursorDatas)asset.asset);
            
            //todo
            sceneAsset = Assets.current.LoadScene("Scenes/Ability/Ability.unity") as SceneAsset;
            yield return sceneAsset;

            GameCursor.Instance.SetCursorType(CursorType.Default, true);
            
            yield return GameContext.ui.OpenUI(UIType.Battle);
            yield return FadeOut();
        }

        protected override void OnEscape(in UIEscapeEvent arg)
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
            
            GameCursor.Instance.Dispose();
            AbilitySystemGlobals.Get().Dispose();
            RPGSystemGlobals.Get().Dispose();

            foreach (var asset in loadedAsset)
            {
                asset.Release();
            }

            ListPool.Release(loadedAsset);
            loadedAsset = null;

            GameContext.ui.CloseAllUI(true);
            yield return Assets.current.UnloadScene("Scenes/Ability/Ability.unity");
            yield return base.Leave();
        }
    }
}