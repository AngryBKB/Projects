using Framework.Core;
using Framework.Logger;

namespace Examples
{
#if Server
    [Message(MessageCode.C2S_Input, MessageAttribute.Type.Handler)]
    public class InputHandler : RequestHandler<C2S_Input, S2C_Response>
    {
        protected override void Run(Session session, C2S_Input request, S2C_Response response)
        {
            session.Reply(response);
            
            var s_input = new S_Input();
            s_input.input = request.input;
            var players = session.parent.GetComponent<PlayersComponent>();
            players.Foreach(player =>
            {
                player.GetComponent<SessionComponent>().Send(s_input);
            });
        }
    }
#else
    [Message(MessageCode.S_Input, MessageAttribute.Type.Handler)]
    public class InputHandler : MessageHandler<S_Input>
    {
        protected override void Run(Session session, S_Input message)
        {
            Log.Debug(message.input);
        }
    }
#endif
}