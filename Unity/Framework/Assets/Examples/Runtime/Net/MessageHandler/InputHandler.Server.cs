#if Server
using Framework.Network;
using Framework.ECS;

namespace Examples
{
    [MessageHandler(code = MessageCode.C2S_Input)]
    public class InputHandler : RequestHandler<C2S_Input, S2C_Response>
    {
        protected override void Run(Session session, C2S_Input request, S2C_Response response)
        {
            session.Reply(response);
            
            var s_input = new S_Input();
            s_input.input = request.input;
            var players = session.GetEntityParent().GetComponent<PlayersComponent>();
            players.Foreach(player =>
            {
                player.session.Send(s_input);
            });
        }
    }
}
#endif