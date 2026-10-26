using System;
using UnityEngine;

namespace Framework.Core.Game
{
    public partial class ScrollList
    {
        [SerializeField]
        private GridLayoutSettings gridLayoutSettings = new GridLayoutSettings() { cellSize = new Vector2(100, 100) };

        [SerializeField]
        private GridAxis gridAxis = GridAxis.Horizontal;

        [SerializeField]
        private GridConstraint gridConstraint = GridConstraint.Flexible;

        [SerializeField]
        private int gridConstraintCount = 2;
        
        private int horizontalCount;
        private int verticalCount;
        
        [Serializable]
        public struct GridLayoutSettings
        {
            public float paddingLeft;
            public float paddingRight;
            public float paddingTop;
            public float paddingBottom;
            public Vector2 cellSize;
            public Vector2 spacing;
            public bool keepCenterHorizontal;
            public bool keepCenterVertical;

            [NonSerialized]
            public float? centerPaddingLeft;
            [NonSerialized]
            public float? centerPaddingRight;
            [NonSerialized]
            public float? centerPaddingTop;
            [NonSerialized]
            public float? centerPaddingBottom;

            public float finalPaddingLeft
            {
                get
                {
                    if (keepCenterHorizontal && centerPaddingLeft != null)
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
                    if (keepCenterHorizontal && centerPaddingRight != null)
                    {
                        return centerPaddingRight.Value;
                    }

                    return paddingRight;
                }
            }

            public float finalPaddingTop
            {
                get
                {
                    if (keepCenterVertical && centerPaddingTop != null)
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
                    if (keepCenterVertical && centerPaddingBottom != null)
                    {
                        return centerPaddingBottom.Value;
                    }

                    return paddingBottom;
                }
            }

            public Vector2 GetStartAt(int horizontalIndex, int verticalIndex)
            {
                return new Vector2(GetStartHorizontalAt(horizontalIndex), GetStartVerticalAt(verticalIndex));
            }
            
            public float GetStartHorizontalAt(int index)
            {
                var pos = finalPaddingLeft;
                if (index > 0)
                {
                    pos += index * (cellSize.x + spacing.x);
                }

                return pos;
            }

            public float GetStartVerticalAt(int index)
            {
                var pos = -finalPaddingTop;
                if (index > 0)
                {
                    pos -= index * (cellSize.y + spacing.y);
                }

                return pos;
            }

            public Vector2 GetSize(int horizontalCount, int verticalCount)
            {
                var size = GetItemSize(horizontalCount, verticalCount);
                size.x += finalPaddingLeft + finalPaddingRight;
                size.y += finalPaddingTop + finalPaddingBottom;
                
                return size;
            }
            
            public Vector2 GetItemSize(int horizontalCount, int verticalCount)
            {
                var size = Vector2.zero;
                size.x = horizontalCount * cellSize.x;
                if (horizontalCount > 1)
                {
                    size.x += (horizontalCount - 1) * spacing.x;
                }
                
                size.y = verticalCount * cellSize.y;
                if (verticalCount > 1)
                {
                    size.y += (verticalCount - 1) * spacing.y;
                }

                return size;
            }
            
            public override bool Equals(object obj)
            {
                return obj is GridLayoutSettings other && Equals(other);
            }

            public override int GetHashCode()
            {
                return HashCode.Combine(paddingLeft, paddingRight, paddingTop, paddingBottom, cellSize, spacing, keepCenterHorizontal, keepCenterVertical);
            }

            public bool Equals(GridLayoutSettings other)
            {
                return Mathf.Approximately(paddingLeft, other.paddingLeft) && Mathf.Approximately(paddingRight, other.paddingRight) && Mathf.Approximately(paddingTop, other.paddingTop) && Mathf.Approximately(paddingBottom, other.paddingBottom) && cellSize == other.cellSize && spacing == other.spacing && keepCenterHorizontal == other.keepCenterHorizontal && keepCenterVertical == other.keepCenterVertical;
            }

            public static bool operator ==(GridLayoutSettings left, GridLayoutSettings right)
            {
                return left.Equals(right);
            }

            public static bool operator !=(GridLayoutSettings left, GridLayoutSettings right)
            {
                return !(left == right);
            }
        }
        
        public enum GridAxis
        {
            /// <summary>
            /// Horizontal axis
            /// </summary>
            Horizontal = 0,
            /// <summary>
            /// Vertical axis.
            /// </summary>
            Vertical = 1
        }
        
        public enum GridConstraint
        {
            /// <summary>
            /// Don't constrain the number of rows or columns.
            /// </summary>
            Flexible = 0,
            /// <summary>
            /// Constrain the number of columns to a specified number.
            /// </summary>
            FixedColumnCount = 1,
            /// <summary>
            /// Constraint the number of rows to a specified number.
            /// </summary>
            FixedRowCount = 2
        }
        
