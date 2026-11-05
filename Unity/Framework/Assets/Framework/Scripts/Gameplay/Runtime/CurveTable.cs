using System;
using System.Collections.Generic;
using UnityEngine;

namespace Framework.Gameplay
{
    [CreateAssetMenu(menuName = "Gameplay/CurveTable", fileName = nameof(CurveTable))]
    public class CurveTable : ScriptableObject
    {
        [SerializeField]
        private List<CurveTableItem> items = new List<CurveTableItem>();

        public float GetValueAtLevel(string itemName, int level)
        {
            if (!string.IsNullOrEmpty(itemName))
            {
                level -= 1;
                if (level < 0)
                {
                    level = 0;
                }
                
                foreach (var item in items)
                {
                    if (item.name == itemName)
                    {
                        var count = item.columns.Count;
                        if (count > 0)
                        {
                            var last = count - 1;
                            if (level > last)
                            {
                                level = last;
                            }
                            
                            return item.columns[level];
                        }
                    
                        break;
                    }
                }   
            }
            
            return 0;
        }
        
        public float GetValueAtLevel(string itemName, float level)
        {
            if (!string.IsNullOrEmpty(itemName))
            {
                level -= 1;
                if (level < 0)
                {
                    level = 0;
                }
                
                foreach (var item in items)
                {
                    if (item.name == itemName)
                    {
                        var count = item.columns.Count;
                        if (count > 0)
                        {
                            var minLevel = (int)level;
                            var maxLevel = minLevel + 1;

                            var last = count - 1;
                            if (maxLevel > last)
                            {
                                maxLevel = last;
                            }

                            var minValue = item.columns[minLevel];
                            if (minLevel == maxLevel)
                            {
                                return minValue;
                            }

                            var maxValue = item.columns[maxLevel];
                            return minValue + (maxValue - minValue) * (level - minLevel);
                        }
                    
                        break;
                    }
                }   
            }
            
            return 0;
        }

        public int GetMaxLevel(string itemName)
        {
            if (!string.IsNullOrEmpty(itemName))
            {
                foreach (var item in items)
                {
                    if (item.name == itemName)
                    {
                        return item.columns.Count;
                    }
                }   
            }            
            
            return 0;
        }

        public void GetNames(List<string> names)
        {
            foreach (var item in items)
            {
                names.Add(item.name);
            }
        }
    }
    
    [Serializable]
    public struct CurveTableItem
    {
        public string name;
        public List<float> columns;
    }
    
    [Serializable]
    public struct CurveTableHandel
    {
        public CurveTable curveTable;
        public string curveRow;
        
#if UNITY_EDITOR
        [SerializeField]
        private int previewLevel;
#endif
        
        public readonly bool isValid
        {
            get
            {
                return !string.IsNullOrEmpty(curveRow) && curveTable != null;
            }
        }

        public readonly float GetValueAtLevel(int level)
        {
            return curveTable.GetValueAtLevel(curveRow, level);
        }
        
        public readonly float GetValueAtLevel(float level)
        {
            return curveTable.GetValueAtLevel(curveRow, level);
        }
    }
}