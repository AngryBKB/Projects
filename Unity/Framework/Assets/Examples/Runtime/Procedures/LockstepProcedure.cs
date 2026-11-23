using System.Collections;
using Examples.Lockstep;
using Cysharp.Threading.Tasks;
using Framework.Core;
using Framework.Core.Extension;
using Framework.Core.Game;

namespace Examples
{
    /// <summary>
    /// 帧同步演示。权威是同一条指令序列的演算结果，不以客户端上报的坐标为准。见 Sync/SyncAuthority.md。
    /// </summary>
    public class LockstepProcedure : ExampleProcedure
    {
        private SceneAsset sceneAsset;
        private float loadingValue;
        private TimerHandle loadingTimerHandle;

        public override IEnumerator Enter()
        {
            yield return base.Enter();

            yield return GameContext.ui.OpenUI(UIType.LockstepLoading);
            yield return FadeOut();

            loadingValue = 0.1f;
            loadingTimerHandle = GameContext.timer.AddTimer(LoadingTimer, 0, 0.25f);

            sceneAsset = Assets.current.LoadScene("Scenes/Lockstep/Scene1.unity") as SceneAsset;
            while (!sceneAsset.isDone)
            {
                loadingValue = 0.1f + sceneAsset.progress * 0.8f;
                yield return null;
            }

            loadingValue = 0.9f;
            
            GameContext.ui.uiRoot.GetUICamera().orthographic = true;
            yield return GameContext.ui.OpenUI(UIType.Lockstep);

            // var wait = new WaitForSeconds(0.15f);
            // while (loadingValue < 1)
            // {
            //     loadingValue += Random.Range(0.05f, 0.15f);
            //     if (loadingValue > 1)
            //     {
            //         break;
            //     }
            //     
            //     yield return wait;
            // }

            loadingValue = 1;
            SendLoadingValue(loadingValue);
            
            GameContext.timer.RemoveTimer(loadingTimerHandle);
            
            yield return LockstepManager.Instance.TryStart();
        }

        private void LoadingTimer()
        {
            SendLoadingValue(loadingValue);
        }

        private static void SendLoadingValue(float value)
        {
            var c_gameLoading = C_GameLoading.empty;
            c_gameLoading.value = value;
            LockstepManager.Instance.Send(c_gameLoading);
        }

        public static void ExitGame()
        {
            ExitGameAsync().ForgetWithLog(nameof(ExitGame));
        }

        private static async UniTask ExitGameAsync()
        {
            await LockstepManager.Instance.Exit();
            await GameContext.procedure.Change<MainProcedure>();
        }

        protected override void OnEscape(in UIEscapeEvent arg)
        {
        }

        public override IEnumerator Leave()
        {
            yield return FadeIn();
            GameContext.ui.CloseAllUI(true);
            yield return Assets.current.UnloadScene("Scenes/Lockstep/Scene1.unity");
            LockstepManager.TryDispose();
            yield return base.Leave();
        }
    }
}
