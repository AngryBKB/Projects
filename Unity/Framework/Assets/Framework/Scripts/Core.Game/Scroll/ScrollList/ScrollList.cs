using System;
using UnityEngine;
using Framework.Pool;
using Framework.Logger;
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
        private ScrollDirtyType dirtyType = ScrollDirtyType.None;
        private bool isDeleteItems;
        
        private bool isRefillDirty
        {
            get
            {
                return (dirtyType & ScrollDirtyType.Refill) != 0;
            }
        }
        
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
        
        public void ForceUpdate()
        {
            RefreshScroll();
            dirtyType = ScrollDirtyType.None;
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
                jumpPosition = GetStartAt(jumpIndex.Value);
                jumpIndex = null;
            }
        }

        private void JumpPositionInternal()
        {
            if (jumpPosition.HasValue)
            {
                var position = jumpPosition.Value;
                ClampPosition(ref position);

                content.anchoredPosition = position;
                jumpPosition = null;
            }
        }

        public Vector2 GetStartAt(int index)
        {
            switch (layoutType)
            {
                case LayoutType.Horizontal:
                    return GetHorizontalStartAt(index);
                case LayoutType.Vertical:
                    return GetVerticalStartAt(index);
                case LayoutType.Grid:
                    return GetGridStartAt(index);
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }
        
        private void ClampPosition(ref Vector2 position)
        {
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
        }

        private void LateUpdate()
        {
            if (dirtyType != ScrollDirtyType.None)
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

            DeleteAllItems();
            if (isRefillDirty)
            {
                ClearAllItemVersion();
            }

            if (itemCount > 0)
            {
                if (itemPrefab == null)
                {
                    Log.Error("ScrollList itemPrefab is null", this);
                    RecycleAllItems();
                    InvokeUpdateFinish();
                    return;
                }

                if (provider == null && isRefillDirty)
                {
                    Log.Error("ScrollList provider is null", this);
                }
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
        
        private void RecycleAllItems()
        {
            var list = ListPool.Get<ScrollListItem>();
            list.AddRange(items.Values);
            
            items.Clear();

            foreach (var item in list)
            {
                RecycleItem(item);
            }
            
            ListPool.Release(list);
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
            InvokeItemRemove(item);
            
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
                    if (item == null)
                    {
                        return false;
                    }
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
            if (itemPrefab == null)
            {
                Log.Error("ScrollList itemPrefab is null", this);
                return null;
            }

            var go = Instantiate(itemPrefab, content);
            var rect = go.GetComponent<RectTransform>();
            rect.anchorMin = Vector2.up;
            rect.anchorMax = Vector2.up;
            //rect.pivot = Vector2.up;
            rect.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);

            var item = new ScrollListItem { go = go, tran = rect };
            return item;
        }

        private void MarkDirty(ScrollDirtyType type, bool stop = false)
        {
            if (stop)
            {
                StopMovement();
            }

            dirtyType |= type;
        }
        
        private void OnRectTransformDimensionsChange()
        {
            MarkDirty(ScrollDirtyType.Dimensions);
        }

        public void SetItemPrefab(GameObject prefab)
        {
            if (itemPrefab == prefab)
            {
                return;
            }
            
            itemPrefab = prefab;
            isDeleteItems = true;
            MarkDirty(ScrollDirtyType.Refill);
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
            MarkDirty(ScrollDirtyType.All, true);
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

        public int GetItemCount()
        {
            return itemCount;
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

        private void InvokeItemUpdate(ScrollListItem item)
        {
            if (provider != null)
            {
                provider.OnItemUpdate(item.index, item.tran);
            }
        }
        
        private void InvokeItemRemove(ScrollListItem item)
        {
            if (provider != null)
            {
                provider.OnItemRemove(item.index, item.tran);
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