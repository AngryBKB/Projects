using Framework.ECS;

namespace Examples
{
    public class Unit : Entity
    {
        public Player player { get; private set; }
        public SessionComponent session { get; private set; }

        public float[] position = new float[3];
        public float rotation;

        public static Unit Create(Player player)
        {
            var unit = new Unit(player);
            unit.AddComponent<UnitComponent>();
            
            return unit;
        }

        private Unit(Player player) : base(nameof(Unit))
        {
            this.player = player;
            
            session = player.GetComponent<SessionComponent>();
            session.onDisconnect += OnDisconnect;
        }

        private void OnDisconnect()
        {
            ((Room)parent).Leave(player);
        }

        public void Dispose()
        {
            session.onDisconnect -= OnDisconnect;
            player = null;
            session = null;
        }
    }
    
    public class UnitComponent : ComponentBase, IDestroySystem
    {
        public void OnDestroy()
        {
            ((Unit)entity).Dispose();
        }
    }
}