        private Vector2 GetGridStartAt(int index)
        {
            int horizontalIndex;
            int verticalIndex;
            
            if (gridAxis == GridAxis.Horizontal)
            {
                if (horizontalCount <= 0)
                {
                    return Vector2.zero;
                }

                horizontalIndex = index % horizontalCount;
                verticalIndex = index / horizontalCount;
            }
            else
            {
                if (verticalCount <= 0)
                {
                    return Vector2.zero;
                }

                verticalIndex = index % verticalCount;
                horizontalIndex = index / verticalCount;
            }

            return -gridLayoutSettings.GetStartAt(horizontalIndex, verticalIndex);
        }

        private void RefreshGrid()
        {
            if (isRefillDirty)
            {
                CalcCount();

                if (gridLayoutSettings.keepCenterHorizontal || gridLayoutSettings.keepCenterVertical)
                {
                    var size = gridLayoutSettings.GetItemSize(horizontalCount, verticalCount);
                    if (gridLayoutSettings.keepCenterHorizontal)
                    {
                        if (size.x < viewportSize.x)
                        {
                            var padding = (viewportSize.x - size.x) / 2;
                            gridLayoutSettings.centerPaddingLeft = padding;
                            gridLayoutSettings.centerPaddingRight = padding;
                        }
                        else
                        {
                            gridLayoutSettings.centerPaddingLeft = null;
                            gridLayoutSettings.centerPaddingRight = null;
                        }
                    }
                    
                    if (gridLayoutSettings.keepCenterVertical)
                    {
                        if (size.y < viewportSize.y)
                        {
                            var padding = (viewportSize.y - size.y) / 2;
                            gridLayoutSettings.centerPaddingTop = padding;
                            gridLayoutSettings.centerPaddingBottom = padding;
                        }
                        else
                        {
                            gridLayoutSettings.centerPaddingTop = null;
                            gridLayoutSettings.centerPaddingBottom = null;
                        }
                    }
                }
                
                contentSize = gridLayoutSettings.GetSize(horizontalCount, verticalCount);
                content.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, contentSize.x);
                content.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, contentSize.y);
            }
            
            JumpInternal();

            if (itemCount <= 0 || horizontalCount <= 0 || verticalCount <= 0)
            {
                firstIndex = 0;
                lastIndex = 0;
                RecycleItems();
                return;
            }

            var startRenderPosX = -content.anchoredPosition.x;
            if (startRenderPosX < 0)
            {
                startRenderPosX = 0;
            }
            // else
            // {
            //     var maxEndPos = contentSize.x - viewportSize.x;
            //     if (startRenderPosX > maxEndPos)
            //     {
            //         startRenderPosX = maxEndPos;
            //     }
            // }

            var startRenderPosY = content.anchoredPosition.y;
            if (startRenderPosY < 0)
            {
                startRenderPosY = 0;
            }
            // else
            // {
            //     var maxEndPos = contentSize.y - viewportSize.y;
            //     if (startRenderPosY > maxEndPos)
            //     {
            //         startRenderPosY = maxEndPos;
            //     }
            // }

            var startIndex = 0;
            var startPos = Vector2.zero;

            var unitSize = new Vector2(gridLayoutSettings.cellSize.x + gridLayoutSettings.spacing.x, gridLayoutSettings.cellSize.y + gridLayoutSettings.spacing.y);
            if (gridAxis == GridAxis.Horizontal)
            {
                startIndex = Mathf.FloorToInt((startRenderPosX - gridLayoutSettings.finalPaddingLeft + gridLayoutSettings.spacing.x) / unitSize.x);
                startIndex = Math.Max(startIndex, 0);

                startPos.x = gridLayoutSettings.GetStartHorizontalAt(startIndex);
                
                var index = Mathf.FloorToInt((startRenderPosY - gridLayoutSettings.finalPaddingTop + gridLayoutSettings.spacing.y) / unitSize.y);
                index = Math.Max(index, 0);
                
                startPos.y = gridLayoutSettings.GetStartVerticalAt(index);
                startIndex += index * horizontalCount;
            }
            else if (gridAxis == GridAxis.Vertical)
            {
                startIndex = Mathf.FloorToInt((startRenderPosY - gridLayoutSettings.finalPaddingTop + gridLayoutSettings.spacing.y) / unitSize.y);
                startIndex = Math.Max(startIndex, 0);

                startPos.y = gridLayoutSettings.GetStartVerticalAt(startIndex);
                
                var index = Mathf.FloorToInt((startRenderPosX - gridLayoutSettings.finalPaddingLeft + gridLayoutSettings.spacing.x) / unitSize.x);
                index = Math.Max(index, 0);

                startPos.x = gridLayoutSettings.GetStartHorizontalAt(index);
                startIndex += index * verticalCount;
            }

            var isCellSizeChange = CheckCellSize(gridLayoutSettings.cellSize);

            var maxPositionX = startRenderPosX + viewportSize.x;
            var maxPositionY = -startRenderPosY - viewportSize.y;

