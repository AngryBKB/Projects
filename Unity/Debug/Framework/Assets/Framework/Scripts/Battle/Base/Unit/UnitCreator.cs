namespace Framework.Battle
{
    public static class UnitCreator
    {
        public static T Create<T>() where T : UnitBase, new()
        {
            var unit = new T();
            unit.OnCreate();
            return unit;
        }
    }
}