using System.Collections.Generic;

namespace Framework.Battle
{
    public abstract class ModifierBase : Object
    {
        public AbilityBase ability { get; private set; }
        public UnitBase caster { get; private set; }
        public UnitBase parent { get; private set; }
        
        public virtual int id { get { return 0; } }

        public float duration { get; private set; }

        public BattleTimer timer { get; private set; }

        public readonly List<ModifiedProperty> modifiedProperties = new List<ModifiedProperty>();

        protected override void OnInit(params object[] args)
        {
            InitData(args);
            ResetTimer();
        }

        public void Refresh(params object[] args)
        {
            InitData(args);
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

        private void InitData(params object[] args)
        {
            ability = (AbilityBase) args[0];
            caster = (UnitBase) args[1];
            parent = (UnitBase) args[2];
            duration = (float) args[3];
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