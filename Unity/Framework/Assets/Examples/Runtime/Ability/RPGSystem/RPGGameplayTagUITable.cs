using System;
using System.Collections.Generic;
using Framework.GameplayTags;
using Framework.Logger;
using UnityEngine;

namespace Examples
{
    [CreateAssetMenu(menuName = "RPGSystem/RPGGameplayTagUITable", fileName = nameof(RPGGameplayTagUITable))]
    public class RPGGameplayTagUITable : ScriptableObject
    {
        [SerializeField]
        private List<RPGGameplayTagUI> gameplayTagUIs = new List<RPGGameplayTagUI>();
        
        [NonSerialized]
        private Dictionary<GameplayTag, RPGGameplayTagUI> gameplayTagUIDict;

        private void OnEnable()
        {
            gameplayTagUIDict = new Dictionary<GameplayTag, RPGGameplayTagUI>(gameplayTagUIs.Count, GameplayTag.comparer);
            foreach (var gameplayTagUI in gameplayTagUIs)
            {
                if (gameplayTagUIDict.ContainsKey(gameplayTagUI.gameplayTag))
                {
                    Log.WarningFormat("GameplayTagUI already exist, gameplayTag:{0}", gameplayTagUI.gameplayTag);
                    continue;
                }
                
                gameplayTagUIDict.Add(gameplayTagUI.gameplayTag, gameplayTagUI);
            }
        }
        
        public bool GetGameplayTagUI(in GameplayTag gameplayTag, out RPGGameplayTagUI gameplayTagUI)
        {
            return gameplayTagUIDict.TryGetValue(gameplayTag, out gameplayTagUI);
        }
    }

    [Serializable]
    public struct RPGGameplayTagUI : IEquatable<RPGGameplayTagUI>
    {
        public GameplayTag gameplayTag;
        public string name;
        public string desc;
        public string failure;
        public int sort;

        public static readonly RPGGameplayTagUI empty = new RPGGameplayTagUI();

        public bool Equals(RPGGameplayTagUI other)
        {
            return gameplayTag.Equals(other.gameplayTag) && name == other.name && desc == other.desc && failure == other.failure && sort == other.sort;
        }

        public override bool Equals(object obj)
        {
            return obj is RPGGameplayTagUI other && Equals(other);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(gameplayTag, name, desc, failure, sort);
        }
        
        public static bool operator ==(RPGGameplayTagUI left, RPGGameplayTagUI right)
        {
            return left.Equals(right);
        }
        
        public static bool operator !=(RPGGameplayTagUI left, RPGGameplayTagUI right)
        {
            return !(left == right);
        }
    }
}