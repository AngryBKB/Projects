using System;
using System.Collections.Generic;
using System.Threading;
using Framework.EntityComponent;

namespace Examples
{
    public class ChatComponent : ComponentBase, IAwakeSystem
    {
        private readonly List<ChatData> chatDatas = new List<ChatData>();
        private const string ChatsFile = "chats.txt";
        private const int PullCount = 10;
        private uint chatUid;

        public int count
        {
            get
            {
                return chatDatas.Count;
            }
        }

        public async void Awake()
        {
            var datas = await FileHelper.ReadFiles<ChatData>(ChatsFile);
            if (datas != null)
            {
                foreach (var data in datas)
                {
                    chatDatas.Add(data);
                    if (data.uid > chatUid)
                    {
                        chatUid = data.uid;
                    }
                }
            }
        }

        public void ReceiveChat(Player player, string content)
        {
            lock (chatDatas)
            {
                var chatData = new ChatData();
                chatData.uid = Interlocked.Add(ref chatUid, 1);
                chatData.time = (uint)Time.time;
                chatData.userId = player.userID;
                chatData.userName = player.userName;
                chatData.content = content;
                chatDatas.Add(chatData);

                var s_sendChat = new S_SendChat();
                s_sendChat.chatData = chatData;
                var players = GetComponent<PlayersComponent>();
                players.SendToAll(s_sendChat);

                _ = FileHelper.WriteFiles(ChatsFile, chatDatas);
            }
        }
        
        public void GetChatDatas(uint pullChatId, List<ChatData> outDatas)
        {
            var index = -1;
            if (pullChatId == 0)
            {
                index = chatDatas.Count;
            }
            else
            {
                for (var i = 0; i < chatDatas.Count; i++)
                {
                    var chatData = chatDatas[i];
                    if (chatData.uid == pullChatId)
                    {
                        index = i;
                        break;
                    }
                }
            }

            if (index >= 0)
            {
                var start = Math.Max(index - PullCount, 0);
                for (var i = start; i < index; i++)
                {
                    outDatas.Add(chatDatas[i]);
                }
            }
        }
    }
}