            firstIndex = startIndex;
            var originStartPos = startPos;
            var originStarIndex = startIndex;
            while (startIndex < itemCount)
            {
                var isCreate = RequireItem(startIndex, out var item);
                if (item == null)
                {
                    break;
                }

                if (isCreate || isCellSizeChange)
                {
                    item.SetSizeAndPosition(cellSize, startPos);
                }
                
                if (isCreate)
                {
                    InvokeItemUpdate(item);
                }
                
                startIndex += 1;
                if (gridAxis == GridAxis.Horizontal)
                {
                    var endPos = startPos.x + unitSize.x;
                    if (endPos >= maxPositionX || startIndex % horizontalCount == 0)
                    {
                        endPos = startPos.y - unitSize.y;
                        if (endPos <= maxPositionY)
                        {
                            break;
                        }

                        originStarIndex += horizontalCount;
                        startIndex = originStarIndex;
                        startPos = new Vector2(originStartPos.x, endPos);
                    }
                    else
                    {
                        startPos.x = endPos;
                    }
                }
                else if (gridAxis == GridAxis.Vertical)
                {
                    var endPos = startPos.y - unitSize.y;
                    if (endPos <= maxPositionY || startIndex % verticalCount == 0)
                    {
                        endPos = startPos.x + unitSize.x;
                        if (endPos >= maxPositionX)
                        {
                            break;
                        }

                        originStarIndex += verticalCount;
                        startIndex = originStarIndex;
                        startPos = new Vector2(endPos, originStartPos.y);
                    }
                    else
                    {
                        startPos.y = endPos;
                    }
                }
            }

            lastIndex = startIndex > 0 ? startIndex - 1 : 0;
            RecycleItems();
        }

        private void CalcCount()
        {
            horizontalCount = 0;
            verticalCount = 0;

            if (itemCount <= 0)
            {
                return;
            }
            
            if (gridConstraint == GridConstraint.Flexible)
            {
                if (gridAxis == GridAxis.Horizontal)
                {
                    var size = viewportSize.x - gridLayoutSettings.paddingLeft - gridLayoutSettings.paddingRight;
                    var unit = gridLayoutSettings.cellSize.x + gridLayoutSettings.spacing.x;
                    var count = size > 0 && unit > 0 ? Mathf.FloorToInt((size + gridLayoutSettings.spacing.x) / unit) : 1;
                    CalcCount(Math.Max(1, count), itemCount, out horizontalCount, out verticalCount);
                }
                else if (gridAxis == GridAxis.Vertical)
                {
                    var size = viewportSize.y - gridLayoutSettings.paddingTop - gridLayoutSettings.paddingBottom;
                    var unit = gridLayoutSettings.cellSize.y + gridLayoutSettings.spacing.y;
                    var count = size > 0 && unit > 0 ? Mathf.FloorToInt((size + gridLayoutSettings.spacing.y) / unit) : 1;
                    CalcCount(Math.Max(1, count), itemCount, out verticalCount, out horizontalCount);
                }
            }
            else if (gridConstraint == GridConstraint.FixedColumnCount)
            {
                CalcCount(Math.Max(1, gridConstraintCount), itemCount, out horizontalCount, out verticalCount);
            }
            else if (gridConstraint == GridConstraint.FixedRowCount)
            {
                CalcCount(Math.Max(1, gridConstraintCount), itemCount, out verticalCount, out horizontalCount);
            }
            else
            {
                throw new ArgumentOutOfRangeException();
            }
        }

        private static void CalcCount(int count, int totalCount, out int count1, out int count2)
        {
            if (count <= 0 || totalCount <= 0)
            {
                count1 = 0;
                count2 = 0;
                return;
            }

            if (totalCount > count)
            {
                count1 = count;
                count2 = totalCount / count;
                if (totalCount % count != 0)
                {
                    count2 += 1;
                }
            }
            else
            {
                count1 = totalCount;
                count2 = 1;
            }
        }
        
        public GridLayoutSettings GetGridLayoutSettings()
        {
            return gridLayoutSettings;
        }

        public void SetGridLayoutSettings(in GridLayoutSettings layoutSettings)
        {
            if (gridLayoutSettings == layoutSettings)
            {
                return;
            }
            
            gridLayoutSettings = layoutSettings;
            MarkDirty(ScrollDirtyType.Refill, true);
        }

        public GridAxis GetGridAxis()
        {
            return gridAxis;
        }

        public void SetGridAxis(GridAxis axis)
        {
            if (gridAxis == axis)
            {
                return;
            }
            
            gridAxis = axis;
            MarkDirty(ScrollDirtyType.Refill, true);
        }

        public GridConstraint GetGridConstraint()
        {
            return gridConstraint;
        }

        public void SetGridConstraint(GridConstraint constraint)
        {
            if (gridConstraint == constraint)
            {
                return;
            }
            
            gridConstraint = constraint;
            MarkDirty(ScrollDirtyType.Refill, true);
        }

        public int GetGridConstraintCount()
        {
            return gridConstraintCount;
        }

        public void SetGridConstraintCount(int constraintCount)
        {
            if (gridConstraintCount == constraintCount)
            {
                return;
            }
            
            gridConstraintCount = constraintCount;
            MarkDirty(ScrollDirtyType.Refill, true);
        }
    }
}