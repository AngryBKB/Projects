using System;
using System.Collections.Generic;
using UnityEngine;

namespace Framework.GameplayAbilities
{
    [CreateAssetMenu(menuName = "GameplayAbilities/CurveTable", fileName = nameof(CurveTable))]
    public class CurveTable : ScriptableObject
    {
        public List<CurveTableItem> items = new List<CurveTableItem>();

        public float GetValueAtLevel(string n, int level)
        {
            level -= 1;
            if (level >= 0 && !string.IsNullOrEmpty(n))
            {
                foreach (var item in items)
                {
                    if (item.name == n)
                    {
                        var count = item.columns.Count;
                        if (count > 0)
                        {
                            var index = Math.Min(level, count - 1);
                            return item.columns[index];
                        }
                    
                        break;
                    }
                }   
            }
            
            return 0;
        }

        public int GetMaxLevel(string n)
        {
            if (!string.IsNullOrEmpty(n))
            {
                foreach (var item in items)
                {
                    if (item.name == n)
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
    }
}