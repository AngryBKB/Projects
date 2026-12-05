using Framework.Core;
using Framework.Core.Game;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Examples
{
    public class ScrollListDemoUI : UIBase, IScrollListProvider
    {
        public TMP_InputField inputField;
        public Button refillBtn;
        public Button clearBtn;
        public Button jumpBtn;
        public Button jumpToEndBtn;
        public Button scrollBtn;
        public Button scrollToEndBtn;
        public Button verticalBtn;
        public Button horizontalBtn;
        public Button gridBtn;
        public ScrollList scrollList;
        public Button closeBtn;

        private void Start()
        {
            refillBtn.AddListener(Refill);
            clearBtn.AddListener(Clear);
            jumpBtn.AddListener(JumpTo);
            jumpToEndBtn.AddListener(JumpToEnd);
            // scrollBtn.AddListener(ScrollTo);
            // scrollToEndBtn.AddListener(ScrollToEnd);
            scrollBtn.gameObject.SetActive(false);
            scrollToEndBtn.gameObject.SetActive(false);
            verticalBtn.AddListener(ChangeToVertical);
            horizontalBtn.AddListener(ChangeToHorizontal);
            gridBtn.AddListener(ChangeToGrid);
            closeBtn.AddListener(CloseUI);

            scrollList.provider = this;
            scrollList.RefillItems(100, 0);
        }

        public void OnItemUpdate(int index, Transform tran)
        {
            tran.Find("text").GetComponent<TextMeshProUGUI>().text = StringUtility.ToString(index);
        }

        private int GetInputCount()
        {
            var str = inputField.text;
            if (string.IsNullOrEmpty(str))
            {
                return 0;
            }

            int.TryParse(str, out var count);
            return count;
        }
        
        private void Refill()
        {
            var count = GetInputCount();
            scrollList.RefillItems(count, 0);
        }

        private void Clear()
        {
            scrollList.RefillItems(0);
        }
        
        private void JumpTo()
        {
            var count = GetInputCount();
            scrollList.JumpTo(count);
        }

        private void JumpToEnd()
        {
            scrollList.JumpTo(scrollList.GetItemCount() - 1);
        }

        // private void ScrollTo()
        // {
        //     var count = GetInputCount();
        //     scrollList.ScrollTo(count);
        // }
        //
        // private void ScrollToEnd()
        // {
        //     scrollList.ScrollTo(scrollList.GetItemCount() - 1);
        // }

        private void ChangeToVertical()
        {
            if (scrollList.GetLayoutType() == ScrollList.LayoutType.Vertical)
            {
                return;
            }
            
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
        
        private void ChangeToHorizontal()
        {
            if (scrollList.GetLayoutType() == ScrollList.LayoutType.Horizontal)
            {
                return;
            }
            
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

        private void ChangeToGrid()
        {
            if (scrollList.GetLayoutType() == ScrollList.LayoutType.Grid)
            {
                return;
            }
            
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