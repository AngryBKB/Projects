using System;
using System.Collections.Generic;
using Framework.GameplayAbilities;

namespace Examples
{
    public class RPGGameplayAbilityPool
    {
        private static readonly RPGGameplayAbilityPool instance = new RPGGameplayAbilityPool();
        
        private readonly Dictionary<Type, List<GameplayAbility>> gameplayAbilities = new Dictionary<Type, List<GameplayAbility>>();

        private RPGGameplayAbilityPool()
        {
            
        }
        
        public static RPGGameplayAbilityPool GetInstance()
        {
            return instance;
        }

        public GameplayAbility Get(GameplayAbility gameplayAbility)
        {
            GameplayAbility newInstance = null;
            
            var type = gameplayAbility.GetType();
            if (gameplayAbilities.TryGetValue(type, out var abilities))
            {
                var count = abilities.Count;
                if (count > 0)
                {
                    var last = count - 1;
                    newInstance = abilities[last];
                    abilities.RemoveAt(last);
                }
            }
            
            if (newInstance == null)
            {
                newInstance = UnityEngine.Object.Instantiate(gameplayAbility);
            }

            return newInstance;
        }

        public void Release(GameplayAbility gameplayAbility)
        {
            if (gameplayAbility == null)
            {
                return;
            }

            var type = gameplayAbility.GetType();
            if (!gameplayAbilities.TryGetValue(type, out var abilities))
            {
                abilities = new List<GameplayAbility>();
                gameplayAbilities.Add(type, abilities);
            }
            
            abilities.Add(gameplayAbility);
        }
    }
}