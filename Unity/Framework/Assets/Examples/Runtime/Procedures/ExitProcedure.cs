using System.Collections;
using Examples.Lockstep;
using Framework.ECS;
using Framework.Core.Game;

namespace Examples
{
    public class ExitProcedure : ExampleProcedure
    {
        public override IEnumerator Enter()
        {
            yield return base.Enter();
            if (Player.current != null)
            {
                var session = Player.current.GetComponent<SessionComponent>();
                if (Player.current.mode == ConnectionMode.Online)
                {
                    GameDatabaseContainer.Instance.OnExitGame(); 
                    session.Close();
                }
                else
                {
                    RoomManager.Instance.Dispose();
                }
                
                ObjectBase.Destroy(Player.current);
                Player.current = null;
            }
            
            GameEntry.net.Close();
        }
    }
}