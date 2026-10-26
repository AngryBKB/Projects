using System;
using UnityEngine;

namespace Framework.Core.Game
{
    public partial class ScrollList
    {
        [SerializeField]
        private HorizontalLayoutSettings horizontalLayoutSettings = new HorizontalLayoutSettings() { cellSize = 100 };
        
        [Serializable]
        public struct HorizontalLayoutSettings
        {
            public float paddingLeft;
            public float paddingRight;
            public float cellSize;
            public float spacing;
            public bool keepCenter;

            [NonSerialized]
            public float? centerPaddingLeft;
            [NonSerialized]
            public float? centerPaddingRight;

            public float finalPaddingLeft
            {
                get
                {
                    if (keepCenter && centerPaddingLeft != null)
                    {
                        return centerPaddingLeft.Value;
                    }

                    return paddingLeft;
                }
            }

            public float finalPaddingRight
            {
                get
                {
                    if (keepCenter && centerPaddingRight != null)
                    {
                        return centerPaddingRight.Value;
                    }

                    return paddingRight;
                }
            }

            public float GetStartAt(int index)
            {
                var pos = finalPaddingLeft;
                if (index > 0)
                {
                    pos = finalPaddingLeft + index * (cellSize + spacing);
                }

                return pos;
            }

            public float GetSize(int count)
            {
                return GetItemSize(count) + finalPaddingLeft + finalPaddingRight;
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
                return obj is HorizontalLayoutSettings other && Equals(other);
            }

            public override int GetHashCode()
            {
                return HashCode.Combine(paddingLeft, paddingRight, cellSize, spacing, keepCenter);
            }

            public bool Equals(HorizontalLayoutSettings other)
            {
                return Mathf.Approximately(paddingLeft, other.paddingLeft) && Mathf.Approximately(paddingRight, other.paddingRight) && Mathf.Approximately(cellSize, other.cellSize) && Mathf.Approximately(spacing, other.spacing) && keepCenter == other.keepCenter;
            }

            public static bool operator ==(HorizontalLayoutSettings left, HorizontalLayoutSettings right)
            {
                return left.Equals(right);
            }

            public static bool operator !=(HorizontalLayoutSettings left, HorizontalLayoutSettings right)
            {
                return !(left == right);
            }
        }

        private Vector2 GetHorizontalStartAt(int index)
        {
            return new Vector2(-horizontalLayoutSettings.GetStartAt(index), 0);
        }
        
        private void RefreshHorizontal()
        {
            if (isRefillDirty)
            {
                if (horizontalLayoutSettings.keepCenter)
                {
                    var x = horizontalLayoutSettings.GetItemSize(itemCount);
                    if (x < viewportSize.x)
                    {
                        var padding = (viewportSize.x - x) / 2;
                        horizontalLayoutSettings.centerPaddingLeft = padding;
                        horizontalLayoutSettings.centerPaddingRight = padding;
                    }
                    else
                    {
                        horizontalLayoutSettings.centerPaddingLeft = null;
                        horizontalLayoutSettings.centerPaddingRight = null;
                    }
                }

                contentSize.x = horizontalLayoutSettings.GetSize(itemCount);
                content.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, contentSize.x);
            }
            
            if ((dirtyType & ScrollDirtyType.Dimensions) != 0)
            {
                content.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, viewportSize.y);
            }
            
            JumpInternal();

            if (itemCount <= 0)
            {
                firstIndex = 0;
                lastIndex = 0;
                RecycleItems();
                return;
            }
            
            var startRenderPos = -content.anchoredPosition.x;
            if (startRenderPos < 0)
            {
                startRenderPos = 0;
            }
            // else
            // {
            //     var maxEndPos = contentSize.x - viewportSize.x;
            //     if (startRenderPos > maxEndPos)
            //     {
            //         startRenderPos = maxEndPos;
            //     }
            // }
            
            var unitSize = horizontalLayoutSettings.cellSize + horizontalLayoutSettings.spacing;
            var startIndex = Mathf.FloorToInt((startRenderPos - horizontalLayoutSettings.finalPaddingLeft + horizontalLayoutSettings.spacing) / unitSize);
            startIndex = Math.Max(startIndex, 0);
            
            var startPos = horizontalLayoutSettings.GetStartAt(startIndex);

            var newCellSize = new Vector2(horizontalLayoutSettings.cellSize, viewportSize.y);
            var isCellSizeChange = CheckCellSize(newCellSize);

            firstIndex = startIndex;
            var maxPosition = startRenderPos + viewportSize.x;
            while (startIndex < itemCount)
            {
                var isCreate = RequireItem(startIndex, out var item);
                if (item == null)
                {
                    break;
                }

                if (isCreate || isCellSizeChange)
                {
                    item.SetSizeAndPosition(cellSize, new Vector2(startPos, 0));
                }
                
                if (isCreate)
                {
                    InvokeItemUpdate(item);
                }

                startIndex += 1;
                startPos += unitSize;
                if (startPos >= maxPosition)
                {
                    break;
                }
            }

            lastIndex = startIndex > 0 ? startIndex - 1 : 0;
            RecycleItems();
        }

        public HorizontalLayoutSettings GetHorizontalLayoutSettings()
        {
            return horizontalLayoutSettings;
        }

        public void SetHorizontalLayoutSettings(in HorizontalLayoutSettings layoutSettings)
        {
            if (horizontalLayoutSettings == layoutSettings)
            {
                return;
            }
            
            horizontalLayoutSettings = layoutSettings;
            MarkDirty(ScrollDirtyType.Refill, true);
        }
    }
}