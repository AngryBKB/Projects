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

            public float GetStartAt(int index)
            {
                var pos = paddingLeft;
                if (index > 0)
                {
                    pos = paddingLeft + index * (cellSize + spacing);
                }

                return pos;
            }

            public float GetSize(int count)
            {
                var size = paddingLeft + count * cellSize + paddingRight;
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
                return HashCode.Combine(paddingLeft, paddingRight, cellSize, spacing);
            }

            public bool Equals(HorizontalLayoutSettings other)
            {
                return Mathf.Approximately(paddingLeft, other.paddingLeft) && Mathf.Approximately(paddingRight, other.paddingRight) && Mathf.Approximately(cellSize, other.cellSize) && Mathf.Approximately(spacing, other.spacing);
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

        private void ScrollHorizontalTo(int index)
        {
            scrollToPosition = new Vector2(-horizontalLayoutSettings.GetStartAt(index), 0);
            ScrollToPositionInternal();
        }
        
        private void RefreshHorizontal()
        {
            var contentWidth = horizontalLayoutSettings.GetSize(itemCount);
            content.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, contentWidth);
            
            ScrollToInternal();
            
            var startRenderPos = -content.localPosition.x;
            if (startRenderPos < 0)
            {
                startRenderPos = 0;
            }
            else
            {
                var maxEndPos = contentWidth - viewportSize.x;
                if (startRenderPos > maxEndPos)
                {
                    startRenderPos = maxEndPos;
                }
            }

            // var startIndex = 0;
            // var startPos = horizontalLayoutSettings.paddingLeft;
            // for (; startIndex < itemCount; startIndex++)
            // {
            //     var endPos = startPos + horizontalLayoutSettings.cellSize;
            //     if (endPos >= startRenderPos)
            //     {
            //         break;
            //     }
            //
            //     startPos = endPos + horizontalLayoutSettings.spacing;
            // }

            var startIndex = FindHorizontalFirstIndex(startRenderPos);
            var startPos = horizontalLayoutSettings.GetStartAt(startIndex);

            var newCellSize = new Vector2(horizontalLayoutSettings.cellSize, viewportSize.y);
            var isCellSizeChange = false;
            if (cellSize != newCellSize)
            {
                isCellSizeChange = true;
                cellSize = newCellSize;
            }

            firstIndex = startIndex;
            var maxPosition = startRenderPos + viewportSize.x;
            while (startIndex < itemCount)
            {
                var isCreate = RequireItem(startIndex, out var item);
                if (isCreate)
                {
                    item.tran.localPosition = new Vector3(startPos, 0, 0);
                    if (itemUpdateFunc != null)
                    {
                        itemUpdateFunc(startIndex, item.tran);
                    }
                }

                if (isCreate || isCellSizeChange)
                {
                    item.tran.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, cellSize.x);
                    item.tran.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, cellSize.y);
                }
                
                startPos += horizontalLayoutSettings.cellSize + horizontalLayoutSettings.spacing;
                if (startPos >= maxPosition)
                {
                    break;
                }
                
                startIndex += 1;
            }

            lastIndex = startIndex;
            RecycleItems();
        }

        private int FindHorizontalFirstIndex(float pos)
        {
            var l = 0;
            var r = itemCount - 1;
            while (l < r)
            {
                var m = (l + r) / 2;
                var mPos = horizontalLayoutSettings.GetStartAt(m) + horizontalLayoutSettings.cellSize;
                if (mPos >= pos)
                {
                    r = m;
                }
                else
                {
                    l = m + 1;
                }
            }
            
            return r;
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
            MarkDirty(true);
        }
    }
}