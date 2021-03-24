using System;

namespace Framework.Battle
{
    public abstract class AbilityBase : Object
    {
        public AbilityConfig config { get; private set; }

        public UnitBase parent { get; private set; }

        public UnitBase caster
        {
            get { return parent; }
        }

        public BattleTimer timer { get; private set; }
        public uint state { get; private set; } = Constants.Ability_State_Ready;

        private int m_Level;

        public int level
        {
            get { return m_Level; }
            set
            {
                if (m_Level == value)
                {
                    return;
                }

                m_Level = value;
                OnUpgrade();
            }
        }
        
        protected override void OnInit(params object[] args)
        {
            config = (AbilityConfig) args[0];
            timer = new BattleTimer(0, OnTimerFinished);
        }

        public virtual void OnAttach(UnitBase unit)
        {
            parent = unit;
        }
        
        public virtual void OnDetach()
        {
            parent = null;
        }

        public int GetLevel()
        {
            return level;
        }
        
        public void SetLevel(int lvl)
        {
            level = lvl;
            OnUpgrade();
        }

        private void OnTimerFinished()
        {
            switch (state)
            {
                case Constants.Ability_State_Ready:
                    break;
                case Constants.Ability_State_Spell:
                    break;
                case Constants.Ability_State_Cooldown:
                    state = Constants.Ability_State_Ready;
                    break;
                case Constants.Ability_State_CastPoint:
                    OnSpellStart();
                    state = Constants.Ability_State_Cooldown;
                    timer.Restart(config.cooldown);
                    break;
                default:
                    throw new NotSupportedException();
            }
        }
        
        protected override void OnUpdate()
        {
            timer?.OnUpdate();
        }

        public void Spell()
        {
            if (level == 0)
            {
                return;
            }
            
            if (state == Constants.Ability_State_Ready)
            {
                if (config.castPoint <= 0)
                {
                    OnSpellStart();
                }
                else
                {
                    state = Constants.Ability_State_CastPoint;
                    timer.Restart(config.castPoint);
                }
            }
        }

        protected virtual void OnSpellStart()
        {
            
        }

        protected virtual void OnUpgrade()
        {
            
        }

        public float GetSpeicalValue(int i)
        {
            var values = config.values;
            if (i >= 0 && i < values.Length)
            {
                var value = values[i];
                var index = level - 1;
                if (index < 0)
                {
                    return 0;
                }
                
                if (index > value.Length - 1)
                {
                    index = value.Length - 1;
                }
                
                return value[index];
            }

            return 0;
        }
    }
}