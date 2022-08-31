using System;

namespace Framework.Battle
{
    public class BattleException : SystemException
    {
        public BattleException() : base("Battle Exception")
        {
            
        }

        public BattleException(string message) : base(message)
        {
            
        }
    }
}