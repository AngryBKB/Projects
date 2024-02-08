using System.Collections.Generic;

namespace Framework.GameplayTags
{
    public static class GameplayTagContainerPool
    {
        private static readonly List<GameplayTagContainer> containers = new List<GameplayTagContainer>();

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
                container = new GameplayTagContainer();
            }

            return container;
        }

        public static void Release(GameplayTagContainer container)
        {
            container.Clear();
            containers.Add(container);
        }
    }
}