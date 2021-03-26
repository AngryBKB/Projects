using Framework.Battle;

namespace Examples
{
    [AbilityLink(1001, typeof(Ability1001))]
    public class Ability1001 : AbilityBase
    {
        protected override void OnCreate()
        {
            level = 1;
        }

        protected override void OnSpellStart()
        {
            var duration = GetSpeicalValue(0);
            caster.AddModifier(1001_1, this, caster, duration);
        }
    }
}