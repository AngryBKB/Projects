using System;
using Framework.ECS;

namespace Examples
{
    public class Unit : Entity
    {
        public int id { get; private set; }
        public string userName { get; private set; }

        public SyncWorld world
        {
            get
            {
                return (SyncWorld) parent;
            }
        }

        public bool isLocalPlayer { get; private set; }
        public bool isRemotePlayer { get; private set; }
        public UnitConfig config { get; }
        public bool isSprint { get; set; }
        
        public TransformComponent transform { get; }
        public event Action onAfterTick;
        public Action onStateSync;

        public Unit(int id, string name, Entity p) : base(nameof(Unit), p)
        {
            this.id = id;
            userName = name;
            isLocalPlayer = false;
            isRemotePlayer = true;
            config = new UnitConfig();

            transform = AddComponent<TransformComponent>();
        }

        public void BeforeTick()
        {
            OnBeforeTick();
        }

        protected virtual void OnBeforeTick()
        {
            
        }

        public void Tick()
        {
            OnTick();
        }

        protected virtual void OnTick()
        {
            
        }

        public void AfterTick()
        {
            OnAfterTick();
            onAfterTick?.Invoke();
        }

        protected virtual void OnAfterTick()
        {
            
        }

        public void SetLocalPlayer()
        {
            isLocalPlayer = true;
            isRemotePlayer = false;
        }

        public LFloat GetSpeed()
        {
            return isSprint ? config.sprintSpeed : config.moveSpeed;
        }
    }
}