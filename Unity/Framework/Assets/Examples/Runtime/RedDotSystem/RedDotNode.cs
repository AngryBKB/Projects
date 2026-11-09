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

        private int selfValue;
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
            if (selfValue == newValue)
            {
                return;
            }

            var deltaValue = newValue - selfValue;
            selfValue = newValue;
            AddValue(deltaValue);
        }
        
        private void OnChildValueChanged(int deltaValue)
        {
            AddValue(deltaValue);
        }
        
        private void AddValue(int deltaValue)
        {
            value += deltaValue;
            onValueChanged?.Invoke(value);
            parent?.OnChildValueChanged(deltaValue);
        }
    }
}
