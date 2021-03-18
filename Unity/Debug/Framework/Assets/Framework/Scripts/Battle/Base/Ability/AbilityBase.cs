using System.Collections.Generic;

namespace Framework.Battle
{
    public abstract class AbilityBase
    {
        public int id;
        public string name;
        public UnitBase owner;
        private int level;

        public readonly Dictionary<int, float> values = new Dictionary<int, float>();

        public virtual void OnCreate()
        {
            values[0] = 3;
        }

        public virtual void OnAttach(UnitBase unit)
        {
            owner = unit;
        }
        
        public virtual void OnDetach()
        {
            owner = null;
        }

        public int GetLevel()
        {
            return level;
        }
        
        public void SetLevel(int level)
        {
            this.level = level;
            OnUpgrade();
        }
        
        public virtual void OnSpellStart()
        {
            
        }

        protected virtual void OnUpgrade()
        {
            
        }
    }
}