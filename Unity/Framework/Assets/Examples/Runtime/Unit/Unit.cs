using System;
using Framework.ECS;

namespace Examples
{
    public class Unit : Entity
    {
        public UnitData data { get; }
        public bool isLocalPlayer { get; private set; }
        public bool isRemovePlayer { get; private set; }
        public UnitConfig config { get; }
        
        public TransformComponent transform { get; }
        public event Action onTick;
        public Action onStateSync;

        public Unit(UnitData data, Entity p) : base(nameof(Unit), p)
        {
            this.data = data;
            isLocalPlayer = false;
            isRemovePlayer = true;
            config = new UnitConfig();

            transform = AddComponent<TransformComponent>();
        }

        public virtual void Tick(LFloat deltaTime)
        {
            onTick?.Invoke();
        }

        public void SetLocalPlayer()
        {
            isLocalPlayer = true;
            isRemovePlayer = false;
        }
    }
}