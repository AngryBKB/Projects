using UnityEngine;

namespace Examples
{
    [CreateAssetMenu(menuName = "RPGSystem/RPGCharacterExpTable", fileName = nameof(RPGCharacterExpTable))]
    public class RPGCharacterExpTable : ScriptableObject
    {
        [SerializeField]
        private float[] exps;

        public int ExpToLv(float exp, int defaultLevel = 1)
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
                        if (exp >= e1 && exp <= e2)
                        {
                            return i + 1;
                        }
                    }
                }
            }
            
            return defaultLevel;
        }
    }
}