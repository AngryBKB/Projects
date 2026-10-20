using Framework.EntityComponent;

namespace Examples
{
    public abstract class SyncWorld : Entity
    {
        public WorldState state { get; protected set; }
        
        public SyncWorld() : this(nameof(SyncWorld))
        {
            
        }

        public SyncWorld(string name, Entity parent = null) : base(name, parent)
        {
            state = WorldState.Loading;
        }
    }

    public enum WorldState
    {
        Loading,
        Running,
    }
}