namespace Framework.Battle
{
    public abstract class ModifierBase : Entity
    {
        public int id { get { return config.ID; } }
        public ModifierConfig config { get; private set; }
        public AbilityBase ability { get; private set; }
        public UnitBase caster { get; private set; }
        public UnitBase owner { get { return parent as UnitBase; } }
        
        public BattleTimer timer { get; } = new BattleTimer();

        public int stackCount { get; set; } = 1;

        internal void OnInit(ModifierConfig config, AbilityBase ability, UnitBase caster, float duration)
        {
            this.config = config;
            this.ability = ability;
            this.caster = caster;
            timer.SetOnFinish(OnTimerFinished);
            timer.Restart(duration);
            OnCreate();
        }

        protected virtual void OnCreate()
        {
            
        }

        public void Refresh(float duration)
        {
            timer.Restart(duration);
            OnRefresh();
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
            var length = config.attributeValues.Length;
            if (ability.level < 1 || length == 0)
            {
                return new float[0];
            }
            
            var i = ability.level - 1;
            if (i > length - 1)
            {
                i = length - 1;
            }
            
            return config.attributeValues[i];
        }

        public virtual uint[] GetStates()
        {
            return config.states;
        }

        public virtual void OnRemoved()
        {
            
        }

        private void OnTimerFinished()
        {
            caster.RemoveModifier(this);
        }

        protected override void OnUpdate()
        {
            base.OnUpdate();
            timer.OnUpdate();
        }
        
        public bool RemoveOnDeath()
        {
            return config.removeOnDeath;
        }
    }
}