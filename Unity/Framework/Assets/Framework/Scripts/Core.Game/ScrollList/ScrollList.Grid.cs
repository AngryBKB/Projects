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
                var size = Vector2.zero;
                size.x = paddingLeft + horizontalCount * cellSize.x + paddingRight;
                if (horizontalCount > 1)
                {
                    size.x += (horizontalCount - 1) * spacing.x;
                }
                
                size.y = paddingTop + verticalCount * cellSize.y + paddingBottom;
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
                return HashCode.Combine(paddingLeft, paddingRight, cellSize, spacing);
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
            ScrollToPositionInternal();
        }

        private void RefreshGrid()
        {
            CalcCount();
            
            var contentSize = gridLayoutSettings.GetSize(horizontalCount, verticalCount);
            content.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, contentSize.x);
            content.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, contentSize.y);
            
            ScrollToInternal();

            var contentWidth = contentSize.x;
            var startRenderPosX = -content.localPosition.x;
            if (startRenderPosX < 0)
            {
                startRenderPosX = 0;
            }
            else
            {
                var maxEndPos = contentWidth - viewportSize.x;
                if (startRenderPosX > maxEndPos)
                {
                    startRenderPosX = maxEndPos;
                }
            }

            var contentHeight = contentSize.y;
            var startRenderPosY = content.localPosition.y;
            if (startRenderPosY < 0)
            {
                startRenderPosY = 0;
            }
            else
            {
                var maxEndPos = contentHeight - viewportSize.y;
                if (startRenderPosY > maxEndPos)
                {
                    startRenderPosY = maxEndPos;
                }
                
                startRenderPosY = -startRenderPosY;
            }

            var startIndex = 0;
            var startPos = new Vector3(gridLayoutSettings.paddingLeft, -gridLayoutSettings.paddingTop);

            if (gridAxis == GridAxis.Horizontal)
            {
                // for (; startIndex < itemCount; startIndex++)
                // {
                //     var endPos = startPos.x + gridLayoutSettings.cellSize.x;
                //     if (endPos >= startRenderPosX)
                //     {
                //         break;
                //     }
                //
                //     startPos.x = endPos + gridLayoutSettings.spacing.x;
                // }

                startIndex = FindGridHorizontalFirstIndex(startRenderPosX);
                startPos.x = gridLayoutSettings.GetStartHorizontalAt(startIndex);

                // int o = startIndex;
                // for (; startIndex < itemCount; startIndex += horizontalCount)
                // {
                //     var endPos = startPos.y - gridLayoutSettings.cellSize.y;
                //     if (endPos <= startRenderPosY)
                //     {
                //         break;
                //     }
                //     
                //     startPos.y = endPos - gridLayoutSettings.spacing.y;
                // }
                
                var index = FindGridVerticalFirstIndex(startRenderPosY);
                startPos.y = gridLayoutSettings.GetStartVerticalAt(index);
                startIndex += index * horizontalCount;
            }
            else if (gridAxis == GridAxis.Vertical)
            {
                // for (; startIndex < itemCount; startIndex++)
                // {
                //     var endPos = startPos.y - gridLayoutSettings.cellSize.y;
                //     if (endPos <= startRenderPosY)
                //     {
                //         break;
                //     }
                //
                //     startPos.y = endPos - gridLayoutSettings.spacing.y;
                // }
                
                startIndex = FindGridVerticalFirstIndex(startRenderPosY);
                startPos.y = gridLayoutSettings.GetStartVerticalAt(startIndex);

                // for (; startIndex < itemCount; startIndex += verticalCount)
                // {
                //     var endPos = startPos.x + gridLayoutSettings.cellSize.x;
                //     if (endPos >= startRenderPosX)
                //     {
                //         break;
                //     }
                //     
                //     startPos.x = endPos + gridLayoutSettings.spacing.y;
                // }

                var index = FindGridHorizontalFirstIndex(startRenderPosX);
                startPos.x = gridLayoutSettings.GetStartHorizontalAt(index);
                startIndex += index * verticalCount;
            }

            var newCellSize = gridLayoutSettings.cellSize;
            var isCellSizeChange = false;
            if (cellSize != newCellSize)
            {
                isCellSizeChange = true;
                cellSize = newCellSize;
            }

            var maxPositionX = startRenderPosX + viewportSize.x;
            var maxPositionY = startRenderPosY - viewportSize.y;

            firstIndex = startIndex;
            var originStartPos = startPos;
            var originStarIndex = startIndex;
            while (startIndex < itemCount)
            {
                var isCreate = RequireItem(startIndex, out var item);
                if (isCreate)
                {
                    item.tran.localPosition = startPos;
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
                
                startIndex += 1;
                if (gridAxis == GridAxis.Horizontal)
                {
                    var endPos = startPos.x + gridLayoutSettings.cellSize.x + gridLayoutSettings.spacing.x;
                    if (endPos >= maxPositionX || startIndex % horizontalCount == 0)
                    {
                        endPos = startPos.y - gridLayoutSettings.cellSize.y - gridLayoutSettings.spacing.y;
                        if (endPos <= maxPositionY)
                        {
                            break;
                        }

                        originStarIndex += horizontalCount;
                        startIndex = originStarIndex;
                        startPos = new Vector3(originStartPos.x, endPos);
                    }
                    else
                    {
                        startPos.x = endPos;
                    }
                }
                else if (gridAxis == GridAxis.Vertical)
                {
                    var endPos = startPos.y - gridLayoutSettings.cellSize.y - gridLayoutSettings.spacing.y;
                    if (endPos <= maxPositionY || startIndex % verticalCount == 0)
                    {
                        endPos = startPos.x + gridLayoutSettings.cellSize.x + gridLayoutSettings.spacing.x;
                        if (endPos >= maxPositionX)
                        {
                            break;
                        }

                        originStarIndex += verticalCount;
                        startIndex = originStarIndex;
                        startPos = new Vector3(endPos, originStartPos.y);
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
            if (gridConstraint == GridConstraint.Flexible)
            {
                if (gridAxis == GridAxis.Horizontal)
                {
                    var size = viewportSize.x - gridLayoutSettings.paddingLeft - gridLayoutSettings.paddingRight;
                    var count = (int)(size / (gridLayoutSettings.cellSize.x + gridLayoutSettings.spacing.x));

                    var count1 = count + 1;
                    if (count1 * gridLayoutSettings.cellSize.x + count * gridLayoutSettings.spacing.x <= size)
                    {
                        count = count1;
                    }

                    horizontalCount = count;
                    verticalCount = itemCount / horizontalCount;
                    if (itemCount % horizontalCount != 0)
                    {
                        verticalCount += 1;
                    }
                }
                else if (gridAxis == GridAxis.Vertical)
                {
                    var size = viewportSize.y - gridLayoutSettings.paddingTop - gridLayoutSettings.paddingBottom;
                    var count = (int)(size / (gridLayoutSettings.cellSize.y + gridLayoutSettings.spacing.y));

                    var count1 = count + 1;
                    if (count1 * gridLayoutSettings.cellSize.y + count * gridLayoutSettings.spacing.y <= size)
                    {
                        count = count1;
                    }

                    verticalCount = count;
                    horizontalCount = itemCount / verticalCount;
                    if (itemCount % verticalCount != 0)
                    {
                        horizontalCount += 1;
                    }
                }
            }
            else if (gridConstraint == GridConstraint.FixedColumnCount)
            {
                horizontalCount = gridConstraintCount;
                verticalCount = itemCount / horizontalCount;
                if (itemCount % horizontalCount != 0)
                {
                    verticalCount += 1;
                }
            }
            else if (gridConstraint == GridConstraint.FixedRowCount)
            {
                verticalCount = gridConstraintCount;
                horizontalCount = itemCount / verticalCount;
                if (itemCount % verticalCount != 0)
                {
                    horizontalCount += 1;
                }
            }
            else
            {
                horizontalCount = 0;
                verticalCount = 0;
            }
        }
        
        private int FindGridHorizontalFirstIndex(float pos)
        {
            var l = 0;
            var r = horizontalCount - 1;
            while (l < r)
            {
                var m = (l + r) / 2;
                var mPos = gridLayoutSettings.GetStartHorizontalAt(m) + gridLayoutSettings.cellSize.x;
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
        
        private int FindGridVerticalFirstIndex(float pos)
        {
            var l = 0;
            var r = verticalCount - 1;
            while (l < r)
            {
                var m = (l + r) / 2;
                var mPos = gridLayoutSettings.GetStartVerticalAt(m) - gridLayoutSettings.cellSize.y;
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
            MarkDirty(true);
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
            MarkDirty(true);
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
            MarkDirty(true);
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
            MarkDirty(true);
        }
    }
}