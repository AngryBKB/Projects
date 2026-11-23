using System.Collections.Generic;
using Framework.Logger;
using UnityEngine;
using Framework.Pool;

namespace Framework.Core.Game
{
    [DisallowMultipleComponent]
    [DefaultExecutionOrder(-10000)]
    [RequireComponent(typeof(ScrollRectEx))]
    public class ScrollDynamicList : MonoBehaviour
    {
        [SerializeField]
        private GameObject itemPrefab;

        [SerializeField]
        private float spacing;

        [SerializeField]
        private bool setItemNameWithIndex = true;

        public IScrollDynamicListProvider provider;

        private readonly Dictionary<int, ScrollListItem> items = new Dictionary<int, ScrollListItem>(16);
        private readonly List<ScrollListItem> cachedItems = new List<ScrollListItem>(16);
        private ScrollRectEx scrollRect;
        private RectTransform content;
        private RectTransform viewport;
        private Vector2 viewportSize;
        private int itemCount;
        private int firstIndex;
        private int lastIndex;
        private int version;
        private int? jumpIndex;
        private Vector2? jumpPosition;

        private ScrollDirtyType dirtyType = ScrollDirtyType.None;

        private bool isDirty
        {
            get
            {
                return dirtyType != ScrollDirtyType.None;
            }
        }

        private class ScrollListItem
        {
            public int index;
            public int version;
            public GameObject go;
            public RectTransform tran;
            public float size;

            public bool isValid
            {
                get
                {
                    return version >= 0;
                }
            }

            public void SetPosition(RectTransform.Axis axis, float sizeAxis, Vector2 position)
            {
                var pivot = tran.pivot;
                if (axis == RectTransform.Axis.Horizontal)
                {
                    tran.anchoredPosition = new Vector2(position.x + sizeAxis * pivot.x, position.y - size * (1 - pivot.y));
                }
                else if (axis == RectTransform.Axis.Vertical)
                {
                    tran.anchoredPosition = new Vector2(position.x + size * pivot.x, position.y - sizeAxis * (1 - pivot.y));
                }
            }
        }

        private void Awake()
        {
            scrollRect = GetComponent<ScrollRectEx>();
            content = scrollRect.content;
            content.pivot = Vector2.up;

            viewport = scrollRect.viewport;
            if (viewport == null)
            {
                viewport = (RectTransform)transform;
            }
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            if (Application.isPlaying)
            {
                MarkDirty(ScrollDirtyType.All);
            }
        }
#endif

        private void OnEnable()
        {
            scrollRect.onValueChanged.AddListener(OnScrollRectValueChanged);
            MarkDirty(ScrollDirtyType.All);
        }

        private void OnDisable()
        {
            scrollRect.onValueChanged.RemoveListener(OnScrollRectValueChanged);
        }

        private void OnScrollRectValueChanged(Vector2 _)
        {
            MarkDirty(ScrollDirtyType.Scroll);
        }

        public void RefreshItems()
        {
            MarkDirty(ScrollDirtyType.Refill);
        }
        
        public void RefillItems(int count)
        {
            itemCount = count;
            MarkDirty(ScrollDirtyType.Refill, true);
        }

        public void RefillItems(int count, int index)
        {
            jumpIndex = index;
            RefillItems(count);
        }

        public void RefillItems(int count, Vector2 position)
        {
            jumpPosition = position;
            RefillItems(count);
        }

        public void JumpTo(int index)
        {
            jumpIndex = index;
            MarkDirty(ScrollDirtyType.Refill, true);
        }

        public void JumpTo(Vector2 position)
        {
            jumpPosition = position;
            MarkDirty(ScrollDirtyType.Refill, true);
        }

        public void JumpTo(int index, Vector2 position)
        {
            jumpIndex = index;
            jumpPosition = position;
            MarkDirty(ScrollDirtyType.Refill, true);
        }

        public void ForceUpdate()
        {
            RefreshScroll();
        }

        private void LateUpdate()
        {
            if (isDirty)
            {
                RefreshScroll();
                dirtyType = ScrollDirtyType.None;
            }
        }

