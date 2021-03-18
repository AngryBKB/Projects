using Framework.Core;

namespace Framework.Battle
{
    public static class ModifierCreator
    {
        public static T Create<T>(AbilityBase ability) where T : ModifierBase, new()
        {
            var modifier = new T {ability = ability};
            modifier.OnCreate();
            if (modifier.duration > 0)
            {
                TimerManager.Instance.AddTimer(modifier.OnDestroy, modifier.duration);
            }
            
            return modifier;
        }
    }
}