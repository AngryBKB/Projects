using System.Collections.Generic;
using Framework.Logger;

namespace Framework.GameplayTags
{
    public static class GameplayTagContainerPool
    {
        private static readonly List<GameplayTagContainer> containers = new List<GameplayTagContainer>(32);
        private const int GameplayTagContainerCapacity = 32;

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
                container = CreateGameplayTagContainer();
            }

            return container;
        }

        public static void Release(GameplayTagContainer container)
        {
            container.Clear();
            if (containers.Count >= 1000)
            {
                Log.WarningFormat("Container pool is full");
                return;
            }
            
            containers.Add(container);
        }
        
        public static void Precache(int count)
        {
            for (var i = 0; i < count; i++)
            {
                if (containers.Count >= 1000)
                {
                    Log.WarningFormat("Container pool is full");
                    return;
                }
                
                var container = CreateGameplayTagContainer();
                containers.Add(container);
            }
        }

        private static GameplayTagContainer CreateGameplayTagContainer()
        {
            var container = GameplayTagContainer.CreateForPool(GameplayTagContainerCapacity);
            return container;
        }

        public static void Clear()
        {
            containers.Clear();
        }
    }
}