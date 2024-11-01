using System.Runtime.CompilerServices;
using UnityEngine;

namespace Examples
{
    [CreateAssetMenu(menuName = "RPGSystem/RPGSystemGlobals", fileName = nameof(RPGSystemGlobals))]
    public class RPGSystemGlobals : ScriptableObject
    {
        [SerializeField]
        private RPGCharacterExpTable expTable;
        
        private static RPGSystemGlobals instance;
        private RPGMessageSystem messageSystem;

        [MethodImpl((MethodImplOptions)256)]
        public static RPGSystemGlobals Get()
        {
            return instance;
        }

        public static void Set(RPGSystemGlobals newInstance)
        {
            instance = newInstance;
            instance.Init();
        }

        public RPGMessageSystem GetMessageSystem()
        {
            return messageSystem;
        }

        private void Init()
        {
            messageSystem = new RPGMessageSystem();
        }
        
        public int ExpToLevel(float exp, int initLevel = 1)
        {
            return expTable.ExpToLevel(exp, initLevel);
        }

        public void GetExpUpgradeInfo(float exp, out float nowExp, out float maxExp)
        {
            expTable.GetExpUpgradeInfo(exp, out nowExp, out maxExp);
        }
        
        public virtual void Dispose()
        {
            instance = null;
            messageSystem.Dispose();
            messageSystem = null;
        }
    }
}