using System.Collections.Generic;
using Framework.GameplayTags;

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
            queries.Add(query);
        }
        
        public static void Precache(int count, int capacity)
        {
            for (var i = 0; i < count; i++)
            {
                var query = GameplayTagQuery.CreateForPool();
                queries.Add(query);
            }
        }
    }
}