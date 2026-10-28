using System.Collections.Generic;
using Framework.Core;
using Framework.EntityComponent;

namespace Examples
{
    public abstract class SyncWorld : Entity
    {
        public int frame { get; protected set; }
        public LFloat deltaTime { get; protected set; }
        public WorldState worldState { get; protected set; } = WorldState.Loading;
        protected readonly List<WorldComponent> worldComponents = new List<WorldComponent>();

        public virtual LFloat time
        {
            get
            {
                return frame * deltaTime;
            }
            protected set
            {
                
            }
        }

        public readonly GameEvent events = new GameEvent();

        public SyncWorld() : this(nameof(SyncWorld))
        {
            
        }

        public SyncWorld(string name) : base(name)
        {
            
        }

        public SyncWorld(string name, Entity p) : base(name, p)
        {
            
        }

        protected void TickWorldComponent()
        {
            foreach (var worldComponent in worldComponents)
            {
                worldComponent.Tick();
            }
        }
        
        public T AddWorldComponent<T>() where T : WorldComponent, new()
        {
            var t = AddComponent<T>();
            worldComponents.Add(t);

            return t;
        }
        
        public T GetWorldComponent<T>() where T : WorldComponent
        {
            foreach (var worldComponent in worldComponents)
            {
                if (worldComponent is T t)
                {
                    return t;
                }
            }
            
            return null;
        }

        public virtual void Dispose()
        {
            
        }
    }

    public enum WorldState
    {
        Loading,
        Running,
    }
}