using System;
using System.Collections.Generic;
using Framework.GameplayTags;
using UnityEngine.Events;

namespace Examples
{
    public class RedDotNode
    {
        private readonly GameplayTag tag;

        private readonly RedDotNode parent;
        private readonly Dictionary<GameplayTag, RedDotNode> childs = new Dictionary<GameplayTag, RedDotNode>();

        private int value;
        public event UnityAction<int> onValueChanged;

        public RedDotNode(GameplayTag tag, RedDotNode parent)
        {
            this.tag = tag;
            this.parent = parent;
        }

        public void AddChild(RedDotNode node)
        {
            childs.Add(node.tag, node);
        }

        public bool TryFindChild(GameplayTag child, out RedDotNode node)
        {
            return childs.TryGetValue(child, out node);
        }

        public GameplayTag GetTag()
        {
            return tag;
        }

        public int GetValue()
        {
            return value;
        }

        public void SetValue(int newValue)
        {
            if (childs.Count > 0)
            {
                throw new Exception($"Cannot set values for non leaf nodes: {tag.ToString()}");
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
            value += newValue - oldValue;
            onValueChanged?.Invoke(value);
            parent?.OnChildValueChanged(oldValue, newValue);
        }
    }
}
