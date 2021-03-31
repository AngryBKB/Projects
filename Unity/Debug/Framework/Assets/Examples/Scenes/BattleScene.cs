using Cysharp.Threading.Tasks;
using Framework.Battle;
using Framework.Core;
using UnityEngine;
using UnityEngine.SceneManagement;
using SceneManager = Framework.Core.SceneManager;

namespace Examples
{
    public class BattleScene : ExampleScene
    {
        private SceneAsset sceneAsset;

        public override async UniTask Enter()
        {
            await base.Enter();
            Debug.Log("enter battle scene");
            sceneAsset = (SceneAsset) Assets.LoadScene("Scenes/Scene1");
            sceneAsset.mode = LoadSceneMode.Additive;
            await sceneAsset;

            //sceneAsset = (SceneAsset) await Assets.LoadSceneTask("Scenes/Scene1");
            Battle.Instance.Create(1);
            await UIManager.Instance.OpenUITask(UIType.Battle);
        }

        public override void Update()
        {
            base.Update();
            Battle.Instance.Update();
            //Debug.LogError(Battle.Instance.units[0].property.GetValue(Constants.Property_AttackPower));
        }

        public override async UniTask Leave()
        {
            Debug.Log("Leave battle scene");
            await sceneAsset.Unload();
            Battle.Instance.Dispose();
            UIManager.Instance.CloseUI(UIType.Battle);
            await base.Leave();
        }

        public override void Dispose()
        {
            sceneAsset.Unload();
            Battle.Instance.Dispose();
            base.Dispose();
        }
    }
}