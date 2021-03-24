using System;

namespace Framework.Battle
{
    public abstract class AbilityBase : Entity
    {
        public AbilityConfig abilityConfig { get; private set; }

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

        public void OnInit(AbilityConfig config)
        {
            abilityConfig = config;
            timer = new BattleTimer(0, OnTimerFinished);
        }

        protected virtual void OnCreate()
        {
            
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
                    timer.Restart(abilityConfig.cooldown);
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
                if (abilityConfig.castPoint <= 0)
                {
                    OnSpellStart();
                }
                else
                {
                    state = Constants.Ability_State_CastPoint;
                    timer.Restart(abilityConfig.castPoint);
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
            var values = abilityConfig.values;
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