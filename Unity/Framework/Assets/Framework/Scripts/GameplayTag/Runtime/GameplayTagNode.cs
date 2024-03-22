using System.Collections.Generic;

namespace Framework.GameplayTags
{
    public class GameplayTagNode
    {
        public readonly GameplayTag tag;
        public readonly int depth;
        public readonly GameplayTagContainer singleContainer;
        public readonly GameplayTagNode parent;
        public readonly List<GameplayTagNode> childs = new List<GameplayTagNode>();

        public GameplayTagNode(GameplayTag tag, int depth, GameplayTagContainer singleContainer, GameplayTagNode parent)
        {
            this.tag = tag;
            this.depth = depth;
            this.singleContainer = singleContainer;
            this.parent = parent;
        }
    }
}