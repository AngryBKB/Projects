using Framework.Core;
using UnityEngine;
using Cysharp.Threading.Tasks;

namespace Examples
{
    public class LoginScene : ExampleScene
    {
        public override async UniTask Enter()
        {
            Debug.Log("enter login scene");
            
            await base.Enter();
            AudioManager.Instance.PlayBGM("Audios/BGM/WeightOfTheWorld(EnglishVersion)");
            await UIManager.Instance.OpenUITask(UIType.Login);
            SceneManager.Instance.ClearDatas();
        }
    }
}