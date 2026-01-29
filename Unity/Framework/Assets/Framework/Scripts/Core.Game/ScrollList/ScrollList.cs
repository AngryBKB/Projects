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

        public IScrollListProvider provider;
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
        private int? jumpIndex;
        private Vector2? jumpPosition;
        private int firstIndex;
        private int lastIndex;
        private DirtyType dirtyType = DirtyType.None;
        private bool isDeleteItems;
        
        private bool isDirty
        {
            get
            {
                return dirtyType != DirtyType.None;
            }
        }

        private bool isRefillDirty
        {
            get
            {
                return (dirtyType & DirtyType.Refill) != 0;
            }
        }
        
        public enum LayoutType
        {
            Horizontal,
            Vertical,
            Grid,
        }

        [Flags]
        private enum DirtyType
        {
            None = 0,
            Refill = 1 << 0,
            Scroll = 1 << 1,
            Dimensions = 1 << 2,
            All = Refill | Scroll | Dimensions,
        }
        
        private class ScrollListItem
        {
            public int index;
            public int version;
            public GameObject go;
            public RectTransform tran;

            public void SetSizeAndPosition(in Vector2 cellSize, in Vector2 position)
            {
                tran.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, cellSize.x);
                tran.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, cellSize.y);
                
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
                MarkDirty(DirtyType.All);
            }
        }
#endif

        private void OnEnable()
        {
            scrollRect.onValueChanged.AddListener(OnScrollRectValueChanged);
            MarkDirty(DirtyType.All);
        }

        private void OnDisable()
        {
            scrollRect.onValueChanged.RemoveListener(OnScrollRectValueChanged);
        }

        private void OnScrollRectValueChanged(Vector2 _)
        {
            MarkDirty(DirtyType.Scroll);
        }

        public void RefreshItems()
        {
            MarkDirty(DirtyType.Scroll);
        }
        
        public void RefillItems(int count)
        {
            itemCount = count;
            MarkDirty(DirtyType.Refill, true);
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
            MarkDirty(DirtyType.Scroll, true);
        }

        public void JumpTo(Vector2 position)
        {
            jumpPosition = position;
            MarkDirty(DirtyType.Scroll, true);
        }
        
        public void JumpTo(int index, Vector2 position)
        {
            jumpIndex = index;
            jumpPosition = position;
            MarkDirty(DirtyType.Scroll, true);
        }

        public void ForceUpdate()
        {
            RefreshScroll();
        }

        private void JumpInternal()
        {
            JumpIndexInternal();
            JumpPositionInternal();
        }

        private void JumpIndexInternal()
        {
            if (jumpIndex.HasValue)
            {
                var index = jumpIndex.Value;
                switch (layoutType)
                {
                    case LayoutType.Horizontal:
                        JumpHorizontal(index);
                        break;
                    case LayoutType.Vertical:
                        JumpVertical(index);
                        break;
                    case LayoutType.Grid:
                        JumpGrid(index);
                        break;
                    default:
                        throw new ArgumentOutOfRangeException();
                }

                jumpIndex = null;
            }
        }

        private void JumpPositionInternal()
        {
            if (jumpPosition.HasValue)
            {
                var position = jumpPosition.Value;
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
                jumpPosition = null;
            }
        }

        private void LateUpdate()
        {
            if (isDirty)
            {
                RefreshScroll();
                dirtyType = DirtyType.None;
            }
        }

        private void RefreshScroll()
        {
            version += 1;
            if (version >= int.MaxValue)
            {
                version = 1;
            }

            DeleteAllItems();
            if (isRefillDirty)
            {
                ClearAllItemVersion();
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

            InvokeUpdateFinish();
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
            InvokeItemRemove(item.index, item.tran);
            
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

        private void MarkDirty(DirtyType type, bool stop = false)
        {
            if (stop)
            {
                StopMovement();
            }

            dirtyType |= type;
        }
        
        private void OnRectTransformDimensionsChange()
        {
            MarkDirty(DirtyType.Dimensions);
        }

        public void SetItemPrefab(GameObject prefab)
        {
            if (itemPrefab == prefab)
            {
                return;
            }
            
            itemPrefab = prefab;
            isDeleteItems = true;
            MarkDirty(DirtyType.Scroll);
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

        public void ClearJump()
        {
            jumpIndex = null;
            jumpPosition = null;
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

        private void InvokeItemUpdate(int index, Transform tran)
        {
            if (provider != null)
            {
                provider.OnItemUpdate(index, tran);
            }
        }
        
        private void InvokeItemRemove(int index, Transform tran)
        {
            if (provider != null)
            {
                provider.OnItemRemove(index, tran);
            }
        }
        
        private void InvokeUpdateFinish()
        {
            if (provider != null)
            {
                provider.OnUpdateFinish();
            }
        }
    }
}