using System.Collections;
using Examples.Lockstep;
using Framework.Core;
using Framework.Core.Extention;
using UnityEngine;

namespace Examples
{
    public class LockstepLanProcedure : ExampleProcedure
    {
        private SceneAsset sceneAsset;
        private float loadingValue;

        public override IEnumerator Enter()
        {
            yield return base.Enter();

            yield return GameEntry.ui.OpenUI(UIType.LockstepLoading, true);
            yield return FadeOut();

            loadingValue = 0.1f;
            GameEntry.timer.AddTimer(LoadingTimer, 0, 0.25f);

            sceneAsset = GameEntry.assets.LoadScene("Scenes/Lockstep/Scene1.unity") as SceneAsset;
            while (!sceneAsset.isDone)
            {
                loadingValue = 0.1f + sceneAsset.progress * 0.5f;
                yield return null;
            }

            loadingValue = 0.6f;
            
            GameEntry.ui.uiRoot.GetUICamera().orthographic = true;
            yield return GameEntry.ui.OpenUI(UIType.Lockstep);

            LockstepServer.Instance.world.Init();

            var wait = new WaitForSeconds(0.25f);
            while (loadingValue < 1)
            {
                loadingValue += Random.Range(0.05f, 0.15f);
                if (loadingValue > 1)
                {
                    break;
                }
                
                yield return wait;
            }

            GameEntry.timer.RemoveTimer(LoadingTimer);

            loadingValue = 1;
            SendLoadingValue(loadingValue);
            
            yield return LockstepManager.Instance.TryStart();
        }

        private void LoadingTimer()
        {
            SendLoadingValue(loadingValue);
        }

        private static void SendLoadingValue(float value)
        {
            var c_gameLoadingLan = C_GameLoadingLan.empty;
            c_gameLoadingLan.value = value;
            LockstepServer.Instance.Send(c_gameLoadingLan);
        }

        public static async void ExitGame()
        {
            await LockstepManager.Instance.Exit();
            GameEntry.procedure.Change<MainProcedure>();
        }

        protected override void OnEscape(params object[] args)
        {
        }

        public override IEnumerator Leave()
        {
            yield return FadeIn();
            GameEntry.ui.CloseAllUI(true);
            yield return sceneAsset.UnloadAsync();
            LockstepManager.Instance.Dispose();
            yield return base.Leave();
        }
    }
}