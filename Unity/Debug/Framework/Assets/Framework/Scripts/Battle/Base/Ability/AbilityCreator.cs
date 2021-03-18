namespace Framework.Battle
{
    public static class AbilityCreator
    {
        public static T Create<T>() where T : AbilityBase, new()
        {
            var ability = new T();
            ability.OnCreate();
            return ability;
        }
    }
}