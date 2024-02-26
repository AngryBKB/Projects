using System.Collections;
using System.Collections.Generic;
using Framework.Core;
using Framework.Extention;
using Framework.GameplayAbilities;
using Framework.Pool;

namespace Examples
{
    public class BattleProcedure : ExampleProcedure
    {
        private SceneAsset sceneAsset;
        private List<Asset> loadedAsset;

        public override IEnumerator Enter()
        {
            yield return base.Enter();

            //todo
            sceneAsset = GameEntry.assets.LoadScene("Scenes/Ability/Scene1.unity") as SceneAsset;
            yield return sceneAsset;

            loadedAsset = ListPool<Asset>.Get();
            var asset = GameEntry.assets.LoadAsset<AbilitySystemGlobals>("ScriptableAssets/AbilitySystemGlobals.asset");
            loadedAsset.Add(asset);
            AbilitySystemGlobals.Set(asset.asset as AbilitySystemGlobals);
            
            //BattleManager.Instance.Init(1);
            yield return GameEntry.ui.OpenUI(UIType.Battle);
            yield return FadeOut();
        }

        protected override void OnEscape(params object[] args)
        {
        }

        public override IEnumerator Leave()
        {
            yield return FadeIn();
            
            AbilitySystemGlobals.Get().Dispose();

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