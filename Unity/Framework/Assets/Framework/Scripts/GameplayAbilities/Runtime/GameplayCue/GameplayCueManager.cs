using System.Collections.Generic;
using Framework.GameplayTags;
using UnityEngine;

namespace Framework.GameplayAbilities
{
    public class GameplayCueManager : ScriptableObject
    {
        private List<GameplayCueNotifyData> gameplayCueNotifies = new List<GameplayCueNotifyData>(32);
        private Dictionary<GameplayTag, int> gameplayCueDataMap = new Dictionary<GameplayTag, int>(32, GameplayTag.comparer);

        public void HandleGameplayCues(Actor target, GameplayTagContainer gameplayCueTags, GameplayCueEvent type, in GameplayCueParameters parameters)
        {
            foreach (var gameplayCueTag in gameplayCueTags)
            {
                HandleGameplayCue(target, gameplayCueTag, type, parameters);
            }
        }

        public void HandleGameplayCue(Actor target, GameplayTag gameplayCueTag, GameplayCueEvent type, in GameplayCueParameters parameters)
        {
            if (!gameplayCueDataMap.TryGetValue(gameplayCueTag, out var index))
            {
                return;
            }

            HandleGameplayCueInternal(target, index, type, parameters);
        }

        public void HandleGameplayCueInternal(Actor target, int index, GameplayCueEvent type, in GameplayCueParameters parameters)
        {
            if (index < 0 || index > gameplayCueNotifies.Count)
            {
                return;
            }

            var gameplayCueNotify = gameplayCueNotifies[index];
        }
    }
}