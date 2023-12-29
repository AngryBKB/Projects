using Framework.Core;

namespace Examples
{
#if Server
    [Message(MessageCode.C2S_Input, MessageAttribute.Type.Handler)]
    public partial class InputHandler : RequestHandler<C2S_Input, S2C_OK>
    {
        protected override void Run(Session session, C2S_Input request, S2C_OK response)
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
    public partial class InputHandler : MessageHandler<S_Input>
    {
        protected override void Run(Session session, S_Input message)
        {
            Log.Debug(message.input);
        }
    }
#endif
}