namespace Framework.Battle
{
    public class UnitHero : UnitBase
    {
        public void CalculateStatBonus()
        {
            OnCalculateStatBonus();
        }

        protected void OnCalculateStatBonus()
        {
            foreach (var ability in abilities)
            {
                ability.OnCalculateStatBonus();
            }
        }
    }
}