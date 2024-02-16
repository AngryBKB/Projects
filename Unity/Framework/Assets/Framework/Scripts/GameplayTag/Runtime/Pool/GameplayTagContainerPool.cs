using System.Collections.Generic;

namespace Framework.GameplayTags
{
    public static class GameplayTagContainerPool
    {
        private static readonly List<GameplayTagContainer> containers = new List<GameplayTagContainer>(32);

        public static GameplayTagContainer Get()
        {
            GameplayTagContainer container;
            
            var count = containers.Count;
            if (count > 0)
            {
                var last = count - 1;
                container = containers[last];
                containers.RemoveAt(last);
            }
            else
            {
                container = GameplayTagContainer.CreateForPool();
            }

            return container;
        }

        public static void Release(GameplayTagContainer container)
        {
            container.Clear();
            containers.Add(container);
        }
        
        public static void Precache(int count, int capacity)
        {
            for (var i = 0; i < count; i++)
            {
                var container = GameplayTagContainer.CreateForPool();
                containers.Add(container);
            }
        }
    }
}