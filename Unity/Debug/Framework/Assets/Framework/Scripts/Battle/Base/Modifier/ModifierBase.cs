namespace Framework.Battle
{
    public abstract class ModifierBase : Entity
    {
        public ModifierConfig config { get; private set; }
        public AbilityBase ability { get; private set; }
        
        public int id { get { return config.ID; } }
        public UnitBase caster { get; private set; }
        public UnitBase owner { get { return parent as UnitBase; } }

        public float duration { get; private set; }

        public BattleTimer timer { get; private set; }

        public int stackCount { get; set; } = 1;

        internal void OnInit(ModifierConfig config, AbilityBase ability, UnitBase caster, float duration)
        {
            this.config = config;
            this.ability = ability;
            this.caster = caster;
            this.duration = duration;
            ResetTimer();
            OnCreate();
        }

        protected virtual void OnCreate()
        {
            
        }

        public void Refresh(float duration)
        {
            this.duration = duration;
            ResetTimer();
            OnRefresh();
        }

        private void ResetTimer()
        {
            if (duration > 0)
            {
                if (timer == null)
                {
                    timer = new BattleTimer(duration, OnTimerFinish);
                }
                else
                {
                    timer.Restart(duration);
                }
            }
            else
            {
                timer?.Clear();
            }
        }
        
        protected virtual void OnRefresh()
        {
            
        }

        public virtual uint[] GetAttributes()
        {
            return config.attributes;
        }
        
        public virtual float[] GetAttributeValues()
        {
            return config.attributeValues;
        }

        public virtual float GetAttributeValue(uint attribute)
        {
            return 0;
        }

        public virtual uint[] GetStates()
        {
            return config.states;
        }

        public virtual void OnRemoved()
        {
            
        }

        private void OnTimerFinish()
        {
            caster.RemoveModifier(this);
        }

        protected override void OnUpdate()
        {
            base.OnUpdate();
            timer?.OnUpdate();
        }
        
        public bool RemoveOnDeath()
        {
            return config.removeOnDeath;
        }
    }
}