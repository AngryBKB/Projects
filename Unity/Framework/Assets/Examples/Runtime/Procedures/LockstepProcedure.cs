using System.Collections;
using Examples.Lockstep;
using Framework.Core;
using Framework.Core.Extention;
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

            LockstepTicker.Instance.Init();
            //MoverMoveManager.Instance.Init();
            LockstepManager.Instance.Init();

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
            LockstepManager.Instance.SendLoadingValue(loadingValue);
            
            yield return LockstepManager.Instance.TryStart();
            GameEntry.ui.CloseUI(UIType.LockstepLoading, true);
        }

        private void LoadingTimer()
        {
            LockstepManager.Instance.SendLoadingValue(loadingValue);
        }

        public static void ExitGame()
        {
            LockstepManager.Instance.Exit(() =>
            {
                GameEntry.procedure.Change<MainProcedure>();
            });
        }

        protected override void OnEscape(params object[] args)
        {
        }

        public override IEnumerator Leave()
        {
            yield return FadeIn();
            GameEntry.ui.CloseAllUI(true);
            yield return sceneAsset.UnloadAsync();
            MoverMoveManager.Instance.Dispose();
            LockstepManager.Instance.Dispose();
            yield return base.Leave();
        }
    }
}