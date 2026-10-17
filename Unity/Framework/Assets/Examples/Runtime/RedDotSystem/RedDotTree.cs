using Framework.GameplayTags;

namespace Examples
{
    public class RedDotTree
    {
        private readonly RedDotNode root;

        public RedDotTree(GameplayTag tag)
        {
            root = new RedDotNode(tag, null);
            InitNode(root, tag);
        }

        private static void InitNode(RedDotNode parent, GameplayTag tag)
        {
            using var tags = GameplayTagContainerPool.Get();
            var temp = tags;
            tag.GetGameplayTagChilds(ref temp, false);

            for (var i = 1; i < tags.Count; i++)
            {
                InitChild(parent, tags[i]);
            }
        }

        private static void InitChild(RedDotNode parent, GameplayTag tag)
        {
            if (!parent.TryFindChild(tag, out var child))
            {
                child = new RedDotNode(tag, parent);
                parent.AddChild(child);
            }

            InitNode(child, tag);
        }

        public RedDotNode AddNode(GameplayTagContainer tags, int index = 1)
        {
            var parent = root;
            for (var i = index; i < tags.Count; i++)
            {
                var tag = tags[i];
                if (!parent.TryFindChild(tag, out var node))
                {
                    node = new RedDotNode(tag, parent);
                    parent.AddChild(node);
                }

                parent = node;
            }

            return parent;
        }

        public bool TryFindRedDotNode(GameplayTagContainer tags, out RedDotNode redDotNode, int index = 1)
        {
            var node = root;
            for (var i = index; i < tags.Count; i++)
            {
                if (node.TryFindChild(tags[i], out var child))
                {
                    node = child;
                }
                else
                {
                    redDotNode = null;
                    return false;
                }
            }

            redDotNode = node;
            return true;
        }
    }
}
