using System.Collections;
using Framework.Core;
using Framework.Core.Game;
using Framework.Core.Extension;
using Framework.Netcode;

namespace Examples
{
    /// <summary>
    /// Netcode 演示。权威在 Netcode 服务端或对象所有者上，不使用帧同步和状态同步的世界。见 Sync/SyncAuthority.md。
    /// </summary>
    public class NetcodeProcedure : ExampleProcedure
    {
        private SceneAsset sceneAsset;

        public override IEnumerator Enter()
        {
            yield return base.Enter();
            
            var data = (NetcodeProcedureData)GameContext.procedure.GetData(this);
            sceneAsset = Assets.current.LoadScene(data.scene) as SceneAsset;
            yield return sceneAsset;
            
            yield return GameContext.ui.OpenUI(UIType.Netcode);
            yield return FadeOut();
        }
        
        protected override void OnEscape(in UIEscapeEvent arg)
        {
        }
        
        public override IEnumerator Leave()
        {
            yield return FadeIn();
            GameContext.ui.CloseAllUI(true);
            if (NetworkManager.Instance != null)
            {
                NetworkManager.Instance.Shutdown();
            }
            
            var data = (NetcodeProcedureData)GameContext.procedure.GetData(this);
            yield return Assets.current.UnloadScene(data.scene);
            yield return base.Leave();
        }
    }

    public class NetcodeProcedureData : ProcedureData
    {
        public string scene;
    }
}