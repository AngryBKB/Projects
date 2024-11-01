using System.Collections.Generic;
using Framework.Pool;
using UnityEngine;

namespace Examples
{
    public class QuadTreeSceneManager
    {
        private readonly QuadTree tree;
        private readonly HashSet<INodeBehaviour> openingNodes = new HashSet<INodeBehaviour>();
        private readonly HashSet<INodeBehaviour> closingNodes = new HashSet<INodeBehaviour>();
        private readonly HashSet<INodeBehaviour> openedNodes = new HashSet<INodeBehaviour>();

        private int maxProcessCount = 5;

        public QuadTreeSceneManager(Bounds2D bounds, int maxDepth = 5)
        {
            tree = new QuadTree(bounds, maxDepth);
        }

        public void Update()
        {
            var count = openingNodes.Count;
            if (count > 0)
            {
                count = Mathf.Min(count, maxProcessCount);
                var removes = ListPool<INodeBehaviour>.Get();
                foreach (var node in openingNodes)
                {
                    node.SwapIn();
                    removes.Add(node);
                    if (removes.Count == count)
                    {
                        break;
                    }
                }

                foreach (var remove in removes)
                {
                    openedNodes.Add(remove);
                    openingNodes.Remove(remove);
                }
                
                ListPool<INodeBehaviour>.Release(removes);
            }

            count = closingNodes.Count;
            if (count > 0)
            {
                count = Mathf.Min(count, maxProcessCount);
                var removes = ListPool<INodeBehaviour>.Get();
                foreach (var node in closingNodes)
                {
                    node.SwapOut();
                    removes.Add(node);
                    if (removes.Count == count)
                    {
                        break;
                    }
                }
                
                foreach (var remove in removes)
                {
                    closingNodes.Remove(remove);
                }
                
                ListPool<INodeBehaviour>.Release(removes);
            }
        }

        public void Insert(INodeBehaviour data)
        {
            tree.Insert(data);
        }

        public void Query(Vector2 position)
        {
            var datas = ListPool<INodeBehaviour>.Get();
            tree.Query(position, datas);
            CheckNodes(datas);

            ListPool<INodeBehaviour>.Release(datas);
        }

        public void Query(Bounds2D bounds)
        {
            var datas = ListPool<INodeBehaviour>.Get();
            tree.Query(bounds, datas);
            CheckNodes(datas);

            ListPool<INodeBehaviour>.Release(datas);
        }

        private void CheckNodes(List<INodeBehaviour> datas)
        {
            var removes = ListPool<INodeBehaviour>.Get();

            foreach (var data in openedNodes)
            {
                if (!datas.Remove(data))
                {
                    removes.Add(data);
                    closingNodes.Add(data);
                }
            }

            foreach (var data in removes)
            {
                openedNodes.Remove(data);
            }
            
            ListPool<INodeBehaviour>.Release(removes);

            foreach (var data in datas)
            {
                openingNodes.Add(data);
                closingNodes.Remove(data);
            }
        }
        
#if UNITY_EDITOR
        public void DrawGizmos()
        {
            tree.DrawGizmos();
        }
#endif
    }
}