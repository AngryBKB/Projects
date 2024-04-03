using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace Framework.GameplayAbilities
{
    /**
     * Defines the set of all GameplayAttributes for your game
     * Games should subclass this and add FGameplayAttributeData/GameplayAttributeDefinition properties to represent attributes like health, damage, etc
     * AttributeSets are added to the actors as subobjects, and then registered with the AbilitySystemComponent
     * It often desired to have several sets per project that inherit from each other
     * You could make a base health set, then have a player set that inherits from it and adds more attributes
     */
    public class AttributeSet
    {
        protected AbilitySystemComponent owner;
        protected readonly Type selfType;
        private readonly Dictionary<string, GameplayAttributeData> gameplayAttributeDatas = new Dictionary<string, GameplayAttributeData>();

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
                        if (AbilitySystemLog.IsErrorAllowed())
                        {
                            AbilitySystemLog.Error("Already exist attribute. type:{0}, attribute:{1}", type.FullName, attribute);
                        }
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

        public bool IsAttributeSetClass(Type type)
        {
            return selfType == type;
        }

        /**
	     *	Called just before modifying the value of an attribute. AttributeSet can make additional modifications here. Return true to continue, or false to throw out the modification.
	     *	Note this is only called during an 'execute'. E.g., a modification to the 'base value' of an attribute. It is not called during an application of a GameplayEffect, such as a 5 ssecond +10 movement speed buff.
	     */	
        public virtual bool PreGameplayEffectExecute(in GameplayEffectModCallbackData data)
        {
            return true;
        }

        /**
	     *	Called just before a GameplayEffect is executed to modify the base value of an attribute. No more changes can be made.
	     *	Note this is only called during an 'execute'. E.g., a modification to the 'base value' of an attribute. It is not called during an application of a GameplayEffect, such as a 5 ssecond +10 movement speed buff.
	     */
        public virtual void PostGameplayEffectExecute(in GameplayEffectModCallbackData data)
        {
            
        }

        /**
	     *	An "On Aggregator Change" type of event could go here, and that could be called when active gameplay effects are added or removed to an attribute aggregator.
    	 *	It is difficult to give all the information in these cases though - aggregators can change for many reasons: being added, being removed, being modified, having a modifier change, immunity, stacking rules, etc.
    	 */

        /**
         *	Called just before any modification happens to an attribute. This is lower level than PreAttributeModify/PostAttribute modify.
         *	There is no additional context provided here since anything can trigger this. Executed effects, duration based effects, effects being removed, immunity being applied, stacking rules changing, etc.
         *	This function is meant to enforce things like "Health = Clamp(Health, 0, MaxHealth)" and NOT things like "trigger this extra thing if damage is applied, etc".
         *	
         *	NewValue is a mutable reference so you are able to clamp the newly applied value as well.
         */
        public virtual void PreAttributeChange(in GameplayAttribute attribute, ref float newValue)
        {
            
        }

        /** Called just after any modification happens to an attribute. */
        public virtual void PostAttributeChange(in GameplayAttribute attribute, float oldValue, float newValue)
        {
            
        }

        /**
	    *	This is called just before any modification happens to an attribute's base value when an attribute aggregator exists.
	    *	This function should enforce clamping (presuming you wish to clamp the base value along with the final value in PreAttributeChange)
	    *	This function should NOT invoke gameplay related events or callbacks. Do those in PreAttributeChange() which will be called prior to the
	    *	final value of the attribute actually changing.
	    */
        public virtual void PreAttributeBaseChange(in GameplayAttribute attribute, ref float newValue)
        {
            
        }
        
        /** Called just after any modification happens to an attribute's base value when an attribute aggregator exists. */
        public virtual void PostAttributeBaseChange(in GameplayAttribute attribute, float oldValue, float newValue)
        {
            
        }

        /** Callback for when an FAggregator is created for an attribute in this set. Allows custom setup of FAggregator::EvaluationMetaData */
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

        [MethodImpl((MethodImplOptions)256)]
        public GameplayAttributeData GetAttributeData(in GameplayAttribute attribute)
        {
            if (gameplayAttributeDatas.TryGetValue(attribute.GetAttribute(), out var data))
            {
                return data;
            }
            
            return GameplayAttributeData.zero;
        }
        
        [MethodImpl((MethodImplOptions)256)]
        protected void SetAttributeValue(in GameplayAttribute attribute, float value)
        {
            if (owner != null)
            {
                owner.SetAttributeBaseValue(in attribute, value);
            }
        }

#if UNITY_EDITOR
        public IReadOnlyDictionary<string, GameplayAttributeData> GetGameplayAttributeDatas()
        {
            return gameplayAttributeDatas;
        }
#endif
    }
}