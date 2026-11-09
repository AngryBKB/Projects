using System.Collections.Generic;
using Framework.Core;
using Framework.GameplayTags;
using Framework.Logger;

namespace Examples
{
    public class RedDotSystem : Singleton<RedDotSystem>
    {
        private readonly Dictionary<GameplayTag, RedDotTree> trees = new Dictionary<GameplayTag, RedDotTree>(GameplayTag.comparer);

        private RedDotSystem()
        {
        }

        public void InitNode(GameplayTag node)
        {
            if (!node.IsRoot)
            {
                Log.ErrorFormat("Node {0} is not a root node", node);
                return;
            }

            if (trees.TryGetValue(node, out var tree))
            {
                return;
            }

            tree = new RedDotTree(node);
            trees.Add(node, tree);
        }

        public void InitNodes(GameplayTagContainer tags)
        {
            var count = tags.Count;
            for (var i = 0; i < count; i++)
            {
                var tag = tags[i];
                InitNode(tag);
            }
        }

        public void SetValue(GameplayTag tag, int value)
        {
            using var tags = GameplayTagContainerPool.Get();
            var temp = tags;
            tag.GetGameplayTagParents(ref temp);

            if (tags.Count > 0)
            {
                var root = tags.First;
                if (trees.TryGetValue(root, out var tree))
                {
                    if (tree.TryFindRedDotNode(tags, out var node))
                    {
                        node.SetValue(value);
                    }
                    else
                    {
                        Log.ErrorFormat("Node {0} has no red dot node", tag);
                    }
                }
                else
                {
                    Log.ErrorFormat("Node {0} has no tree", root);
                }
            }
        }

        public bool TryFindRedDotNode(GameplayTag tag, out RedDotNode redDotNode)
        {
            using var tags = GameplayTagContainerPool.Get();
            var temp = tags;
            tag.GetGameplayTagParents(ref temp);

            if (tags.Count > 0)
            {
                if (trees.TryGetValue(tags.First, out var tree))
                {
                    return tree.TryFindRedDotNode(tags, out redDotNode);
                }
            }

            redDotNode = null;
            return false;
        }
    }
}
