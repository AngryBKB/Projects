using System.Collections;
using Cysharp.Threading.Tasks;
using Examples.Lockstep;
using Framework.Core;
using Framework.ECS;
using Framework.Extention;

namespace Examples
{
    public class RoomProcedure : ExampleProcedure
    {
        private SceneAsset sceneAsset;

        public override IEnumerator Enter()
        {
            yield return base.Enter();

            sceneAsset = GameEntry.assets.LoadScene("Scenes/Lockstep/Scene1.unity") as SceneAsset;
            yield return sceneAsset;

            yield return GameEntry.ui.OpenUI(UIType.Room);
            GameEntry.ui.uiRoot.GetUICamera().orthographic = true;

            var room = Player.current.GetChild<Room>();
            room.Start();

            while (room.state < RoomState.Step)
            {
                yield return null;
            }
            
            yield return FadeOut();
            GameEntry.ui.enableEscape = true;
        }

        public static async UniTaskVoid EnterRoom()
        {
            var c2s_enterRoom = new C2S_EnterRoom();
            var response = await Player.current.session.Call(c2s_enterRoom);
            
            if (response.error == 0 && response is S2C_EnterRoom s2c_enterRoom)
            {
                var room = new Room(Player.current);
                room.Enter(s2c_enterRoom.roomData);
                await GameEntry.procedure.Change<RoomProcedure>();
            }
        }

        public static async void LeaveRoom()
        {
            var c2s_leaveRoom = new C2S_LeaveRoom();
            await Player.current.session.Call(c2s_leaveRoom);
            CloseRoom();
            await GameEntry.procedure.Change<MainProcedure>();
        }

        protected override void OnEscape(params object[] args)
        {
        }

        public override IEnumerator Leave()
        {
            GameEntry.ui.enableEscape = false;
            yield return FadeIn();
            GameEntry.ui.CloseAllUI(true);
            yield return sceneAsset.UnloadAsync();
            yield return base.Leave();
        }

        private static void CloseRoom()
        {
            var player = Player.current;
            if (player != null)
            {
                var room = player.GetChild<Room>();
                if (room != null)
                {
                    room.Exit();
                    ObjectBase.Destroy(room);
                }
            }
        }

        public override void Dispose()
        {
            CloseRoom();
            base.Dispose();
        }
    }
}