using System.Collections.Generic;

namespace BattleSystem
{
    public class LinearDerivedAttributeSpec : AttributeSpec
    {
        public float derivedValue;
        
        public LinearDerivedAttributeScriptableObject derivedAttribute
        {
            get
            {
                return attribute as LinearDerivedAttributeScriptableObject;
            }
        }

        public LinearDerivedAttributeSpec(LinearDerivedAttributeScriptableObject attribute) : base(attribute)
        {
        }

        public override void Init()
        {
            base.Init();
            derivedAttribute.attribute.afterCalculate.AddListener(OnDerivedAttributeCalculate);
        }

        public void OnDerivedAttributeCalculate(AttributeSpec derived)
        {
            MarkDirty();
            derivedValue = derived.otherValue * derivedAttribute.gradient + derivedAttribute.offset;
            //CalculateCurrentValue();
        }

        public override void CalculateCurrentValue()
        {
            if (!dirty)
            {
                return;
            }
            
            attribute.beforeCalculate.Invoke(this);
            
            InternalCalculateCurrentValue();
            currentValue += derivedValue;
            
            attribute.afterCalculate.Invoke(this);

            dirty = false;
        }

        public override void Destroy()
        {
            derivedAttribute.attribute.afterCalculate.RemoveListener(OnDerivedAttributeCalculate);
            base.Destroy();
        }
    }
}