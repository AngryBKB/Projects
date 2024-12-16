using System.Collections;
using Examples.Lockstep;
using Framework.Core;
using Framework.Core.Extention;
using Framework.Logger;
using UnityEngine;

namespace Examples
{
    public class LockstepProcedure : ExampleProcedure
    {
        private SceneAsset sceneAsset;
        private float loadingValue;

        public override IEnumerator Enter()
        {
            yield return base.Enter();

            yield return GameEntry.ui.OpenUI(UIType.LockstepLoading);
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

            LockstepManager.Instance.Init();

            var wait = new WaitForSeconds(0.25f);
            while (loadingValue < 1)
            {
                loadingValue += Random.Range(0.05f, 0.15f);
                Log.Error("{0}:{1}", nameof(Enter), loadingValue);

                if (loadingValue > 1)
                {
                    break;
                }
                
                yield return wait;
            }

            Log.Error("{0}:{1}", nameof(Enter), "end while");

            GameEntry.timer.RemoveTimer(LoadingTimer);

            loadingValue = 1;
            SendLoadingValue(loadingValue);
            
            yield return LockstepManager.Instance.TryStart();
        }

        private void LoadingTimer()
        {
            Log.Error("{0}:{1}", nameof(LoadingTimer), loadingValue);
            SendLoadingValue(loadingValue);
        }

        private static void SendLoadingValue(float value)
        {
            var c_gameLoading = C_GameLoading.empty;
            c_gameLoading.value = value;
            LockstepManager.Instance.Send(c_gameLoading);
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
            LockstepManager.TryDispose();
            yield return base.Leave();
        }
    }
}