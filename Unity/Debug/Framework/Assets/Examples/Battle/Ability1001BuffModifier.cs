using System.Collections.Generic;
using Framework.Battle;

namespace Examples
{
    public class Ability1001BuffModifier : ModifierBase
    {
        private readonly Dictionary<uint, float> pros = new Dictionary<uint, float>();
        
        public override Dictionary<uint, float> modifiedProperties {
            get { return pros; }
        }

        protected override void OnCreate()
        {
            duration = ability.values[0];
            pros.Add(Constants.Modifier_Property_AttackPower_Constant, ability.GetLevel() * 10);
            pros.Add(Constants.Modifier_Property_AttackPower_Percentage, ability.GetLevel() * 11);
        }
    }
}