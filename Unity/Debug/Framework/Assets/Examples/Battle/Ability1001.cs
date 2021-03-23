using Framework.Battle;

namespace Examples
{
    public class Ability1001 : AbilityBase
    {
        protected override void OnCreate()
        {
            level = 1;
        }

        protected override void OnSpellStart()
        {
            // var modifier = Create<Ability1001BuffModifier>(this);
            // owner.AddModifier(modifier);
            caster.AddModifier<Ability1001BuffModifier>(owner, this);
        }
    }
}