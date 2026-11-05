using System;
using System.Collections.Generic;
using Framework.EntityComponent;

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
        public event Action onStep;
        public event Action onBeforeTick;
        public event Action onAfterTick;
        public Action onStateSync;

        protected readonly List<UnitComponent> unitComponents = new List<UnitComponent>();
        
        public Unit(int id, string name, Entity parent) : base(nameof(Unit), parent)
        {
            this.id = id;
            userName = name;
            isLocalPlayer = false;
            isRemotePlayer = true;
            config = new UnitConfig();

            transform = AddComponent<TransformComponent>();
        }

        public void Step()
        {
            if (onStep != null)
            {
                onStep();
            }
        }
        
        public void BeforeTick()
        {
            if (onBeforeTick != null)
            {
                onBeforeTick();
            }
            
            OnBeforeTick();
        }

        protected virtual void OnBeforeTick()
        {
            
        }

        public void Tick()
        {
            foreach (var unitComponent in unitComponents)
            {
                unitComponent.Tick();
            }
            
            OnTick();
        }

        protected virtual void OnTick()
        {
            
        }

        public void AfterTick()
        {
            OnAfterTick();

            if (onAfterTick != null)
            {
                onAfterTick();
            }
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

        public T AddUnitComponent<T>() where T : UnitComponent, new()
        {
            var t = AddComponent<T>();
            unitComponents.Add(t);

            return t;
        }
    }
}