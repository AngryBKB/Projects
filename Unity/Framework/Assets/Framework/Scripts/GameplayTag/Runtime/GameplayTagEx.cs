using System.Collections.Generic;

namespace Framework.GameplayTags
{
    public static class GameplayTagEx
    {
        public static bool AddUnique<T>(this List<T> list, T t, out int index)
        {
            index = list.IndexOf(t);
            if (index < 0)
            {
                list.Add(t);
                index = list.Count - 1;
                return true;
            }

            return false;
        }

        public static bool AddUnique<T>(this List<T> list, T t)
        {
            if (!list.Contains(t))
            {
                list.Add(t);
                return true;
            }

            return false;
        }

        public static bool IsTagType(this GameplayTagQueryExprType type)
        {
            return type == GameplayTagQueryExprType.AllTagsMatch || type == GameplayTagQueryExprType.AnyTagsMatch || type == GameplayTagQueryExprType.NoTagsMatch;
        }
        
        public static bool IsExprType(this GameplayTagQueryExprType type)
        {
            return type == GameplayTagQueryExprType.AllExprMatch || type == GameplayTagQueryExprType.AnyExprMatch || type == GameplayTagQueryExprType.NoExprMatch;
        }
    }

}