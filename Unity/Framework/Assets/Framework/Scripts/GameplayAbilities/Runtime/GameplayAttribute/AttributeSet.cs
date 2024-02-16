using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using Framework.Logger;

namespace Framework.GameplayAbilities
{
    public class AttributeSet
    {
        protected AbilitySystemComponent owner;
        private readonly Dictionary<string, GameplayAttributeData> gameplayAttributeDatas = new Dictionary<string, GameplayAttributeData>();

        private readonly Type selfType;
        private static readonly Dictionary<string, Type> typeMaps = new Dictionary<string, Type>();
        private static readonly Dictionary<Type, Dictionary<string, GameplayAttribute>> gameplayAttributeMaps = new Dictionary<Type, Dictionary<string, GameplayAttribute>>();
        
        static AttributeSet()
        {
            AddGameplayAttributeMap(typeof(AttributeSet));
        }

        public AttributeSet()
        {
            selfType = GetType();
            AddGameplayAttributeData(typeof(AttributeSet));
        }
        
        [MethodImpl((MethodImplOptions)256)]
        protected static GameplayAttribute GetAttribute(Type type, string name)
        {
            if (gameplayAttributeMaps.TryGetValue(type, out var attributes))
            {
                if (attributes.TryGetValue(name, out var attribute))
                {
                    return attribute;
                }
            }
            
            return GameplayAttribute.empty;
        }
        
        protected static void AddGameplayAttributeMap(Type type)
        {
            typeMaps.Add(type.FullName, type);
            var fields = type.GetFields(BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.DeclaredOnly);
            foreach (var field in fields)
            {
                if (field.FieldType == typeof(GameplayAttributeDefinition))
                {
                    if (!gameplayAttributeMaps.TryGetValue(type, out var attributes))
                    {
                        attributes = new Dictionary<string, GameplayAttribute>(16);
                        gameplayAttributeMaps.Add(type, attributes);
                    }

                    var gameplayAttribute = new GameplayAttribute(type.FullName, field.Name);
                    attributes.Add(gameplayAttribute.GetAttribute(), gameplayAttribute);
                }
            }
        }

        protected void AddGameplayAttributeData(Type type)
        {
            var fields = type.GetFields(BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.DeclaredOnly);
            foreach (var field in fields)
            {
                if (field.FieldType == typeof(GameplayAttributeDefinition))
                {
                    var attribute = field.Name;
                    if (gameplayAttributeDatas.ContainsKey(attribute))
                    {
                        Log.Error("Already exist attribute. type:{0}, attribute:{1}", type.FullName, attribute);
                    }
                    else
                    {
                        gameplayAttributeDatas.Add(attribute, new GameplayAttributeData());
                    }
                }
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

        public bool IsAttributeSetClass(string attributeSetClass)
        {
            if (string.Equals(selfType.FullName, attributeSetClass, StringComparison.CurrentCulture))
            {
                return true;
            }

            if (typeMaps.TryGetValue(attributeSetClass, out var type))
            {
                if (selfType.IsSubclassOf(type))
                {
                    return true;
                }
            }

            return false;
        }

        public virtual bool PreGameplayEffectExecute(in GameplayEffectModCallbackData data)
        {
            return true;
        }

        public virtual void PostGameplayEffectExecute(in GameplayEffectModCallbackData data)
        {
            
        }

        public virtual void PreAttributeChange(in GameplayAttribute attribute, ref float newValue)
        {
            
        }

        public virtual void PostAttributeChange(in GameplayAttribute attribute, float oldValue)
        {
            
        }

        public virtual void PreAttributeBaseChange(in GameplayAttribute attribute, ref float newValue)
        {
            
        }

        public virtual void OnAttributeAggregatorCreated(in GameplayAttribute attribute, Aggregator aggregator)
        {
            
        }

        [MethodImpl((MethodImplOptions)256)]
        public AbilitySystemComponent GetOwningAbilitySystemComponent()
        {
            return owner;
        }
        
        public float GetAttributeBaseValue(in GameplayAttribute attribute)
        {
            if (gameplayAttributeDatas.TryGetValue(attribute.GetAttribute(), out var data))
            {
                return data.GetBaseValue();
            }

            return 0;
        }

        internal void SetAttributeBaseValueInternal(in GameplayAttribute attribute, float value)
        {
            var key = attribute.GetAttribute();
            if (gameplayAttributeDatas.TryGetValue(key, out var data))
            {
                data.SetBaseValue(value);
                gameplayAttributeDatas[key] = data;
            }
        }
        
        public float GetAttributeValue(in GameplayAttribute attribute)
        {
            if (gameplayAttributeDatas.TryGetValue(attribute.GetAttribute(), out var data))
            {
                return data.GetCurrentValue();
            }

            return 0;
        }

        internal void SetAttributeValueInternal(in GameplayAttribute attribute, float value)
        {
            var key = attribute.GetAttribute();
            if (gameplayAttributeDatas.TryGetValue(key, out var data))
            {
                data.SetCurrentValue(value);
                gameplayAttributeDatas[key] = data;
            }
        }

        public GameplayAttributeData GetAttributeData(in GameplayAttribute attribute)
        {
            if (gameplayAttributeDatas.TryGetValue(attribute.GetAttribute(), out var data))
            {
                return data;
            }
            
            return GameplayAttributeData.zero;
        }
        
        protected void SetAttributeValue(in GameplayAttribute attribute, float value)
        {
            if (owner != null)
            {
                owner.SetAttributeBaseValue(in attribute, value);
            }
        }
        
        public IReadOnlyDictionary<string, GameplayAttributeData> GetGameplayAttributeDatas()
        {
            return gameplayAttributeDatas;
        }
    }
}