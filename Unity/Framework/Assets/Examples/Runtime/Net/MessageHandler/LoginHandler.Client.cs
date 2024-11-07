using Framework.Core;

namespace Examples
{
    [MessageHandler(MessageCode.S_Kicked)]
    public class LoginHandler : IMessageHandler
    {
        public void Run(Session session, ushort code, IMessage message)
        {
            Confirm.Show(GameEntry.localization.Get("Tips_Kicked"), _ =>
            {
                GameEntry.procedure.current.Dispose();
                LoginProcedure.ExitTo().Forget();
            }, false);
        }
    }
}
