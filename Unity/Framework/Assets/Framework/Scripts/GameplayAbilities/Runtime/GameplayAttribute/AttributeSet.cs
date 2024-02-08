using System;
using System.Collections.Generic;
using UnityEngine;

namespace Framework.GameplayAbilities
{
    [CreateAssetMenu(menuName = "GameplayAbilities/AttributeSet", fileName = nameof(AttributeSet))]
    public class AttributeSet : ScriptableObject
    {
        public GameplayAttribute[] attributes = Array.Empty<GameplayAttribute>();

        protected AbilitySystemComponent owner;
        private readonly List<GameplayAttributeData> attributeDatas = new List<GameplayAttributeData>();
        private readonly Dictionary<int, int> attributeMaps = new Dictionary<int, int>();

        private void Awake()
        {
            var count = attributes.Length;
            attributeMaps.EnsureCapacity(count);
            attributeDatas.Capacity = Mathf.Max(attributeDatas.Capacity, count);
            for (var i = 0; i < count; i++)
            {
                attributeMaps.Add(attributes[i].GetHashCode(), i);
                attributeDatas.Add(new GameplayAttributeData());
            }
        }

        public void RegisterWithOwner(AbilitySystemComponent inOwner)
        {
            owner = inOwner;
        }

        public void Unregister()
        {
            owner = null;
        }

        public bool HasAttribute(GameplayAttribute attribute)
        {
            var code = attribute.GetHashCode();
            return attributeMaps.TryGetValue(code, out _);
        }

        internal float GetAttributeBaseValue(GameplayAttribute attribute)
        {
            var code = attribute.GetHashCode();
            if (attributeMaps.TryGetValue(code, out var index))
            {
                return attributeDatas[index].GetBaseValue();
            }

            return 0;
        }

        internal void SetAttributeBaseValue(GameplayAttribute attribute, float value)
        {
            var code = attribute.GetHashCode();
            if (attributeMaps.TryGetValue(code, out var index))
            {
                var data = attributeDatas[index];
                data.SetBaseValue(value);
                attributeDatas[index] = data;
            }
        }
        
        internal float GetAttributeValue(GameplayAttribute attribute)
        {
            var code = attribute.GetHashCode();
            if (attributeMaps.TryGetValue(code, out var index))
            {
                return attributeDatas[index].GetCurrentValue();
            }

            return 0;
        }

        internal void SetAttributeValue(GameplayAttribute attribute, float value)
        {
            var code = attribute.GetHashCode();
            if (attributeMaps.TryGetValue(code, out var index))
            {
                var data = attributeDatas[index];
                data.SetCurrentValue(value);
                attributeDatas[index] = data;
            }
        }

        public virtual bool PreGameplayEffectExecute(in GameplayEffectModCallbackData data)
        {
            return true;
        }

        public virtual void PostGameplayEffectExecute(in GameplayEffectModCallbackData data)
        {
            
        }

        public virtual void PreAttributeChange(GameplayAttribute attribute, ref float newValue)
        {
            
        }

        public virtual void PreAttributeBaseChange(GameplayAttribute attribute, ref float newValue)
        {
            
        }
    }

    public readonly struct GameplayEffectModCallbackData
    {
        public readonly GameplayEffectSpec spec;
        public readonly GameplayModifierEvaluatedData evaluatedData;
        public readonly AbilitySystemComponent target;

        public GameplayEffectModCallbackData(GameplayEffectSpec spec, in GameplayModifierEvaluatedData evaluatedData, AbilitySystemComponent target)
        {
            this.spec = spec;
            this.evaluatedData = evaluatedData;
            this.target = target;
        }
    }

    public readonly struct GameplayModifierEvaluatedData
    {
        public readonly GameplayAttribute attribute;
        public readonly GameplayModOp modOp;
        public readonly float magnitude;
        public readonly ActiveGameplayEffectHandle handle;

        public GameplayModifierEvaluatedData(GameplayAttribute attribute, GameplayModOp modOp, float magnitude, ActiveGameplayEffectHandle handle)
        {
            this.attribute = attribute;
            this.modOp = modOp;
            this.magnitude = magnitude;
            this.handle = handle;
        }
    }
}