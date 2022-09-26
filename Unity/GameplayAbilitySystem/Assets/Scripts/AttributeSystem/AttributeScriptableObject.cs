using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;

namespace BattleSystem
{
    [CreateAssetMenu(menuName = "Battle/Attribute")]
    public class AttributeScriptableObject : ScriptableObject
    {
        public string Name;
        
        public virtual AttributeSpec CreateAttributeSpec(AttributeSystem system)
        {
            var attributeSpec = new AttributeSpec();
            attributeSpec.Init(system, this);
            return attributeSpec;
        }
    }
}