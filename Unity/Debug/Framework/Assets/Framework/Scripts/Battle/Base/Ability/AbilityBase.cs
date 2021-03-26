using System;

namespace Framework.Battle
{
    public abstract class AbilityBase : Entity
    {
        public AbilityConfig config { get; private set; }

        public UnitBase owner { get { return Parent as UnitBase; } }

        public UnitBase caster { get { return owner; } }

        public BattleTimer timer { get; private set; }
        public uint state { get; private set; } = Constants.Ability_State_Ready;
        
        public int index { get; set; }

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
            this.config = config;
            timer = new BattleTimer(0, OnTimerFinished);
            
            OnCreate();
        }

        protected virtual void OnCreate()
        {
            
        }

        public virtual void OnAdd()
        {
            
        }
        
        public virtual void OnRemove()
        {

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
            base.OnUpdate();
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
                var t = level - 1;
                if (t < 0)
                {
                    return 0;
                }
                
                if (t > value.Length - 1)
                {
                    t = value.Length - 1;
                }
                
                return value[t];
            }

            return 0;
        }

        public virtual void OnCalculateStatBonus()
        {
            
        }
    }
}