using Framework.Battle;

namespace Examples
{
    public class Ability1001 : AbilityBase
    {
        protected override void OnCreate()
        {
            SetLevel(1);
        }

        protected override void OnSpellStart()
        {
            var duration = GetSpeicalValue(0);
            caster.AddModifier(1001_1, this, caster, duration);
        }
    }
}