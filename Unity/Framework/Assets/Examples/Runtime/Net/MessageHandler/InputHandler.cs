using Framework.Core;

namespace Examples
{
#if Server
    [Message(3, 1)]
    public partial class InputHandler : IRequestHandler
    {
        public void Run(Session session, IRequest request)
        {
            var c2s_input = (C2S_Input)request;
            var s2c_input = new S2C_Input();
            s2c_input.rpcId = c2s_input.rpcId;
            session.Reply(s2c_input);
        }
    }
#else
    [Message(5, 1)]
    public partial class InputHandler : IMessageHandler
    {
        public void Run(Session session, IMessage message)
        {
            var s_input = (S_Input)message;
            Log.Debug(s_input.input);
        }
    }
#endif
}