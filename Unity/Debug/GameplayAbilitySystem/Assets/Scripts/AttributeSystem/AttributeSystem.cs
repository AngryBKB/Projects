using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;

namespace BattleSystem
{
    public class AttributeSystem : MonoBehaviour
    {
        private CharacterSystem characterSystem;
        
        [SerializeField, ReadOnly]
        private List<AttributeSpec> attributeSpecs = new List<AttributeSpec>();
        
        private bool attributeCacheDirty;
        private readonly Dictionary<AttributeScriptableObject, int> attributeIndexCache = new Dictionary<AttributeScriptableObject, int>();

        private void Awake()
        {
            characterSystem = GetComponent<CharacterSystem>();
        }

        public void Initialise()
        {
            attributeSpecs.Clear();
            foreach (var attribute in characterSystem.character.attributes)
            {
                var attributeSpec = attribute.attribute.CreateAttributeSpec(this);
                attributeSpec.AddModifier(attribute.modifier);
                attributeSpecs.Add(attributeSpec);
            }
            
            attributeCacheDirty = true;
        }

        public void MarkAttributeCacheDirty()
        {
            attributeCacheDirty = true;
        }

        public void AddAttributeModifier(AttributeModifierDefinition modifier)
        {
            AddAttributeModifier(modifier.attribute, modifier.modifier);
        }
        
        public void RemoveAttributeModifier(AttributeModifierDefinition modifier)
        {
            RemoveAttributeModifier(modifier.attribute, modifier.modifier);
        }

        public void AddAttributeModifier(AttributeScriptableObject attribute, AttributeModifier modifier)
        {
            var cache = GetAttributeCache();
            if (!cache.TryGetValue(attribute, out var index))
            {
                return;
            }

            var attributeSpec = attributeSpecs[index];
            attributeSpec.AddModifier(modifier);
        }

        public void RemoveAttributeModifier(AttributeScriptableObject attribute, AttributeModifier modifier)
        {
            var cache = GetAttributeCache();
            if (!cache.TryGetValue(attribute, out var index))
            {
                return;
            }

            var attributeSpec = attributeSpecs[index];
            attributeSpec.RemoveModifier(modifier);
        }
        
        private Dictionary<AttributeScriptableObject, int> GetAttributeCache()
        {
            if (attributeCacheDirty)
            {
                attributeIndexCache.Clear();
                for (var i = 0; i < attributeSpecs.Count; i++)
                {
                    attributeIndexCache.Add(attributeSpecs[i].attribute, i);
                }
                
                attributeCacheDirty = false;
            }
            
            return attributeIndexCache;
        }

        public bool TryGetAttributeSpec(string attributeName, out AttributeSpec attributeSpec)
        {
            var result = false;
            attributeSpec = null;
            foreach (var attribute in attributeSpecs)
            {
                if (attribute.attribute.Name == attributeName)
                {
                    attributeSpec = attribute;
                    result = true;
                    break;
                }
            }
            
            return result;
        }

        public bool TryGetAttributeSpec(AttributeScriptableObject attribute, out AttributeSpec attributeSpec)
        {
            var cache = GetAttributeCache();
            if (cache.TryGetValue(attribute, out var index))
            {
                attributeSpec = attributeSpecs[index];
                return true;
            }

            attributeSpec = null;
            return false;
        }

        public bool CheckAttributeSpec(AttributeScriptableObject attribute, float value)
        {
            if (!TryGetAttributeSpec(attribute, out var attributeSpec))
            {
                return false;
            }

            return attributeSpec.currentValue >= value;
        }

        public bool TryUseAttributeSpec(AttributeScriptableObject attribute, float value)
        {
            if (!TryGetAttributeSpec(attribute, out var attributeSpec) || attributeSpec.currentValue < value)
            {
                return false;
            }
            
            //attributeSpec.attribute
            return true;
        }

        public void Tick()
        {
            
        }

        private void OnDestroy()
        {
            attributeCacheDirty = false;
            foreach (var attributeSpec in attributeSpecs)
            {
                attributeSpec.Destroy();
            }
        }
    }

}
