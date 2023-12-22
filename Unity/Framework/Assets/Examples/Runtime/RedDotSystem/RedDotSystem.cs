using System.Collections.Generic;
using Framework.Core;

public class RedDotSystem : Singleton<RedDotSystem>
{
    private readonly Dictionary<string, RedDotTree> trees = new Dictionary<string, RedDotTree>();

    private RedDotSystem()
    {
        
    }

    public RedDotNode AddNode(string key)
    {
        var names = key.Split('.');
        if (names != null && names.Length > 0)
        {
            var name = names[0];
            if (!trees.TryGetValue(name, out var tree))
            {
                tree = new RedDotTree(name);
                trees.Add(name, tree);
            }
            
            return tree.AddNode(names, 1);
        }

        return null;
    }

    public void AddNodes(string[] keys)
    {
        var count = keys.Length;
        for (var i = 0; i < count; i++)
        {
            var key = keys[i];
            var names = key.Split('.');
            if (names != null && names.Length > 0)
            {
                var name = names[0];
                if (!trees.TryGetValue(name, out var tree))
                {
                    tree = new RedDotTree(name);
                    trees.Add(name, tree);
                }

                tree.AddNode(names, 1);
            }
        }
    }

    public void SetValue(string key, int value)
    {
        var names = key.Split('.');
        if (names != null && names.Length > 0)
        {
            var name = names[0];
            if (trees.TryGetValue(name, out var tree))
            {
                if (tree.TryFindRedDotNode(names, out var node, 1))
                {
                    node.SetValue(value);
                }
            }
        }
    }

    public bool TryFindRedDotNode(string key, out RedDotNode redDotNode)
    {
        var names = key.Split('.');
        if (names != null && names.Length > 0)
        {
            if (trees.TryGetValue(names[0], out var tree))
            {
                return tree.TryFindRedDotNode(names, out redDotNode, 1);
            }
        }

        redDotNode = null;
        return false;
    }
}