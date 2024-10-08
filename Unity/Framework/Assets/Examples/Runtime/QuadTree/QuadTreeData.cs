using System;
using System.Collections.Generic;
using UnityEngine;

namespace Examples
{
    public class QuadTreeData : ScriptableObject
    {
        public Bounds2D bounds2D;
        public List<NodeData> nodeDatas = new List<NodeData>();
    }

    [Serializable]
    public struct NodeData
    {
        public string assetPath;
        public Bounds2D bounds;
    }
}