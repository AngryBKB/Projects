using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;

namespace BattleSystem
{
    public class AttributeSystem : MonoBehaviour
    {
        private CharacterSystem characterSystem;
        
        [SerializeField, ReadOnly]
        private List<AttributeSpec> attributeSpecs;
        
        private bool attributeCacheDirty;
        private readonly Dictionary<AttributeScriptableObject, int> attributeIndexCache = new Dictionary<AttributeScriptableObject, int>();

        private void Awake()
        {
            characterSystem = GetComponent<CharacterSystem>();
        }

        public void Initialise()
        {
            var attributeInits = characterSystem.character.attributes;
            attributeSpecs = new List<AttributeSpec>(attributeInits.Count);
            foreach (var attribute in attributeInits)
            {
                var attributeSpec = attribute.attribute.CreateAttributeSpec();
                attributeSpec.initValue = attribute.value;
                attributeSpecs.Add(attributeSpec);
            }
            
            attributeCacheDirty = true;
        }

        public void AddAttributeModifier(EffectModifier modifier)
        {
            AddAttributeModifier(modifier.attribute, modifier.modifier);
        }
        
        public void RemoveAttributeModifier(EffectModifier modifier)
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

        public void Tick()
        {
            
        }

        public void UpdateAttributeCurrentValues()
        {
            foreach (var attribute in attributeSpecs)
            {
                attribute.CalculateCurrentValue();
            }
        }
    }

}
