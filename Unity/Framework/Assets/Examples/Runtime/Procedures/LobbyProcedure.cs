using System.Collections;
using Cysharp.Threading.Tasks;
using Examples.StateSync;
using Framework.Core;
using Framework.EntityComponent;
using Framework.Core.Extension;
using Framework.Core.Game;

namespace Examples
{
    /// <summary>
    /// 状态同步演示。权威是服务器上的 Lobby 下发的状态。客户端 Lobby 只做显示和预测。见 Sync/SyncAuthority.md。
    /// </summary>
    public class LobbyProcedure : ExampleProcedure
    {
        private SceneAsset sceneAsset;

        public override IEnumerator Enter()
        {
            yield return base.Enter();

            sceneAsset = Assets.current.LoadScene("Scenes/StateSync/Scene1.unity") as SceneAsset;
            yield return sceneAsset;

            yield return GameContext.ui.OpenUI(UIType.Lobby);
            GameContext.ui.uiRoot.GetUICamera().orthographic = true;
            
            yield return FadeOut();
        }

        public static async UniTaskVoid EnterLobby()
        {
            await GameContext.procedure.Change<LobbyProcedure>();
            
            var c2s_enterLobby = new C2S_EnterLobby();
            var response = await Player.current.session.Call(c2s_enterLobby);
            
            if (response.error == 0 && response is S2C_EnterLobby s2c_enterLobby)
            {
                var lobby = Lobby.Create(Player.current);
                lobby.Enter(s2c_enterLobby.units);
            }
        }

        public static void LeaveLobby()
        {
            LeaveLobbyAsync().ForgetWithLog(nameof(LeaveLobby));
        }

        private static async UniTask LeaveLobbyAsync()
        {
            var c2s_leaveLobby = new C2S_LeaveLobby();
            await Player.current.session.Call(c2s_leaveLobby);
            CloseLobby();
            await GameContext.procedure.Change<MainProcedure>();
        }

        protected override void OnEscape(in UIEscapeEvent arg)
        {
        }

        public override IEnumerator Leave()
        {
            yield return FadeIn();
            GameContext.ui.CloseAllUI(true);
            yield return Assets.current.UnloadScene("Scenes/StateSync/Scene1.unity");
            yield return base.Leave();
        }

        private static void CloseLobby()
        {
            var player = Player.current;
            if (player != null)
            {
                var lobby = player.GetChild<Lobby>();
                if (lobby != null)
                {
                    lobby.Exit();
                    ObjectBase.Destroy(lobby);
                }
            }
        }

        public override void Dispose()
        {
            CloseLobby();
            base.Dispose();
        }
    }
}
