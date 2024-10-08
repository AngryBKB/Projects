using System.Collections.Generic;
using UnityEngine;

namespace Examples
{
    public class QuadTree
    {
        private readonly QuadNode root;
        private readonly int maxDepth;
        public const int MaxChildCount = 4;

        public Bounds2D Bounds
        {
            get
            {
                return root.Bounds;
            }
        }

        public int MaxDepth
        {
            get
            {
                return maxDepth;
            }
        }

        public QuadTree(Bounds2D bounds, int maxDepth = 5)
        {
            this.maxDepth = maxDepth;
            root = new QuadNode(this, 0, bounds);
        }

        public void Insert(INodeBehaviour data)
        {
            root.Insert(data);
        }

        public void Query(Vector2 queryPosition, List<INodeBehaviour> nodes)
        {
            root.Query(queryPosition, nodes);
        }

        public void Query(Bounds2D queryBounds, List<INodeBehaviour> nodes)
        {
            root.Query(queryBounds, nodes);
        }

#if UNITY_EDITOR
        public void DrawGizmos()
        {
            root.DrawGizmos();
        }
#endif
    }
}