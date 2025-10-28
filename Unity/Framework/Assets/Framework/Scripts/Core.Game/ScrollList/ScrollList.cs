using System;
using UnityEngine;
using Framework.Pool;
using UnityEngine.UI;
using System.Collections.Generic;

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

        [SerializeField]
        private bool setItemNameWithIndex = true;

        private readonly Dictionary<int, ScrollListItem> items = new Dictionary<int, ScrollListItem>(16);
        private readonly List<ScrollListItem> cachedItems = new List<ScrollListItem>(16);
        private ScrollRect scrollRect;
        private RectTransform content;
        private RectTransform viewport;
        private Vector2 viewportSize;
        private Vector2 contentSize;
        private Vector2 cellSize;
        private int version;
        private int itemCount;
        private int? scrollToIndex;
        private Vector2? scrollToPosition;
        private int firstIndex;
        private int lastIndex;
        private DirtyType dirtyType = DirtyType.None;
        private bool isDeleteItems;
        public event Action<int, Transform> onItemUpdate;
        public event Action<int, Transform> onItemRemove;
        public event Action onUpdateFinish;
        
        private bool isDirty
        {
            get
            {
                return dirtyType != DirtyType.None;
            }
        }

        private bool isDirtyCount
        {
            get
            {
                return (dirtyType & DirtyType.Setting) != 0;
            }
        }
        
        public enum LayoutType
        {
            Horizontal,
            Vertical,
            Grid,
        }

        [Flags]
        public enum DirtyType
        {
            None = 0,
            Position = 1,
            Setting = 2,
            All = Position | Setting,
        }
        
        private class ScrollListItem
        {
            public int index;
            public int version;
            public GameObject go;
            public RectTransform tran;

            public void SetSizeAndPosition(in Vector2 cellSize, in Vector2 position)
            {
                tran.sizeDelta = cellSize;
                
                var pivot = tran.pivot;
                tran.anchoredPosition = new Vector2(position.x + cellSize.x * pivot.x, position.y - cellSize.y * (1 - pivot.y));
            }
        }
        
        private void Awake()
        {
            scrollRect = GetComponent<ScrollRect>();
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
                MarkDirty(DirtyType.All, true);
            }
        }
#endif

        private void OnEnable()
        {
            scrollRect.onValueChanged.AddListener(OnScrollRectValueChanged);
            MarkDirty(DirtyType.All, true);
        }

        private void OnDisable()
        {
            scrollRect.onValueChanged.RemoveListener(OnScrollRectValueChanged);
        }

        private void OnScrollRectValueChanged(Vector2 _)
        {
            MarkDirty();
        }

        public void SetEvents(Action<int, Transform> itemUpdateFunc, Action<int, Transform> itemRemoveFunc= null, Action updateFinishFunc = null)
        {
            onItemUpdate = itemUpdateFunc;
            onItemRemove = itemRemoveFunc;
            onUpdateFinish = updateFinishFunc;
        }

        public void Init(int count, int scrollTo = -1)
        {
            if (scrollTo >= 0)
            {
                scrollToIndex = scrollTo;
            }
            else
            {
                scrollToIndex = null;
            }
            
            RefreshCount(count);
        }

        public void RefreshCount(int count)
        {
            itemCount = count;
            MarkDirty(DirtyType.All, true);
        }

        public void Refresh()
        {
            MarkDirty();
        }

        public void ScrollTo(int index)
        {
            scrollToIndex = index;
            MarkDirty(DirtyType.Position, true, true);
        }

        public void ScrollTo(Vector2 position)
        {
            scrollToPosition = position;
            MarkDirty(DirtyType.Position, true, true);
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
                    var endPos = contentSize.x + position.x;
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
                    var endPos = contentSize.y - position.y;
                    if (endPos < viewportSizeY)
                    {
                        position.y -= Math.Min(viewportSizeY - endPos, position.y);
                    }
                }

                content.anchoredPosition = position;
                scrollToPosition = null;
            }
        }

        private void LateUpdate()
        {
            if (isDirty)
            {
                RefreshScroll();
            }
        }

        public void ForceUpdate()
        {
            RefreshScroll();
        }

        private void RefreshScroll()
        {
            version += 1;
            if (version >= int.MaxValue)
            {
                version = 1;
            }

            DeleteAllItems();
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

            if (onUpdateFinish != null)
            {
                onUpdateFinish();
            }
            
            dirtyType = DirtyType.None;
        }

        private void DeleteAllItems()
        {
            if (!isDeleteItems)
            {
                return;
            }

            RecycleAllItems();

            foreach (var item in cachedItems)
            {
                Destroy(item.go);
            }

            cachedItems.Clear();
            isDeleteItems = false;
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
            var list = ListPool<ScrollListItem>.Get();
            list.AddRange(items.Values);
            
            items.Clear();

            foreach (var item in list)
            {
                RecycleItem(item);
            }
            
            ListPool<ScrollListItem>.Release(list);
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
            if (onItemRemove != null)
            {
                onItemRemove(item.index, item.tran);
            }
            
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

                if (setItemNameWithIndex)
                {
                    item.go.name = StringUtility.ToString(index);
                }
                
                items.Add(index, item);
                isCreate = true;
            }

            item.version = version;
            return isCreate;
        }

        private ScrollListItem CreateItem()
        {
            var go = Instantiate(itemPrefab, content);
            var rect = go.GetComponent<RectTransform>();
            rect.anchorMin = Vector2.up;
            rect.anchorMax = Vector2.up;
            //rect.pivot = Vector2.up;
            rect.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);

            var item = new ScrollListItem { go = go, tran = rect };
            return item;
        }

        private void MarkDirty(DirtyType type = DirtyType.Position, bool clear = false, bool stop = false)
        {
            if (clear)
            {
                ClearAllItemVersion();
            }

            if (stop)
            {
                scrollRect.StopMovement();
            }

            dirtyType |= type;
        }
        
        private void OnRectTransformDimensionsChange()
        {
            MarkDirty(DirtyType.All, true);
        }

        public void SetItemPrefab(GameObject prefab)
        {
            if (itemPrefab == prefab)
            {
                return;
            }
            
            itemPrefab = prefab;
            isDeleteItems = true;
            MarkDirty(DirtyType.Position, true);
        }

        public LayoutType GetLayoutType()
        {
            return layoutType;
        }
        
        public void SetLayoutType(LayoutType type)
        {
            if (type == layoutType)
            {
                return;
            }
            
            layoutType = type;
            MarkDirty(DirtyType.All, true);
        }

        public void StopMovement()
        {
            scrollRect.StopMovement();
        }

        public void ClearScrollTo()
        {
            scrollToIndex = null;
            scrollToPosition = null;
        }

        public ScrollRect GetScrollRect()
        {
            return scrollRect;
        }
        
        public RectTransform GetContent()
        {
            return content;
        }
        
        public int GetFirstIndex()
        {
            return firstIndex;
        }

        public int GetLastIndex()
        {
            return lastIndex;
        }

        private bool CheckCellSize(in Vector2 newCellSize)
        {
            if (cellSize != newCellSize)
            {
                cellSize = newCellSize;
                return true;
            }

            return false;
        }
    }
}