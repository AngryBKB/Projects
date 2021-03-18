using Framework.Battle;

namespace Examples
{
    public class Ability1001 : AbilityBase
    {
        public override void OnSpellStart()
        {
            var modifier = ModifierCreator.Create<Ability1001BuffModifier>(this);
            owner.AddModifier(modifier);
        }
    }
}