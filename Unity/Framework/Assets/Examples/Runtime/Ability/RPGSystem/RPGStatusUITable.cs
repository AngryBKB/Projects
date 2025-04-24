using System;
using System.Collections.Generic;
using Framework.GameplayTags;
using UnityEngine;

namespace Examples
{
    [CreateAssetMenu(menuName = "RPGSystem/RPGStatusUITable", fileName = nameof(RPGStatusUITable))]
    public class RPGStatusUITable : ScriptableObject
    {
        [SerializeField]
        private List<RPGStatusUI> statusUIs = new List<RPGStatusUI>();
        
        public RPGStatusUI GetStatusUI(in GameplayTag gameplayTag)
        {
            foreach (var statusUI in statusUIs)
            {
                if (statusUI.gameplayTag == gameplayTag)
                {
                    return statusUI;
                }
            }
            
            return RPGStatusUI.empty;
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