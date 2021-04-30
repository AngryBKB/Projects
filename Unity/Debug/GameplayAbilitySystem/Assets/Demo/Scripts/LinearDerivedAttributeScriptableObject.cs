using UnityEngine;

namespace BattleSystem
{
    [CreateAssetMenu(menuName = "Battle/Linear Derived Attribute")]
    public class LinearDerivedAttributeScriptableObject : AttributeScriptableObject
    {
        public AttributeScriptableObject derivedAttribute;
        public bool ignoreInitialValue;
        public float gradient;
        public float offset;
        
        public override AttributeSpec CreateAttributeSpec(AttributeSystem system)
        {
            var attributeSpec = new LinearDerivedAttributeSpec();
            attributeSpec.Init(system, this);
            return attributeSpec;
        }
    }
}