using System;
using UnityEngine;

namespace Framework.Core.Game
{
    public partial class ScrollList
    {
        [SerializeField]
        private VerticalLayoutSettings verticalLayoutSettings = new VerticalLayoutSettings() { cellSize = 100 };
        
        [Serializable]
        public struct VerticalLayoutSettings
        {
            public float paddingTop;
            public float paddingBottom;
            public float cellSize;
            public float spacing;
            public bool keepCenter;

            [NonSerialized]
            public float? centerPaddingTop;
            [NonSerialized]
            public float? centerPaddingBottom;

            public float finalPaddingTop
            {
                get
                {
                    if (keepCenter && centerPaddingTop != null)
                    {
                        return centerPaddingTop.Value;
                    }

                    return paddingTop;
                }
            }
            
            public float finalPaddingBottom
            {
                get
                {
                    if (keepCenter && centerPaddingBottom != null)
                    {
                        return centerPaddingBottom.Value;
                    }

                    return paddingBottom;
                }
            }
            
            public float GetStartAt(int index)
            {
                var pos = -finalPaddingTop;
                if (index > 0)
                {
                    pos -= index * (cellSize + spacing);
                }

                return pos;
            }
            
            public float GetSize(int count)
            {
                return GetItemSize(count) + finalPaddingTop + finalPaddingBottom;
            }

            public float GetItemSize(int count)
            {
                var size = count * cellSize;
                if (count > 1)
                {
                    size += (count - 1) * spacing;
                }

                return size;
            }
            
            public override bool Equals(object obj)
            {
                return obj is VerticalLayoutSettings other && Equals(other);
            }

            public override int GetHashCode()
            {
                return HashCode.Combine(paddingTop, paddingBottom, cellSize, spacing, keepCenter);
            }

            public bool Equals(VerticalLayoutSettings other)
            {
                return Mathf.Approximately(paddingTop, other.paddingTop) && Mathf.Approximately(paddingBottom, other.paddingBottom) && Mathf.Approximately(cellSize, other.cellSize) && Mathf.Approximately(spacing, other.spacing) && keepCenter == other.keepCenter;
            }

            public static bool operator ==(VerticalLayoutSettings left, VerticalLayoutSettings right)
            {
                return left.Equals(right);
            }

            public static bool operator !=(VerticalLayoutSettings left, VerticalLayoutSettings right)
            {
                return !(left == right);
            }
        }
        
        private Vector2 GetVerticalStartAt(int index)
        {
            return new Vector2(0, -verticalLayoutSettings.GetStartAt(index));
        }
        
        private void RefreshVertical()
        {
            if (isRefillDirty)
            {
                if (verticalLayoutSettings.keepCenter)
                {
                    var y = verticalLayoutSettings.GetItemSize(itemCount);
                    if (y < viewportSize.y)
                    {
                        var padding = (viewportSize.y - y) / 2;
                        verticalLayoutSettings.centerPaddingTop = padding;
                        verticalLayoutSettings.centerPaddingBottom = padding;
                    }
                    else
                    {
                        verticalLayoutSettings.centerPaddingTop = null;
                        verticalLayoutSettings.centerPaddingBottom = null;
                    }
                }
                
                contentSize.y = verticalLayoutSettings.GetSize(itemCount);
                content.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, contentSize.y);
            }

            if ((dirtyType & ScrollDirtyType.Dimensions) != 0)
            {
                content.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, viewportSize.x);
            }
            
            JumpInternal();

            if (itemCount <= 0)
            {
                firstIndex = 0;
                lastIndex = 0;
                RecycleItems();
                return;
            }
            
            var startRenderPos = content.anchoredPosition.y;
            if (startRenderPos < 0)
            {
                startRenderPos = 0;
            }
            // else
            // {
            //     var maxEndPos = contentSize.y - viewportSize.y;
            //     if (startRenderPos > maxEndPos)
            //     {
            //         startRenderPos = maxEndPos;
            //     }
            // }
            
            var unitSize = verticalLayoutSettings.cellSize + verticalLayoutSettings.spacing;
            var startIndex = Mathf.FloorToInt((startRenderPos - verticalLayoutSettings.finalPaddingTop + verticalLayoutSettings.spacing) / unitSize);
            startIndex = Math.Max(startIndex, 0);

            var startPos = verticalLayoutSettings.GetStartAt(startIndex);

            var newCellSize = new Vector2(viewportSize.x, verticalLayoutSettings.cellSize);
            var isCellSizeChange = CheckCellSize(newCellSize);

            firstIndex = startIndex;
            var maxPosition = -startRenderPos - viewportSize.y;
            while (startIndex < itemCount)
            {
                var isCreate = RequireItem(startIndex, out var item);
                if (item == null)
                {
                    break;
                }

                if (isCreate || isCellSizeChange)
                {
                    item.SetSizeAndPosition(cellSize, new Vector2(0, startPos));
                }
                
                if (isCreate)
                {
                    InvokeItemUpdate(item);
                }

                startIndex += 1;
                startPos -= unitSize;
                if (startPos <= maxPosition)
                {
                    break;
                }
            }

            lastIndex = startIndex > 0 ? startIndex - 1 : 0;
            RecycleItems();
        }
        
        public VerticalLayoutSettings GetVerticalLayoutSettings()
        {
            return verticalLayoutSettings;
        }

        public void SetVerticalLayoutSettings(in VerticalLayoutSettings layoutSettings)
        {
            if (verticalLayoutSettings == layoutSettings)
            {
                return;
            }
            
            verticalLayoutSettings = layoutSettings;
            MarkDirty(ScrollDirtyType.Refill, true);
        }
    }
}