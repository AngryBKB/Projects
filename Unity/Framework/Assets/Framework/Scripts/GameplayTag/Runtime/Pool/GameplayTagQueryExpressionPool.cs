using System.Collections.Generic;

namespace Framework.GameplayTags
{
    public static class GameplayTagQueryExpressionPool
    {
        private static readonly List<GameplayTagQueryExpression> expressions = new List<GameplayTagQueryExpression>(32);

        public static GameplayTagQueryExpression Get()
        {
            GameplayTagQueryExpression expression;
            
            var count = expressions.Count;
            if (count > 0)
            {
                var last = count - 1;
                expression = expressions[last];
                expressions.RemoveAt(last);
            }
            else
            {
                expression = GameplayTagQueryExpression.CreateForPool();
            }

            return expression;
        }

        public static void Release(GameplayTagQueryExpression expression)
        {
            expression.Clear();
            expressions.Add(expression);
        }
        
        public static void Precache(int count, int capacity)
        {
            for (var i = 0; i < count; i++)
            {
                var expression = GameplayTagQueryExpression.CreateForPool();
                expressions.Add(expression);
            }
        }
    }
}