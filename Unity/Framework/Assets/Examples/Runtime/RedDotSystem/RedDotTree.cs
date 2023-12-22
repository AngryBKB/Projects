public class RedDotTree
{
    private readonly RedDotNode root;

    public RedDotTree(string name)
    {
        root = new RedDotNode(name, null);
    }
    
    public RedDotNode AddNode(string[] names, int index = 0)
    {
        var parent = root;
        for (var i = index; i < names.Length; i++)
        {
            if (!parent.TryFindChild(names[i], out var node))
            {
                node = new RedDotNode(names[i], parent);
                parent.AddChild(node);
            }

            parent = node;
        }

        return parent;
    }

    public bool TryFindRedDotNode(string[] names, out RedDotNode redDotNode, int index = 0)
    {
        var node = root;
        for (var i = index; i < names.Length; i++)
        {
            if (node.TryFindChild(names[i], out var child))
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