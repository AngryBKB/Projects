namespace BattleSystem
{
    public class AttributeEffectSpec : EffectSpec
    {
        public AttributeEffectScriptableObject attributeEffect { get; private set; }

        //private int level = 1;
        
        public AttributeEffectSpec(AttributeEffectScriptableObject effect, CharacterSystem source) : base(effect, source)
        {
            attributeEffect = effect;
        }

        public override void OnStart()
        {
            foreach (var modifier in attributeEffect.modifiers)
            {
                //modifier.modifier.level = level;
                source.attributeSystem.AddAttributeModifier(modifier);
            }
        }

        public override void OnEnd()
        {
            if (!attributeEffect.removeOnEnd)
            {
                return;
            }
            
            foreach (var modifier in attributeEffect.modifiers)
            {
                source.attributeSystem.RemoveAttributeModifier(modifier);
            }
        }
    }
}