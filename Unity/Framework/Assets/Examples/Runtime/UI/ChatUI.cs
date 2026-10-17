using Framework.Core;
using Framework.Core.Game;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Examples
{
    public class ChatUI : UIBase, IScrollDynamicListProvider
    {
        public ScrollDynamicList scrollList;
        public Button closeBtn;
        public TMP_InputField inputField;
        public Button sendButton;

        protected override void OnAwake()
        {
            GameApplication.events.Add(ExampleEventType.OnReceiveChat, OnReceiveChat);
            GameApplication.events.Add(ExampleEventType.OnChatPulled, OnChatPulled);
        }

        protected override void OnInit()
        {
            scrollList.provider = this;
            closeBtn.AddListener(Close);
            sendButton.AddListener(SendChat);
            
            MoveToLast();
            
            GameApplication.events.Dispatch(ExampleEventType.HideMainUI);
        }

        private void OnReceiveChat(params object[] args)
        {
            RefreshChat();
        }

        private void OnChatPulled(params object[] args)
        {
            var insertCount = (int)args[0];
            RefreshChat(insertCount);
        }

        private void RefreshChat(int insertCount = 0) {
            if (insertCount > 0)
            {
                var firstIndex = scrollList.GetFirstItem(out var tran, out var contentOffset);
                if (firstIndex >= 0) {
                    var velocity = scrollList.GetScrollRect().velocity;
                    scrollList.RefillItems(ChatManager.Instance.count);
                    scrollList.JumpTo(firstIndex + insertCount, new Vector2(0, contentOffset.x));
                    scrollList.GetScrollRect().velocity = velocity;
                    return;
                }
            }
            else {
                var lastIndex = scrollList.GetLastItem(out var tran, out var contentOffset);
                if (lastIndex > 0 && lastIndex == scrollList.GetCount() - 1 && contentOffset.y > 0) {
                    var size = GetItemSize(lastIndex, tran);
                    if (size - contentOffset.y < 100) {
                        MoveToLast();
                        return;
                    }
                }
            }
        
            scrollList.RefillItems(ChatManager.Instance.count);
        }
        
        private void MoveToLast() {
            var totalCount = ChatManager.Instance.count;
            scrollList.RefillItems(totalCount, totalCount - 1);
        }
        
        public void OnItemUpdate(int index, Transform tran)
        {
            var chatData = ChatManager.Instance.GetChatData(index);
            var chatItem = tran.GetComponent<ChatItem>();
            chatItem.UpdateItem(chatData);

            if (index <= 2) {
                ChatManager.Instance.TryPullChatDatasFromServer();
            }
        }

        public float GetItemSize(int index, Transform tran)
        {
            var rectTran = (RectTransform)tran;
            LayoutRebuilder.ForceRebuildLayoutImmediate(rectTran);
            return rectTran.rect.size.y;
        }

        private void SendChat()
        {
            SendChatAsync().ForgetWithLog(nameof(SendChat));
        }

        private async UniTask SendChatAsync()
        {
            var content = inputField.text;
            if (string.IsNullOrEmpty(content))
            {
                FloatingTextUI.ShowFloatingTextByKey("Common_Input_Empty");
                return;
            }

            var c2s_sendChat = new C2S_SendChat();
            c2s_sendChat.content = content;
            await Player.current.session.Call(c2s_sendChat);
            inputField.text = "";
        }

        private void Close()
        {
            CloseUI();
        }
        
        private void OnDestroy()
        {
            GameApplication.events.Remove(ExampleEventType.OnReceiveChat, OnReceiveChat);
            GameApplication.events.Remove(ExampleEventType.OnChatPulled, OnChatPulled);
            
            GameApplication.events.Dispatch(ExampleEventType.ShowMainUI, true);
        }
    }
}
