using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;

namespace BattleSystem
{
    [CreateAssetMenu(menuName = "Battle/Attribute")]
    public class AttributeScriptableObject : ScriptableObject
    {
        public string Name;
        
        [HideInInspector]
        public AttributeEvent beforeCalculate;
        
        [HideInInspector]
        public AttributeEvent afterCalculate;

        public virtual AttributeSpec CreateAttributeSpec()
        {
            var attributeSpec = new AttributeSpec(this);
            attributeSpec.Init();
            return attributeSpec;
        }
    }
}