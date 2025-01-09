using Framework.Core.Game;
using UnityEngine;
using UnityEngine.UI;

namespace Examples
{
    public class ScrollListDemo : MonoBehaviour
    {
        public ScrollList scrollList;
        
        private void Start()
        {
            scrollList.StartInit(50, (i, tran) =>
            {
                tran.Find("text").GetComponent<Text>().text = i.ToString();
            });
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                scrollList.ScrollTo(3);
            }
        }
    }
}