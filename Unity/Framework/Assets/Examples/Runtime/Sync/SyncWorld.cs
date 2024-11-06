using System;
using Framework.Core;
using Framework.ECS;

namespace Examples
{
    public abstract class SyncWorld : Entity
    {
        public int frame { get; protected set; }
        public LFloat deltaTime { get; protected set; }
        public WorldState state { get; protected set; } = WorldState.Loading;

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
            AddComponent<SyncWorldComponent>();
        }

        public virtual void LateUpdate()
        {
            
        }
    }

    public class SyncWorldComponent : ComponentBase, IAwakeSystem, ILateUpdateSystem
    {
        private SyncWorld syncWorld;

        public void Awake()
        {
            syncWorld = (SyncWorld) entity;
        }
        
        public void LateUpdate()
        {
            syncWorld.LateUpdate();
        }
    }

    public enum WorldState
    {
        Loading,
        Game,
    }
}