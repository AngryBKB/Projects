using Framework.Battle;

namespace Examples
{
    [ModifierLink(1001_1, typeof(Modifier1001_1))]
    public class Modifier1001_1 : ModifierBase
    {
        public override int id
        {
            get { return 1001_1; }
        }

        protected override void OnCreate()
        {
            modifiedProperties.Clear();
            modifiedProperties.Add(new ModifiedProperty(Constants.Modifier_Property_AttackPower_Constant, ability.GetLevel() * 10));
            modifiedProperties.Add(new ModifiedProperty(Constants.Modifier_Property_AttackPower_Percentage, ability.GetLevel() * 11));
        }

        protected override void OnRefresh()
        {
            modifiedProperties.Clear();
            modifiedProperties.Add(new ModifiedProperty(Constants.Modifier_Property_AttackPower_Constant, ability.GetLevel() * 10));
            modifiedProperties.Add(new ModifiedProperty(Constants.Modifier_Property_AttackPower_Percentage, ability.GetLevel() * 11));
        }

        protected override void OnDestroy()
        {
            parent.RemoveModifier(this);
        }
    }
}