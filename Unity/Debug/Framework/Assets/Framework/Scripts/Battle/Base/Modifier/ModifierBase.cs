using System.Collections.Generic;

namespace Framework.Battle
{
    public abstract class ModifierBase : Entity
    {
        public AbilityBase ability { get; private set; }
        public UnitBase caster { get; private set; }
        public UnitBase parent { get; private set; }
        
        public virtual int id { get { return 0; } }

        public float duration { get; private set; }

        public BattleTimer timer { get; private set; }

        public readonly List<ModifiedProperty> modifiedProperties = new List<ModifiedProperty>();

        public void OnInit(AbilityBase ability, UnitBase caster, UnitBase parent, float duration)
        {
            this.ability = ability;
            this.caster = caster;
            this.parent = parent;
            this.duration = duration;
            ResetTimer();
            OnCreate();
        }

        protected virtual void OnCreate()
        {
            
        }

        public void Refresh(AbilityBase ability, UnitBase caster, UnitBase parent, float duration)
        {
            this.ability = ability;
            this.caster = caster;
            this.parent = parent;
            this.duration = duration;
            OnRefresh();
            ResetTimer();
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

        private void OnTimerFinish()
        {
            Destroy(this);
        }

        protected override void OnUpdate()
        {
            timer?.OnUpdate();
        }
    }
}