using System;
using Framework.EntityComponent;

namespace Examples
{
    public class Unit : Entity
    {
        public Player player { get; private set; }
        public event Action<Unit> onDisconnect;
        
        public Unit(Player player, Entity p) : base(nameof(Unit), p)
        {
            this.player = player;
            player.session.onDisconnect += OnDisconnect;
            
            AddComponent<UnitComponent>();
        }

        private void OnDisconnect()
        {
            if (player != null && player.keepRuntimeOnDisconnect)
            {
                return;
            }

            if (onDisconnect != null)
            {
                onDisconnect.Invoke(this);
            }
        }
        
        public void Dispose()
        {
            player.session.onDisconnect -= OnDisconnect;
            player = null;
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