using System;
using System.Collections.Generic;
using Framework.GameplayAbilities;
using Framework.Logger;
using UnityEngine;

namespace Examples
{
    [CreateAssetMenu(menuName = "RPGSystem/RPGAttributeUITable", fileName = nameof(RPGAttributeUITable))]
    public class RPGAttributeUITable : ScriptableObject
    {
        [SerializeField]
        private List<RPGAttributeUI> attributeUIs = new List<RPGAttributeUI>();
        
        [NonSerialized]
        private Dictionary<GameplayAttribute, RPGAttributeUI> attributeUIDict;

        private void OnEnable()
        {
            attributeUIDict = new Dictionary<GameplayAttribute, RPGAttributeUI>(attributeUIs.Count, GameplayAttribute.comparer);
            foreach (var attributeUI in attributeUIs)
            {
                if (attributeUIDict.ContainsKey(attributeUI.attribute))
                {
                    Log.WarningFormat("AttributeUI already exist, attribute:{0}", attributeUI.attribute);
                    continue;
                }
                
                attributeUIDict.Add(attributeUI.attribute, attributeUI);
            }
        }

        public RPGAttributeUI GetAttributeUI(in GameplayAttribute attribute)
        {
            attributeUIDict.TryGetValue(attribute, out var attributeUI);
            return attributeUI;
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