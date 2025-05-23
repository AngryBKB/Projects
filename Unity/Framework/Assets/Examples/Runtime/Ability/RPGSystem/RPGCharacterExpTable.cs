using System;
using UnityEngine;

namespace Examples
{
    [CreateAssetMenu(menuName = "RPGSystem/RPGCharacterExpTable", fileName = nameof(RPGCharacterExpTable))]
    public class RPGCharacterExpTable : ScriptableObject
    {
        [SerializeField]
        private float[] exps = Array.Empty<float>();

        private void OnEnable()
        {
            Array.Sort(exps);
        }

        public int ExpToLevel(float exp, int initLevel)
        {
            return ExpToLevel(exp) + initLevel;
        }
        
        public int ExpToLevel(float exp)
        {
            var count = exps.Length;
            if (count > 0)
            {
                var min = exps[0];
                if (exp > min)
                {
                    var last = count - 1;
                    var max = exps[last];
                    if (exp >= max)
                    {
                        return count;
                    }
                    
                    for (var i = 0; i < last; i++)
                    {
                        var e1 = exps[i];
                        var e2 = exps[i + 1];
                        if (exp >= e1 && exp < e2)
                        {
                            return i + 1;
                        }
                    }
                }
            }
            
            return 0;
        }

        public int GetMaxLevel()
        {
            return exps.Length;
        }
        
        public void GetExpUpgradeInfo(float exp, out float nowExp, out float maxExp)
        {
            nowExp = 0;
            maxExp = 0;
            
            var count = exps.Length;
            if (count == 0)
            {
                return;
            }
            
            var min = exps[0];
            if (exp > min)
            {
                var last = count - 1;
                var max = exps[last];
                if (exp >= max)
                {
                    var prev = last - 1;
                    var temp = exps[prev];
                    nowExp = exp - temp;
                    maxExp = max - temp;
                    return;
                }
                    
                for (var i = 0; i < last; i++)
                {
                    var e1 = exps[i];
                    var e2 = exps[i + 1];
                    if (exp >= e1 && exp < e2)
                    {
                        nowExp = exp - e1;
                        maxExp = e2 - e1;
                        return;
                    }
                }
            }
            else
            {
                nowExp = exp;
                maxExp = min;
            }
        }
    }
}