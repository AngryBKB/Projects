using System.Collections.Generic;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using Framework.Core;
using Framework.Core.Game;
using UnityEngine;

namespace Examples
{
    public class ChatManager : GameDatabase<ChatManager>
    {
        private int totalCount = -1;
        public readonly List<ChatData> chatDatas = new List<ChatData>();
        private float pulledTime;
        
        public int count {
            get {
                return chatDatas.Count;
            }
        }

        public void TryPullChatDatasFromServer()
        {
            TryPullChatDatasFromServerAsync().ForgetWithLog(nameof(TryPullChatDatasFromServer));
        }

        private async UniTask TryPullChatDatasFromServerAsync()
        {
            if (pulledTime <= 0 || Time.time - pulledTime >= 5)
            {
                pulledTime = Time.time;
                await PullData();
                pulledTime = 0;
            }
        }

        public override async Task PullData()
        {
            if (TryGetPullChatId(out var pullChatId))
            {
                var c2s_getChatDatas = new C2S_GetChatDatas();
                c2s_getChatDatas.pullChatId = pullChatId;
                var s2c_getChatDatas = await Player.current.session.Call(c2s_getChatDatas) as S2C_GetChatDatas;
                if (s2c_getChatDatas.IsSuccess() && s2c_getChatDatas.chatDatas != null)
                {
                    chatDatas.InsertRange(0, s2c_getChatDatas.chatDatas);
                    totalCount = s2c_getChatDatas.count;
                    GameApplication.events.Dispatch(ExampleEventType.OnChatPulled, s2c_getChatDatas.chatDatas.Count);
                }
            }
        }
        
        private bool TryGetPullChatId(out uint pullChatId)
        {
            if (totalCount < 0)
            {
                pullChatId = 0;
                return true;
            }
            
            if (chatDatas.Count > 0 && chatDatas.Count < totalCount)
            {
                pullChatId = chatDatas[0].uid;
                return true;
            }

            pullChatId = 0;
            return false;
        }

        public void OnReceiveChat(ChatData chatData)
        {
            AddChatDataToLast(chatData);
            GameApplication.events.Dispatch(ExampleEventType.OnReceiveChat);
        }
        
        public void AddChatDataToLast(ChatData chatData)
        {
            chatDatas.Add(chatData);
            totalCount += 1;
        }
        
        public ChatData GetChatData(int index) {
            return chatDatas[index];
        }

        public override void ClearData()
        {
            chatDatas.Clear();
        }
    }
}
