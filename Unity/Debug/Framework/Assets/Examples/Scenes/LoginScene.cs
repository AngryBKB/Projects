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
            GameEntry.sound.PlaySound(1);//"Audios/BGM/WeightOfTheWorld(EnglishVersion).mp3"
            await GameEntry.ui.OpenUITask(UIType.Login);
            GameEntry.scene.ClearDatas();
        }
    }
}