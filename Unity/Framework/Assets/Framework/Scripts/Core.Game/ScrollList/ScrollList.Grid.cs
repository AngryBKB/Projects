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

            public Vector2 GetStartAt(int horizontalIndex, int verticalIndex)
            {
                return new Vector2(GetStartHorizontalAt(horizontalIndex), GetStartVerticalAt(verticalIndex));
            }
            
            public float GetStartHorizontalAt(int index)
            {
                var pos = paddingLeft;
                if (index > 0)
                {
                    pos += index * (cellSize.x + spacing.x);
                }

                return pos;
            }

            public float GetStartVerticalAt(int index)
            {
                var pos = -paddingTop;
                if (index > 0)
                {
                    pos -= index * (cellSize.y + spacing.y);
                }

                return pos;
            }

            public Vector2 GetSize(int horizontalCount, int verticalCount)
            {
                var size = GetItemSize(horizontalCount, verticalCount);
                size.x += paddingLeft + paddingRight;
                size.y += paddingTop + paddingBottom;
                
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
                return Mathf.Approximately(paddingLeft, other.paddingLeft) && Mathf.Approximately(paddingRight, other.paddingRight) && Mathf.Approximately(paddingTop, other.paddingTop) && Mathf.Approximately(paddingBottom, other.paddingBottom) && cellSize == other.cellSize && spacing == other.spacing;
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
        
        private void ScrollGridTo(int index)
        {
            int horizontalIndex;
            int verticalIndex;
            
            if (gridAxis == GridAxis.Horizontal)
            {
                horizontalIndex = index % horizontalCount;
                verticalIndex = index / horizontalCount;
            }
            else
            {
                verticalIndex = index % verticalCount;
                horizontalIndex = index / verticalCount;
            }

            scrollToPosition = -gridLayoutSettings.GetStartAt(horizontalIndex, verticalIndex);
        }

        private void RefreshGrid()
        {
            if (isDirtyCount)
            {
                CalcCount();

                if (gridLayoutSettings.keepCenterHorizontal || gridLayoutSettings.keepCenterVertical)
                {
                    var size = gridLayoutSettings.GetItemSize(horizontalCount, verticalCount);
                    if (gridLayoutSettings.keepCenterHorizontal)
                    {
                        if (size.x < viewportSize.x)
                        {
                            gridLayoutSettings.paddingLeft = (viewportSize.x - size.x) / 2;
                        }
                        else
                        {
                            gridLayoutSettings.paddingLeft = 0;
                        }

                        gridLayoutSettings.paddingRight = 0;
                    }
                    
                    if (gridLayoutSettings.keepCenterVertical)
                    {
                        if (size.y < viewportSize.y)
                        {
                            gridLayoutSettings.paddingTop = (viewportSize.y - size.y) / 2;
                        }
                        else
                        {
                            gridLayoutSettings.paddingTop = 0;
                        }

                        gridLayoutSettings.paddingBottom = 0;
                    }
                }
                
                contentSize = gridLayoutSettings.GetSize(horizontalCount, verticalCount);
                content.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, contentSize.x);
                content.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, contentSize.y);
            }
            
            ScrollToInternal();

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
                startIndex = Mathf.FloorToInt((startRenderPosX - gridLayoutSettings.paddingLeft + gridLayoutSettings.spacing.x) / unitSize.x);
                startIndex = Math.Max(startIndex, 0);

                startPos.x = gridLayoutSettings.GetStartHorizontalAt(startIndex);
                
                var index = Mathf.FloorToInt((startRenderPosY - gridLayoutSettings.paddingTop + gridLayoutSettings.spacing.y) / unitSize.y);
                index = Math.Max(index, 0);
                
                startPos.y = gridLayoutSettings.GetStartVerticalAt(index);
                startIndex += index * horizontalCount;
            }
            else if (gridAxis == GridAxis.Vertical)
            {
                startIndex = Mathf.FloorToInt((startRenderPosY - gridLayoutSettings.paddingTop + gridLayoutSettings.spacing.y) / unitSize.y);
                startIndex = Math.Max(startIndex, 0);

                startPos.y = gridLayoutSettings.GetStartVerticalAt(startIndex);
                
                var index = Mathf.FloorToInt((startRenderPosX - gridLayoutSettings.paddingLeft + gridLayoutSettings.spacing.x) / unitSize.x);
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
                if (isCreate || isCellSizeChange)
                {
                    item.SetSize(cellSize);
                }
                
                if (isCreate)
                {
                    item.tran.anchoredPosition = startPos;
                    if (onItemUpdate != null)
                    {
                        onItemUpdate(startIndex, item.tran);
                    }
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

            lastIndex = startIndex - 1;
            RecycleItems();
        }

        private void CalcCount()
        {
            horizontalCount = 0;
            verticalCount = 0;
            
            if (gridConstraint == GridConstraint.Flexible)
            {
                if (gridAxis == GridAxis.Horizontal)
                {
                    var size = viewportSize.x - gridLayoutSettings.paddingLeft - gridLayoutSettings.paddingRight;
                    if (size > 0)
                    {
                        var count = Mathf.FloorToInt((size + gridLayoutSettings.spacing.x) / (gridLayoutSettings.cellSize.x + gridLayoutSettings.spacing.x));
                        if (count > 0)
                        {
                            CalcCount(count, itemCount, out horizontalCount, out verticalCount);
                        }
                    }
                }
                else if (gridAxis == GridAxis.Vertical)
                {
                    var size = viewportSize.y - gridLayoutSettings.paddingTop - gridLayoutSettings.paddingBottom;
                    if (size > 0)
                    {
                        var count = Mathf.FloorToInt((size + gridLayoutSettings.spacing.y) / (gridLayoutSettings.cellSize.y + gridLayoutSettings.spacing.y));
                        if (count > 0)
                        {
                            CalcCount(count, itemCount, out verticalCount, out horizontalCount);
                        }
                    }
                }
            }
            else if (gridConstraint == GridConstraint.FixedColumnCount)
            {
                CalcCount(gridConstraintCount, itemCount, out horizontalCount, out verticalCount);
            }
            else if (gridConstraint == GridConstraint.FixedRowCount)
            {
                CalcCount(gridConstraintCount, itemCount, out verticalCount, out horizontalCount);
            }
            else
            {
                throw new ArgumentOutOfRangeException();
            }
        }

        private static void CalcCount(int count, int totalCount, out int count1, out int count2)
        {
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
            MarkDirty(DirtyType.Setting, true);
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
            MarkDirty(DirtyType.Setting, true);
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
            MarkDirty(DirtyType.Setting, true);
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
            MarkDirty(DirtyType.Setting, true);
        }
    }
}