namespace BattleSystem
{
    public class LinearDerivedAttributeSpec : AttributeSpec
    {
        public LinearDerivedAttributeScriptableObject derivedAttribute;
        public float initialValue;
        public float derivedValue;

        public override void Init(AttributeSystem system, AttributeScriptableObject source)
        {
            base.Init(system, source);
            
            derivedAttribute = source as LinearDerivedAttributeScriptableObject;
            attributeSystem.MarkAttributeCacheDirty();
            if (system.TryGetAttributeSpec(derivedAttribute.derivedAttribute, out var attributeSpec))
            {
                if (derivedAttribute.ignoreInitialValue)
                {
                    initialValue = attributeSpec.baseValue;
                }
                
                attributeSpec.afterCalculate.AddListener(OnDerivedAttributeCalculate);
            }
        }

        public void OnDerivedAttributeCalculate(AttributeSpec derived)
        {
            derivedValue = (derived.currentValue - initialValue) * derivedAttribute.gradient + derivedAttribute.offset;
            CalculateCurrentValue();
        }

        protected override void CalculateCurrentValue()
        {
            beforeCalculate?.Invoke(this);
            
            InternalCalculateCurrentValue(out var baseOverride, out _);
            if (!baseOverride)
            {
                baseValue += derivedValue;
                currentValue += derivedValue;
            }
            
            afterCalculate?.Invoke(this);
        }

        public override void Destroy()
        {
            if (attributeSystem.TryGetAttributeSpec(derivedAttribute.derivedAttribute, out var attributeSpec))
            {
                attributeSpec.afterCalculate.RemoveListener(OnDerivedAttributeCalculate);
            }
            
            base.Destroy();
        }
    }
}