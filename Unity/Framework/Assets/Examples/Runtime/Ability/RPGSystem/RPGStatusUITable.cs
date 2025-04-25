using System;
using System.Collections.Generic;
using Framework.GameplayTags;
using Framework.Logger;
using UnityEngine;

namespace Examples
{
    [CreateAssetMenu(menuName = "RPGSystem/RPGStatusUITable", fileName = nameof(RPGStatusUITable))]
    public class RPGStatusUITable : ScriptableObject
    {
        [SerializeField]
        private List<RPGStatusUI> statusUIs = new List<RPGStatusUI>();
        
        [NonSerialized]
        private Dictionary<GameplayTag, RPGStatusUI> statusUIDict;

        private void OnEnable()
        {
            statusUIDict = new Dictionary<GameplayTag, RPGStatusUI>(statusUIs.Count, GameplayTag.comparer);
            foreach (var statusUI in statusUIs)
            {
                if (statusUIDict.ContainsKey(statusUI.gameplayTag))
                {
                    Log.WarningFormat("statusUI already exist, gameplayTag:{0}", statusUI.gameplayTag);
                    continue;
                }
                
                statusUIDict.Add(statusUI.gameplayTag, statusUI);
            }
        }

        public RPGStatusUI GetStatusUI(in GameplayTag gameplayTag)
        {
            statusUIDict.TryGetValue(gameplayTag, out var statusUI);
            return statusUI;
        }
    }

    [Serializable]
    public struct RPGStatusUI
    {
        public GameplayTag gameplayTag;
        public string name;
        public string desc;
        public int sort;

        public static readonly RPGStatusUI empty = new RPGStatusUI();
    }
}