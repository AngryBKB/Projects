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

        protected override void OnEscape(params object[] args)
        {
        }

        public override async UniTask Leave()
        {
            Debug.Log("Leave battle scene");
            Battle.Instance.Dispose();
            UIManager.Instance.CloseUI(UIType.Battle);
            await sceneAsset.Unload();
            await base.Leave();
        }
    }
}