using System.Collections.Generic;
using Framework.Logger;

namespace Framework.GameplayTags
{
    public static class GameplayTagQueryPool
    {
        private static readonly List<GameplayTagQuery> queries = new List<GameplayTagQuery>(32);

        public static GameplayTagQuery Get()
        {
            GameplayTagQuery query;
            
            var count = queries.Count;
            if (count > 0)
            {
                var last = count - 1;
                query = queries[last];
                queries.RemoveAt(last);
            }
            else
            {
                query = GameplayTagQuery.CreateForPool();
            }

            return query;
        }

        public static void Release(GameplayTagQuery query)
        {
            query.Clear();
            
            if (queries.Count >= 1000)
            {
                Log.WarningFormat("Query pool is full");
                return;
            }
            
            queries.Add(query);
        }
        
        public static void Precache(int count, int capacity)
        {
            for (var i = 0; i < count; i++)
            {
                if (queries.Count >= 1000)
                {
                    Log.WarningFormat("Query pool is full");
                    return;
                }
                
                var query = GameplayTagQuery.CreateForPool();
                queries.Add(query);
            }
        }

        public static void Clear()
        {
            queries.Clear();
        }
    }
}