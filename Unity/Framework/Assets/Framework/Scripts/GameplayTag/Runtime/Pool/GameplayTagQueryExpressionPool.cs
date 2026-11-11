using System.Collections.Generic;
using Framework.Logger;

namespace Framework.GameplayTags
{
    public static class GameplayTagQueryExpressionPool
    {
        private static readonly List<GameplayTagQueryExpression> expressions = new List<GameplayTagQueryExpression>(32);
        private const int GameplayTagQueryExpressionCapacity = 32;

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
                expression = CreateGameplayTagQueryExpressionCapacity();
            }

            return expression;
        }

        public static void Release(GameplayTagQueryExpression expression)
        {
            expression.Clear();
            
            if (expressions.Count >= 1000)
            {
                Log.WarningFormat("Expression pool is full");
                return;
            }
            
            expressions.Add(expression);
        }
        
        public static void Precache(int count)
        {
            for (var i = 0; i < count; i++)
            {
                if (expressions.Count >= 1000)
                {
                    Log.WarningFormat("Expression pool is full");
                    return;
                }
                
                var expression = CreateGameplayTagQueryExpressionCapacity();
                expressions.Add(expression);
            }
        }

        private static GameplayTagQueryExpression CreateGameplayTagQueryExpressionCapacity()
        {
            var expression = GameplayTagQueryExpression.CreateForPool(GameplayTagQueryExpressionCapacity);
            return expression;
        }
        
        public static void Clear()
        {
            expressions.Clear();
        }
    }
}