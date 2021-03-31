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
        private Asset matAsset;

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

            matAsset = await Assets.LoadAssetTask("Materials/Skybox Cubemap Extended Day");
            Camera.main.GetComponent<Skybox>().material = matAsset.material;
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
            matAsset.Release();
            await sceneAsset.Unload();
            Battle.Instance.Dispose();
            UIManager.Instance.CloseUI(UIType.Battle);
            Camera.main.GetComponent<Skybox>().material = null;
            await base.Leave();
        }

        public override void Dispose()
        {
            Camera.main.GetComponent<Skybox>().material = null;
            matAsset.Release();
            sceneAsset.Unload();
            Battle.Instance.Dispose();
            base.Dispose();
        }
    }
}