using System.Collections.Generic;
using UnityEngine;

namespace Examples
{
    public class QuadNode
    {
        private readonly QuadTree owner;
        private readonly int depth;
        private QuadNode[] childs = null; // 顺序 左上、左下、右下、右上
        private readonly List<INodeBehaviour> nodeDatas = new List<INodeBehaviour>();
        private Bounds2D bounds = new Bounds2D();
        
        public Bounds2D Bounds
        {
            get
            {
                return bounds;
            }
        }

        public QuadNode(QuadTree owner, int depth, Bounds2D bounds)
        {
            this.owner = owner;
            this.depth = depth;
            this.bounds = bounds;
        }

        public void Insert(INodeBehaviour data)
        {
            var insertBounds = data.GetBounds();
            if (!bounds.Contains(insertBounds))
            {
                return;
            }

            if (depth >= owner.MaxDepth || CrossSplitLine(insertBounds))
            {
                nodeDatas.Add(data);
            }
            else
            {
                if (childs == null)
                {
                    CreateChilds();
                }

                var count = childs.Length;
                for (var i = 0; i < count; i++)
                {
                    childs[i].Insert(data);
                }
            }
        }

        public void Query(Vector2 position, List<INodeBehaviour> nodes)
        {
            if (!bounds.Contains(position))
            {
                return;
            }
            
            nodes.AddRange(nodeDatas);
            if (childs != null)
            {
                var count = childs.Length;
                for (var i = 0; i < count; i++)
                {
                    childs[i].Query(position, nodes);
                }
            }
        }

        public void Query(Bounds2D queryBounds, List<INodeBehaviour> nodes)
        {
            if (!bounds.Intersects(queryBounds))
            {
                return;
            }
            
            foreach (var nodeData in nodeDatas)
            {
                if (nodeData.GetBounds().Intersects(queryBounds))
                {
                    nodes.Add(nodeData);
                }
            }
            
            if (childs != null)
            {
                var count = childs.Length;
                for (var i = 0; i < count; i++)
                {
                    childs[i].Query(queryBounds, nodes);
                }
            }
        }

        private void CreateChilds()
        {
            const int count = QuadTree.MaxChildCount;
            childs = new QuadNode[count];

            var childDepth = depth + 1;
            var center = bounds.Center;
            var size = bounds.Extents;
            var extents = size * 0.5f;

            childs[0] = new QuadNode(owner, childDepth, new Bounds2D(new Vector2(center.x - extents.x, center.y + extents.y), size));
            childs[1] = new QuadNode(owner, childDepth, new Bounds2D(new Vector2(center.x - extents.x, center.y - extents.y), size));
            childs[2] = new QuadNode(owner, childDepth, new Bounds2D(new Vector2(center.x + extents.x, center.y - extents.y), size));
            childs[3] = new QuadNode(owner, childDepth, new Bounds2D(new Vector2(center.x + extents.x, center.y + extents.y), size));
        }

        private bool CrossSplitLine(Bounds2D otherBounds)
        {
            var center = bounds.Center;
            var min = otherBounds.Min;
            var max = otherBounds.Max;
            if (min.x < center.x && max.x > center.x || min.y < center.y && max.y > center.y)
            {
                return true;
            }

            return false;
        }

#if UNITY_EDITOR
        public void DrawGizmos()
        {
            DebugHelper.DrawBounds(bounds);

            foreach (var nodeData in nodeDatas)
            {
                DebugHelper.DrawBounds(nodeData.GetBounds());
            }

            if (childs != null)
            {
                var count = childs.Length;
                for (var i = 0; i < count; i++)
                {
                    childs[i].DrawGizmos();
                }
            }
        }


#endif
    }
}