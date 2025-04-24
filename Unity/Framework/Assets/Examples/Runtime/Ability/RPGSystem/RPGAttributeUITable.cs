using System;
using System.Collections.Generic;
using Framework.GameplayAbilities;
using UnityEngine;

namespace Examples
{
    [CreateAssetMenu(menuName = "RPGSystem/RPGAttributeUITable", fileName = nameof(RPGAttributeUITable))]
    public class RPGAttributeUITable : ScriptableObject
    {
        [SerializeField]
        private List<RPGAttributeUI> attributeUis = new List<RPGAttributeUI>();

        public RPGAttributeUI GetAttributeUI(in GameplayAttribute attribute)
        {
            foreach (var attributeUI in attributeUis)
            {
                if (attributeUI.attribute == attribute)
                {
                    return attributeUI;
                }
            }
            
            return RPGAttributeUI.empty;
        }
    }

    [Serializable]
    public struct RPGAttributeUI
    {
        public GameplayAttribute attribute;
        public string name;
        public string desc;

        public static readonly RPGAttributeUI empty = new RPGAttributeUI();
    }
}