using Framework.Core;

namespace Examples
{
#if Server
    [Message(MessageCode.C2S_Input, MessageAttribute.Type.Handler)]
    public partial class InputHandler : IRequestHandler
    {
        public void Run(Session session, IRequest request)
        {
            var c2s_input = (C2S_Input)request;
            var s2c_input = new S2C_Input();
            var player = Players.GetPlayer(session);
            s2c_input.rpcId = c2s_input.rpcId;
            s2c_input.message = player.instanceId.ToString();
            session.Reply(s2c_input);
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