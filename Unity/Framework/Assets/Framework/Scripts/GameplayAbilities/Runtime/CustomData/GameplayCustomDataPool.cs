using System.Collections.Generic;
using System;

namespace Framework.GameplayAbilities
{
    public static class GameplayCustomDataPool
    {
        private static readonly Dictionary<Type, List<IGameplayCustomData>> customDataMaps = new Dictionary<Type, List<IGameplayCustomData>>();

        public static T Get<T>() where T : IGameplayCustomData, new()
        {
            T data = default;
            var founded = false;

            var type = typeof(T);
            if (customDataMaps.TryGetValue(type, out var customDatas))
            {
                var count = customDatas.Count;
                if (count > 0)
                {
                    var last = count - 1;
                    data = (T)customDatas[last];
                    founded = true;

                    customDatas.RemoveAt(last);
                }
            }

            if (!founded)
            {
                data = new T();
            }

            return data;
        }

        public static void Release(IGameplayCustomData data)
        {
            data.Clear();

            var type = data.GetType();
            if (!customDataMaps.TryGetValue(type, out var customDatas))
            {
                customDatas = new List<IGameplayCustomData>();
                customDataMaps.Add(type, customDatas);
            }

            customDatas.Add(data);
        }
    }
}