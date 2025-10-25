using Framework.Core;
using Framework.Core.Game;
using Framework.Logger;
using UnityEngine;
using UnityEngine.UI;

namespace Examples
{
    public class ScrollListDemo : MonoBehaviour
    {
        public ScrollList scrollList;
        public GameObject prefab1;
        public GameObject prefab2;

        [SerializeField]
        private int count = 50;
        
        [SerializeField]
        private int jump;
        
        private void Start()
        {
            scrollList.SetEvents((i, tran) =>
            {
                tran.Find("text").GetComponent<Text>().text = StringUtility.ToString(i);

                // if (count - i < 10)
                // {
                //     count += 50;
                //     scrollList.RefreshCount(count);
                // }
            }, (i, tran) =>
            {
                Log.DebugFormat("remove:{0}", i);
            });
            
            scrollList.Init(count, jump);
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Q))
            {
                //scrollList.ScrollTo(3);
                scrollList.RefreshCount(20);
                scrollList.ScrollTo(scrollList.GetContent().anchoredPosition);
            }
            else if (Input.GetKeyDown(KeyCode.W))
            {
                var layoutType = scrollList.GetLayoutType();
                if (layoutType == ScrollList.LayoutType.Horizontal)
                {
                    scrollList.ScrollTo(new Vector2(2134, 0));
                }
                else if (layoutType == ScrollList.LayoutType.Vertical)
                {
                    scrollList.ScrollTo(new Vector2(0, 2134));
                }
                else if (layoutType == ScrollList.LayoutType.Grid)
                {
                    scrollList.ScrollTo(new Vector2(2134, 2134));
                }
            }
            else if (Input.GetKeyDown(KeyCode.A))
            {
                scrollList.SetItemPrefab(prefab1);
            }
            else if (Input.GetKeyDown(KeyCode.S))
            {
                scrollList.SetItemPrefab(prefab2);
            }
            else if (Input.GetKeyDown(KeyCode.I) && scrollList.GetLayoutType() != ScrollList.LayoutType.Horizontal)
            {
                var scrollRect = scrollList.GetScrollRect();
                scrollRect.horizontal = true;
                scrollRect.vertical = false;
                
                var content = scrollList.GetContent();
                content.anchorMin = Vector2.zero;
                content.anchorMax = Vector2.up;
                content.sizeDelta = Vector2.zero;
                content.anchoredPosition = Vector2.zero;
                
                scrollList.SetLayoutType(ScrollList.LayoutType.Horizontal);
            }
            else if (Input.GetKeyDown(KeyCode.O) && scrollList.GetLayoutType() != ScrollList.LayoutType.Vertical)
            {
                var scrollRect = scrollList.GetScrollRect();
                scrollRect.horizontal = false;
                scrollRect.vertical = true;
                
                var content = scrollList.GetContent();
                content.anchorMin = Vector2.up;
                content.anchorMax = Vector2.one;
                content.sizeDelta = Vector2.zero;
                content.anchoredPosition = Vector2.zero;

                scrollList.SetLayoutType(ScrollList.LayoutType.Vertical);
            }
            else if (Input.GetKeyDown(KeyCode.P) && scrollList.GetLayoutType() != ScrollList.LayoutType.Grid)
            {
                var scrollRect = scrollList.GetScrollRect();
                scrollRect.horizontal = false;
                scrollRect.vertical = true;
                
                var content = scrollList.GetContent();
                content.anchorMin = Vector2.up;
                content.anchorMax = Vector2.up;
                content.sizeDelta = Vector2.zero;
                content.anchoredPosition = Vector2.zero;

                scrollList.SetLayoutType(ScrollList.LayoutType.Grid);
            }
        }
    }
}