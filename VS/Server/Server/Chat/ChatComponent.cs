using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading;
using Framework.ECS;
using Newtonsoft.Json;

namespace Examples
{
    public class ChatComponent : ComponentBase, IAwakeSystem
    {
        private readonly List<ChatData> chatDatas = new List<ChatData>();
        private const string ChatsFile = "Files/chats.txt";
        private const int PullCount = 10;
        private uint idSafe;

        public int count
        {
            get
            {
                return chatDatas.Count;
            }
        }

        public void Awake()
        {
            ReadFiles();
        }

        public void ReceiveChat(Player player, string content)
        {
            lock (chatDatas)
            {
                var chatData = new ChatData();
                chatData.uid = Interlocked.Add(ref idSafe, 1);
                chatData.time = (uint)Time.time;
                chatData.userId = player.userID;
                chatData.userName = player.userName;
                chatData.content = content;
                chatDatas.Add(chatData);

                var s_sendChat = new S_SendChat();
                s_sendChat.chatData = chatData;
                var players = GetComponent<PlayersComponent>();
                players.Foreach(p =>
                {
                    p.session.Send(s_sendChat);
                });
                
                SaveFiles();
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

        private async void ReadFiles()
        {
            if (File.Exists(ChatsFile))
            {
                var file = File.Open(ChatsFile, FileMode.Open, FileAccess.Read, FileShare.Read);
                var bytes = new byte[file.Length];
                _ = await file.ReadAsync(bytes.AsMemory(0, bytes.Length));

                var str = Encoding.UTF8.GetString(bytes);
                var datas = JsonConvert.DeserializeObject<List<ChatData>>(str);
                
                chatDatas.Clear();
                chatDatas.AddRange(datas);

                if (chatDatas.Count > 0)
                {
                    idSafe = chatDatas[chatDatas.Count - 1].uid;
                }
                
                file.Close();
            }
        }

        private void SaveFiles()
        {
            var str = JsonConvert.SerializeObject(chatDatas);
            var bytes = Encoding.UTF8.GetBytes(str);
            var file = File.Open(ChatsFile, FileMode.Create, FileAccess.Write, FileShare.Write);
            file.Write(bytes);
            file.Close();
        }
    }
}