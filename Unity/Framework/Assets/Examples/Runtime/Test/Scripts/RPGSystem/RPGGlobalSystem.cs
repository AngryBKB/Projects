using System.Runtime.CompilerServices;
using UnityEngine;

namespace Examples
{
    [CreateAssetMenu(menuName = "RPGSystem/RPGSystemGlobals", fileName = nameof(RPGSystemGlobals))]
    public class RPGSystemGlobals : ScriptableObject
    {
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
        
        public int ExpToLv(float exp, int defaultLevel = 1)
        {
            return expTable.ExpToLv(exp, defaultLevel);
        }
        
        public virtual void Dispose()
        {
            instance = null;
            messageSystem.Dispose();
            messageSystem = null;
        }
    }
}