using System;
using System.Collections.Generic;
using Framework.Core;
using Framework.ECS;

namespace Examples
{
    public abstract class SyncWorld : Entity
    {
        public int frame { get; protected set; }
        public LFloat deltaTime { get; protected set; }
        public WorldState state { get; protected set; } = WorldState.Loading;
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

        public SessionComponent session { get; private set; }
        public readonly GameEvent<Enum> events  = new GameEvent<Enum>();

        public SyncWorld() : this(nameof(SyncWorld))
        {
            
        }

        public SyncWorld(string name) : base(name)
        {
            session = AddComponent<SessionComponent>();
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
    }

    public enum WorldState
    {
        Loading,
        Game,
    }
}