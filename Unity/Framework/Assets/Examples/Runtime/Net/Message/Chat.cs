using System.Collections.Generic;
using Framework.Core.Game;

namespace Examples
{
    [Message(code = MessageCode.C2S_GetChatDatas)]
    public class C2S_GetChatDatas : IRequest
    {
        public int rpcId
        {
            get;
            set;
        }

        public uint pullChatId;
    }
    
    [Message(code = MessageCode.S2C_GetChatDatas)]
    public class S2C_GetChatDatas : IResponse
    {
        public int rpcId
        {
            get;
            set;
        }

        public int error
        {
            get;
            set;
        }

        public List<ChatData> chatDatas;
        public int count;
    }

    [Message(code = MessageCode.C2S_SendChat)]
    public class C2S_SendChat : IRequest
    {
        public int rpcId
        {
            get;
            set;
        }
        
        public string content;
    }

    [Message(code = MessageCode.S_SendChat)]
    public class S_SendChat : IMessage
    {
        public ChatData chatData;
    }
    
    public class ChatData
    {
        public uint uid;
        public int userId;
        public string userName;
        public uint time;
        public string content;
        
#if UNITY_EDITOR
        public bool IsSelf()
        {
            return userId == Player.current.userID;
        }
#endif
    }
}