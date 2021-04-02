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

            sceneAsset = (SceneAsset) await Assets.LoadSceneTask("Scenes/Scene1");
            BattleManager.Instance.Init(1);
            await UIManager.Instance.OpenUITask(UIType.Battle);
        }

        protected override void OnEscape(params object[] args)
        {
        }

        public override async UniTask Leave()
        {
            Debug.Log("Leave battle scene");
            BattleManager.Instance.Dispose();
            UIManager.Instance.CloseUI(UIType.Battle);
            await sceneAsset.Unload();
            await base.Leave();
        }
    }
}