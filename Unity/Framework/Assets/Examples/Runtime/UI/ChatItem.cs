using TMPro;
using UnityEngine;

namespace Examples
{
    public class ChatItem : MonoBehaviour
    {
        private readonly GameObject[] go = new GameObject[2];
        private readonly TextMeshProUGUI[] nameTxt = new TextMeshProUGUI[2];
        private readonly TextMeshProUGUI[] contentTxt = new TextMeshProUGUI[2];

        private readonly string[] nameTimeFormat = new string[2]
        {
            "{1:MM-dd HH:mm} {0}",
            "{0} {1:MM-dd HH:mm}",
        }; 

        private void Awake()
        {
            InitComponent(transform.Find("self"), 0);
            InitComponent(transform.Find("other"), 1);
        }

        private void InitComponent(Transform tran, int index)
        {
            go[index] = tran.gameObject;
            nameTxt[index] = tran.Find("player/Name").GetComponent<TextMeshProUGUI>();
            contentTxt[index] = tran.Find("layout/Content").GetComponent<TextMeshProUGUI>();
        }

        public void UpdateItem(ChatData chatData)
        {
            var index = chatData.IsSelf() ? 0 : 1;
            go[index].SetActive(true);
            go[1 - index].SetActive(false);
            
            var dateTime = Network.current.netTime.GetDateTimeOffset(chatData.time);
            nameTxt[index].text = string.Format(nameTimeFormat[index], chatData.userName, dateTime);
            contentTxt[index].text = chatData.content;
        }
    }
}