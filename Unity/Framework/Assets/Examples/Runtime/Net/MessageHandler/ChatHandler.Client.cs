using Framework.Network;

namespace Examples
{
    [MessageHandler(code = MessageCode.S_SendChat)]
    public class ChatHandler : MessageHandler<S_SendChat>
    {
        protected override void Run(Session session, S_SendChat message)
        {
            ChatManager.Instance.OnReceiveChat(message.chatData);
        }
    }
}