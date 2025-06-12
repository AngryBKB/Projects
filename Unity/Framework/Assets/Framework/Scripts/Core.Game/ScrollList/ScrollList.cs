using System;
using System.Collections.Generic;
using UnityEngine;
using Framework.Pool;
using UnityEngine.UI;

namespace Framework.Core.Game
{
    [RequireComponent(typeof(ScrollRect))]
    [DisallowMultipleComponent]
    [DefaultExecutionOrder(10000)]
    public partial class ScrollList : MonoBehaviour
    {
        [SerializeField]
        private GameObject itemPrefab;
        
        [SerializeField]
        private LayoutType layoutType = LayoutType.Horizontal;

        private readonly Dictionary<int, ScrollListItem> items = new Dictionary<int, ScrollListItem>(16);
        private readonly List<ScrollListItem> cachedItems = new List<ScrollListItem>(16);
        private ScrollRect scrollRect;
        private RectTransform content;
        private RectTransform viewport;
        private Vector2 viewportSize;
        private Vector2 cellSize;
        private int version;
        private int itemCount;
        private int? scrollToIndex;
        private Vector2? scrollToPosition;
        private int firstIndex;
        private int lastIndex;
        private bool isDirty;
        private Action<int, Transform> itemUpdateFunc;
        
        public enum LayoutType
        {
            Horizontal,
            Vertical,
            Grid,
        }
        
        private class ScrollListItem
        {
            public int index;
            public int version;
            public GameObject go;
            public RectTransform tran;
        }
        
        private void Awake()
        {
            scrollRect = GetComponent<ScrollRect>();
            content = scrollRect.content;
            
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
                MarkDirty(true);
            }
        }
#endif

        private void OnEnable()
        {
            scrollRect.onValueChanged.AddListener(OnScrollRectValueChanged);
            MarkDirty(true);
        }

        private void OnDisable()
        {
            scrollRect.onValueChanged.RemoveListener(OnScrollRectValueChanged);
        }

        private void OnScrollRectValueChanged(Vector2 _)
        {
            MarkDirty();
        }

        public void StartInit(int count, Action<int, Transform> updateFunc)
        {
            itemUpdateFunc = updateFunc;
            RefreshCount(count);
        }

        public void StartInit(int count, Action<int, Transform> updateFunc, int scrollTo)
        {
            scrollToIndex = scrollTo;
            StartInit(count, updateFunc);
        }

        public void RefreshCount(int count)
        {
            itemCount = count;
            MarkDirty(true, true);
        }

        public void Refresh()
        {
            MarkDirty();
        }

        public void ScrollTo(int index)
        {
            scrollToIndex = index;
            MarkDirty(true, true);
        }

        public void ScrollTo(Vector2 position)
        {
            scrollToPosition = position;
            MarkDirty(true, true);
        }

        private void ScrollToInternal()
        {
            ScrollToIndexInternal();
            ScrollToPositionInternal();
        }

        private void ScrollToIndexInternal()
        {
            if (scrollToIndex.HasValue)
            {
                var scrollTo = scrollToIndex.Value;
                switch (layoutType)
                {
                    case LayoutType.Horizontal:
                        ScrollHorizontalTo(scrollTo);
                        break;
                    case LayoutType.Vertical:
                        ScrollVerticalTo(scrollTo);
                        break;
                    case LayoutType.Grid:
                        ScrollGridTo(scrollTo);
                        break;
                    default:
                        throw new ArgumentOutOfRangeException();
                }

                scrollToIndex = null;
            }
        }

        private void ScrollToPositionInternal()
        {
            if (scrollToPosition.HasValue)
            {
                var position = scrollToPosition.Value;
                if (position.x > 0)
                {
                    position.x = 0;
                }
                else
                {
                    var viewportSizeX = viewportSize.x;
                    var endPos = content.rect.width + position.x;
                    if (endPos < viewportSizeX)
                    {
                        position.x += Math.Min(viewportSizeX - endPos, -position.x);
                    }
                }

                if (position.y < 0)
                {
                    position.y = 0;
                }
                else
                {
                    var viewportSizeY = viewportSize.y;
                    var endPos = content.rect.height - position.y;
                    if (endPos < viewportSizeY)
                    {
                        position.y -= Math.Min(viewportSizeY - endPos, position.y);
                    }
                }

                content.localPosition = position;
                scrollToPosition = null;
            }
        }

        private void LateUpdate()
        {
            if (isDirty)
            {
                isDirty = false;
                RefreshScroll();
            }
        }

        public void ForceUpdate()
        {
            isDirty = false;
            RefreshScroll();
        }

        private void RefreshScroll()
        {
            version += 1;
            if (version >= int.MaxValue)
            {
                version = 1;
            }

            viewportSize = viewport.rect.size;
            switch (layoutType)
            {
                case LayoutType.Horizontal:
                    RefreshHorizontal();
                    break;
                case LayoutType.Vertical:
                    RefreshVertical();
                    break;
                case LayoutType.Grid:
                    RefreshGrid();
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        private void RecycleItems()
        {
            var list = ListPool<ScrollListItem>.Get();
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

            ListPool<ScrollListItem>.Release(list);
        }
        
        private void RecycleAllItems()
        {
            foreach (var item in items.Values)
            {
                item.go.SetActive(false);
                cachedItems.Add(item);
            }
            
            items.Clear();
        }

        private void ClearAllItemVersion()
        {
            foreach (var item in items.Values)
            {
                item.version = -1;
            }
        }
        
        private void RecycleItem(int index)
        {
            if (items.TryGetValue(index, out var item))
            {
                RecycleItem(item);
            }
        }

        private void RecycleItem(ScrollListItem item)
        {
            items.Remove(item.index);
            item.go.SetActive(false);
            cachedItems.Add(item);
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
                }

                item.index = index;
                item.go.SetActive(true);
            
                items.Add(index, item);
                isCreate = true;
            }

            if (isCreate)
            {
                item.go.name = index.ToString();
            }

            item.version = version;
            return isCreate;
        }

        private ScrollListItem CreateItem()
        {
            var go = Instantiate(itemPrefab, Vector3.zero, Quaternion.identity, content);
            var rect = go.GetComponent<RectTransform>();
            rect.anchorMin = Vector2.up;
            rect.anchorMax = Vector2.up;
            rect.pivot = Vector2.up;

            var item = new ScrollListItem { go = go, tran = rect };
            return item;
        }

        private void MarkDirty(bool clear = false, bool stop = false)
        {
            if (clear)
            {
                ClearAllItemVersion();
            }

            if (stop)
            {
                scrollRect.StopMovement();
            }
            
            isDirty = true;
        }
        
        private void OnRectTransformDimensionsChange()
        {
            MarkDirty(true);
        }

        public void SetLayoutType(LayoutType type)
        {
            layoutType = type;
            MarkDirty(true, true);
        }

        public void ClearScrollTo()
        {
            scrollToIndex = null;
            scrollToPosition = null;
        }

        public int GetFirstIndex()
        {
            return firstIndex;
        }

        public int GetLastIndex()
        {
            return lastIndex;
        }
    }
}