        private void RefreshScroll()
        {
            version += 1;
            if (version >= int.MaxValue)
            {
                version = 1;
            }

            viewportSize = viewport.rect.size;

            var movePosition = 0f;
            var savedFirstIndex = firstIndex;
            var savedLastIndex = lastIndex;

            if ((dirtyType & ScrollDirtyType.Refill) != 0)
            {
                ClearAllItemVersion();
                JumpInternal();
            }

            var contentPosition = content.anchoredPosition.y;
            if (contentPosition > 0 && lastIndex < itemCount)
            {
                while (firstIndex < lastIndex)
                {
                    if (items.TryGetValue(firstIndex, out var item) && item.isValid)
                    {
                        var sizeWithSpacing = item.size + spacing;
                        if (sizeWithSpacing * 1.5f < contentPosition + movePosition)
                        {
                            movePosition -= sizeWithSpacing;
                            firstIndex += 1;
                        }
                        else
                        {
                            break;
                        }
                    }
                    else
                    {
                        break;
                    }
                }
            }

            lastIndex = firstIndex;

            var sizeFilled = 0f;
            var sizeToFill = viewportSize.y;
            var sizeToEnd = sizeToFill + contentPosition + movePosition;
            while ((sizeFilled < sizeToFill || sizeToEnd > 0) && lastIndex < itemCount)
            {
                NewItemAtEnd(out var item);

                var filled = 0f;
                if (sizeFilled > 0)
                {
                    filled += spacing;
                }

                filled += item.size;
                sizeFilled += filled;
                sizeToEnd -= filled;
            }

            while ((sizeFilled < sizeToFill || contentPosition + movePosition < 0) && firstIndex > 0)
            {
                NewItemAtStart(out var item);
                var sizeWithSpacing = item.size + spacing;
                sizeFilled += sizeWithSpacing;
                movePosition += sizeWithSpacing;
            }

            if ((dirtyType & ScrollDirtyType.Refill) != 0)
            {
                if (sizeToEnd > 0)
                {
                    movePosition -= sizeToEnd;
                }

                if (contentPosition + movePosition < 0)
                {
                    movePosition = -contentPosition;
                }
            }

            scrollRect.MoveContentPosition(new Vector2(0, movePosition));
            content.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, sizeFilled);

            if ((dirtyType & ScrollDirtyType.Refill) != 0 || savedFirstIndex != firstIndex || savedLastIndex != lastIndex)
            {
                var curPosition = Vector2.zero;
                for (var i = firstIndex; i < lastIndex; i++)
                {
                    if (items.TryGetValue(i, out var item))
                    {
                        item.SetPosition(RectTransform.Axis.Horizontal, viewportSize.x, curPosition);
                        curPosition.y -= item.size + spacing;
                    }
                }
            }

            if ((dirtyType & ScrollDirtyType.Dimensions) != 0)
            {
                content.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, viewportSize.x);
            }

