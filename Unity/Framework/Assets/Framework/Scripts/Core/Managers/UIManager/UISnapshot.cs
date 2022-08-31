using System.Collections.Generic;

namespace Framework.Core
{
    public class UISnapshotNode
    {
        public readonly int id;
        public readonly object[] args;

        public UISnapshotNode(int id, object[] args)
        {
            this.id = id;
            this.args = args;
        }
    }
    
    public class UISnapshot
    {
        public readonly List<UISnapshotNode> nodes = new List<UISnapshotNode>();
    }
}