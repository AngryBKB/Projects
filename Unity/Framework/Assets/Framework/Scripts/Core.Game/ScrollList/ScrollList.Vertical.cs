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
            
            public float GetStartAt(int index)
            {
                var pos = -paddingTop;
                if (index > 0)
                {
                    pos -= index * (cellSize + spacing);
                }

                return pos;
            }
            
            public float GetSize(int count)
            {
                var size = paddingTop + count * cellSize + paddingBottom;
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
                return HashCode.Combine(paddingTop, paddingBottom, cellSize, spacing);
            }

            public bool Equals(VerticalLayoutSettings other)
            {
                return Mathf.Approximately(paddingTop, other.paddingTop) && Mathf.Approximately(paddingBottom, other.paddingBottom) && Mathf.Approximately(cellSize, other.cellSize) && Mathf.Approximately(spacing, other.spacing);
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
        
        private void ScrollVerticalTo(int index)
        {
            scrollToPosition = new Vector2(0, -verticalLayoutSettings.GetStartAt(index));
            ScrollToPositionInternal();
        }
        
        private void RefreshVertical()
        {
            var contentHeight = verticalLayoutSettings.GetSize(itemCount);
            content.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, contentHeight);
            
            ScrollToInternal();
            
            var startRenderPos = content.localPosition.y;
            if (startRenderPos < 0)
            {
                startRenderPos = 0;
            }
            else
            {
                var maxEndPos = contentHeight - viewportSize.y;
                if (startRenderPos > maxEndPos)
                {
                    startRenderPos = maxEndPos;
                }
                
                startRenderPos = -startRenderPos;
            }
            
            // var startIndex = 0;
            // var startPos = -verticalLayoutSettings.paddingTop;
            // for (; startIndex < itemCount; startIndex++)
            // {
            //     var endPos = startPos - verticalLayoutSettings.cellSize;
            //     if (endPos <= startRenderPos)
            //     {
            //         break;
            //     }
            //
            //     startPos = endPos - verticalLayoutSettings.spacing;
            // }

            var startIndex = FindVerticalFirstIndex(startRenderPos);
            var startPos = verticalLayoutSettings.GetStartAt(startIndex);

            var newCellSize = new Vector2(viewportSize.x, verticalLayoutSettings.cellSize);
            var isCellSizeChange = false;
            if (cellSize != newCellSize)
            {
                isCellSizeChange = true;
                cellSize = newCellSize;
            }

            firstIndex = startIndex;
            var maxPosition = startRenderPos - viewportSize.y;
            while (startIndex < itemCount)
            {
                var isCreate = RequireItem(startIndex, out var item);
                if (isCreate)
                {
                    item.tran.localPosition = new Vector3(0, startPos, 0);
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
                
                startPos -= verticalLayoutSettings.cellSize + verticalLayoutSettings.spacing;
                if (startPos <= maxPosition)
                {
                    break;
                }
                
                startIndex += 1;
            }

            lastIndex = startIndex;
            RecycleItems();
        }
        
        private int FindVerticalFirstIndex(float pos)
        {
            var l = 0;
            var r = itemCount - 1;
            while (l < r)
            {
                var m = (l + r) / 2;
                var mPos = verticalLayoutSettings.GetStartAt(m) - verticalLayoutSettings.cellSize;
                if (mPos <= pos)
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
            MarkDirty(true);
        }
    }
}