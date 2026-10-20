#if Server
using System.Collections.Generic;
using Framework.Core.Game;
using Framework.EntityComponent;
using Framework.Network;


namespace Examples
{
    [MessageHandler(code = MessageCode.C2S_GetChatDatas)]
    [MessageHandler(code = MessageCode.C2S_SendChat)]
    public class ChatHandler : IRequestHandler
    {
        public void Run(Session session, ushort code, IRequest request)
        {
            switch (code)
            {
                case MessageCode.C2S_GetChatDatas:
                    HandleGetChatDatas(session, (C2S_GetChatDatas)request);
                    break;
                case MessageCode.C2S_SendChat:
                    HandleSendChat(session, (C2S_SendChat)request);
                    break;
            }
        }

        private static void HandleGetChatDatas(Session session, C2S_GetChatDatas request)
        {
            var s2c_getChatDatas = new S2C_GetChatDatas();
            s2c_getChatDatas.rpcId = request.rpcId;

            var chatComponent = session.GetEntityParent().GetComponent<ChatComponent>();

            s2c_getChatDatas.chatDatas = new List<ChatData>();
            s2c_getChatDatas.count = chatComponent.count;
            chatComponent.GetChatDatas(request.pullChatId, s2c_getChatDatas.chatDatas);
            
            session.Reply(s2c_getChatDatas);
        }

        private static void HandleSendChat(Session session, C2S_SendChat request)
        {
            var s2c_response = new S2C_Response();
            s2c_response.rpcId = request.rpcId;

            var chatComponent = session.GetEntityParent().GetComponent<ChatComponent>();
            var player = session.GetComponent<PlayerComponent>().player;
            chatComponent.ReceiveChat(player, request.content);
            
            session.Reply(s2c_response);
        }
    }
}

#endif