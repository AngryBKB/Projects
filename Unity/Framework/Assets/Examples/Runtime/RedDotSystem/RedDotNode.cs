using System;
using System.Collections.Generic;
using UnityEngine.Events;

public class RedDotNode
{
    private readonly string name;
    
    private readonly RedDotNode parent;
    private readonly Dictionary<string, RedDotNode> childs = new Dictionary<string, RedDotNode>();

    private int value;
    public UnityAction<int> onValueChanged;

    public RedDotNode(string name, RedDotNode parent)
    {
        this.name = name;
        this.parent = parent;
    }

    public void AddChild(RedDotNode node)
    {
        childs.Add(node.name, node);
    }

    public bool TryFindChild(string child, out RedDotNode node)
    {
        return childs.TryGetValue(child, out node);
    }

    public int GetValue()
    {
        return value;
    }

    public void SetValue(int newValue)
    {
        if (childs.Count > 0)
        {
            throw new Exception($"Cannot set values for non leaf nodes: {name}");
        }
        
        if (value == newValue)
        {
            return;
        }

        var oldValue = value;
        value = newValue;
        onValueChanged?.Invoke(value);
        parent?.OnChildValueChanged(oldValue, newValue);
    }

    private void OnChildValueChanged(int oldValue, int newValue)
    {
        value -= oldValue;
        value += newValue;
        onValueChanged?.Invoke(value);
        parent?.OnChildValueChanged(oldValue, newValue);
    }
}