            RecycleItems();
        }

        private bool NewItemAtStart(out ScrollListItem item)
        {
            firstIndex -= 1;

            var isCreate = RequireItem(firstIndex, out item);
            if (isCreate)
            {
                item.tran.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, viewportSize.x);
                OnCreateItem(item);
            }

            return isCreate;
        }

        private bool NewItemAtEnd(out ScrollListItem item)
        {
            var isCreate = RequireItem(lastIndex, out item);
            if (isCreate)
            {
                item.tran.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, viewportSize.x);
                OnCreateItem(item);
            }

            lastIndex += 1;
            return isCreate;
        }

        private bool RequireItem(int index, out ScrollListItem item)
        {
            var isCreate = false;
            if (items.TryGetValue(index, out item))
            {
                if (item.version < 0)
                {
                    isCreate = true;
                }
            }
            else
            {
                var count = cachedItems.Count;
                if (count > 0)
                {
                    var last = count - 1;
                    item = cachedItems[last];
                    cachedItems.RemoveAt(last);
                }
                else
                {
                    item = CreateItem();
                    if (item == null)
                    {
                        return false;
                    }
                }

                item.index = index;
                item.go.SetActive(true);

                if (setItemNameWithIndex)
                {
                    item.go.name = index.ToString();
                }

                items.Add(index, item);
                isCreate = true;
            }

            item.version = version;
            return isCreate;
        }

        private ScrollListItem CreateItem()
        {
            if (itemPrefab == null)
            {
                Log.Error("ScrollDynamicList itemPrefab is null", this);
                return null;
            }
            
            var go = Instantiate(itemPrefab, content);
            var rect = go.GetComponent<RectTransform>();
            rect.anchorMin = Vector2.up;
            rect.anchorMax = Vector2.up;
            rect.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);

            var item = new ScrollListItem { go = go, tran = rect };
            return item;
        }

        private void RecycleItems()
        {
            var list = ListPool.Get<ScrollListItem>();
            foreach (var item in items.Values)
            {
                if (item.version != version)
                {
                    list.Add(item);
                }
            }

            foreach (var item in list)
            {
                RecycleItem(item);
            }

            ListPool.Release(list);
        }

        private void RecycleItem(ScrollListItem item)
        {
            items.Remove(item.index);
            item.go.SetActive(false);
            cachedItems.Add(item);
        }

        private void OnRectTransformDimensionsChange()
        {
            MarkDirty(ScrollDirtyType.Dimensions);
        }

        private void MarkDirty(ScrollDirtyType type, bool stop = false)
        {
            if (stop)
            {
                StopMovement();
            }

            dirtyType |= type;
        }

        private void ClearAllItemVersion()
        {
            foreach (var item in items.Values)
            {
                item.version = -1;
            }
        }

        private float GetItemSize(ScrollListItem item)
        {
            if (provider != null)
            {
                return provider.GetItemSize(item.index, item.tran);
            }

            return 0;
        }

        private void OnCreateItem(ScrollListItem item)
        {
            InvokeItemUpdate(item);
            item.size = GetItemSize(item);
        }

        private void InvokeItemUpdate(ScrollListItem item)
        {
            if (provider != null)
            {
                provider.OnItemUpdate(item.index, item.tran);
            }
        }

        private void JumpInternal()
        {
            if (jumpIndex != null)
            {
                firstIndex = jumpIndex.Value;
                if (firstIndex >= itemCount)
                {
                    firstIndex = itemCount - 1;
                }

                if (firstIndex < 0)
                {
                    firstIndex = 0;
                }

                content.anchoredPosition = Vector2.zero;
                jumpIndex = null;
            }

            if (itemCount <= 0)
            {
                firstIndex = 0;
            }
            else if (firstIndex >= itemCount)
            {
                firstIndex = itemCount - 1;
            }
            else if (firstIndex < 0)
            {
                firstIndex = 0;
            }
            
            if (jumpPosition != null)
            {
                content.anchoredPosition = jumpPosition.Value;
                jumpPosition = null;
            }
        }

        public void StopMovement()
        {
            scrollRect.StopMovement();
        }
        
        public int GetCount()
        {
            return itemCount;
        }

        public ScrollRectEx GetScrollRect()
        {
            return scrollRect;
        }
        
        public int GetFirstIndex()
        {
            return firstIndex;
        }

        public int GetLastIndex()
        {
            return lastIndex;
        }

        public int GetFirstItem(out Transform tran, out Vector2 contentOffset)
        {
            ScrollListItem item = null;
            var contentPosition = content.anchoredPosition.y;
            for (var i = firstIndex; i < lastIndex; i++)
            {
                if (items.TryGetValue(i, out item))
                {
                    var sizeWithSpacing = item.size + spacing;
                    if (sizeWithSpacing <= contentPosition)
                    {
                        contentPosition -= sizeWithSpacing;
                    }
                    else
                    {
                        break;
                    }
                }
                else
                {
                    break;
                }
            }

            if (item != null)
            {
                tran = item.tran;
                contentOffset.x = contentPosition;
                contentOffset.y = viewportSize.y + contentPosition;

                return item.index;
            }

            tran = null;
            contentOffset = Vector2.zero;
            return -1;
        }

        public int GetLastItem(out Transform tran, out Vector2 contentOffset)
        {
            ScrollListItem item = null;
            var contentPosition = content.anchoredPosition.y - content.rect.size.y;
            var bottomPosition = -viewportSize.y;
            for (var i = lastIndex - 1; i >= firstIndex; i--)
            {
                if (items.TryGetValue(i, out item))
                {
                    contentPosition += item.size;
                    if (contentPosition < bottomPosition)
                    {
                        contentPosition += spacing;
                    }
                    else
                    {
                        break;
                    }
                }
                else
                {
                    break;
                }
            }

            if (item != null)
            {
                tran = item.tran;
                contentOffset.x = contentPosition;
                contentOffset.y = viewportSize.y + contentPosition;

                return item.index;
            }

            tran = null;
            contentOffset = Vector2.zero;
            return -1;
        }
    }
}