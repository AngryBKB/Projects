using Framework.Network;
using Framework.Logger;

namespace Examples
{
    [MessageHandler(code = MessageCode.S_Input)]
    public class InputHandler : MessageHandler<S_Input>
    {
        protected override void Run(Session session, S_Input message)
        {
            Log.Debug(message.input);
        }
    }
}