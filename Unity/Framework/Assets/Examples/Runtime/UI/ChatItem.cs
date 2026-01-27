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
            var tran = transform.Find("self");
            go[0] = tran.gameObject;

            nameTxt[0] = tran.Find("player/Name").GetComponent<TextMeshProUGUI>();
            contentTxt[0] = tran.Find("Content").GetComponent<TextMeshProUGUI>();

            tran = transform.Find("other");
            go[1] = tran.gameObject;
            nameTxt[1] = tran.Find("player/Name").GetComponent<TextMeshProUGUI>();
            contentTxt[1] = tran.Find("Content").GetComponent<TextMeshProUGUI>();
        }

        public void UpdateItem(ChatData chatData)
        {
            var index = chatData.IsSelf() ? 0 : 1;
            go[index].SetActive(true);
            go[1 - index].SetActive(false);
            
            var dateTime = Network.current.netTime.GetDateTime(chatData.time);
            nameTxt[index].text = string.Format(nameTimeFormat[index], chatData.userName, dateTime);
            contentTxt[index].text = chatData.content;
        }
    }
}