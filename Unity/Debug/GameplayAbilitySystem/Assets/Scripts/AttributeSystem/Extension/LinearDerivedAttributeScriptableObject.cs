using UnityEngine;

namespace BattleSystem
{
    [CreateAssetMenu(menuName = "Battle/Linear Derived Attribute")]
    public class LinearDerivedAttributeScriptableObject : AttributeScriptableObject
    {
        public AttributeScriptableObject attribute;
        public float gradient;
        public float offset;
        
        public override AttributeSpec CreateAttributeSpec()
        {
            return new LinearDerivedAttributeSpec(this);
        }
    }
}