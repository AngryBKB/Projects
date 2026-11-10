using System.Collections.Generic;
using Framework.GameplayTags;
using UnityEngine.Events;

namespace Examples
{
    public class RedDotNode
    {
        private readonly GameplayTag tag;

        private readonly RedDotNode parent;
        private readonly Dictionary<GameplayTag, RedDotNode> childs = new Dictionary<GameplayTag, RedDotNode>(GameplayTag.comparer);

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
            AddValueInternal(deltaValue);
        }

        public void AddValue(int addValue)
        {
            if (addValue == 0)
            {
                return;
            }
            
            selfValue += addValue;
            AddValueInternal(addValue);
        }
        
        private void OnChildValueChanged(int deltaValue)
        {
            AddValueInternal(deltaValue);
        }
        
        private void AddValueInternal(int deltaValue)
        {
            value += deltaValue;
            onValueChanged?.Invoke(value);
            parent?.OnChildValueChanged(deltaValue);
        }
    }
}
