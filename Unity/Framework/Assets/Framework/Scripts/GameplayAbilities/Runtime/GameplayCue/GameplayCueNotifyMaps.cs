using System;
using System.Collections.Generic;
using Framework.GameplayTags;
using UnityEngine;

namespace Framework.GameplayAbilities
{
    [CreateAssetMenu(menuName = "GameplayAbilities/GameplayCue/GameplayCueNotifyMaps", fileName = nameof(GameplayCueNotifyMaps))]

    public class GameplayCueNotifyMaps : ScriptableObject
    {
        public string entryPath = "Assets/Contents/";
        public List<GameplayCueNotifyMap> maps = new List<GameplayCueNotifyMap>();
    }

    [Serializable]
    public struct GameplayCueNotifyMap
    {
        public GameplayTag gameplayCueTag;
        public string gameplayCueNotifyPath;
    }
}