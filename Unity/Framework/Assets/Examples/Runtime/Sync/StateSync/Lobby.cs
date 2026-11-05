using System.Collections.Generic;
using Framework.EntityComponent;

namespace Examples.StateSync
{
    public class Lobby : SyncWorld
    {
        private readonly List<StateSyncUnit> units = new List<StateSyncUnit>();
        private readonly FixedUpdate fixedUpdate;

        public StateSyncUnit localUnit { get; private set; }
        public int sequence { get; private set; }
        
        private Lobby(Entity p) : base(nameof(Lobby), p)
        {
            deltaTime = new LFloat(33);
            worldState = WorldState.Running;
            fixedUpdate = new FixedUpdate(deltaTime.ToFloat());
            fixedUpdate.onTick += Tick;
        }

        public static Lobby Create(Entity p)
        {
            var lobby = new Lobby(p);
            lobby.AddComponent<LobbyComponent>();
            
            return lobby;
        }

        public void Enter(List<UnitInfo> infos)
        {
            var count = infos.Count;
            for (var i = 0; i < count; i++)
            {
                var info = infos[i];
                UnitEnter(info);
            }
        }
        
        private StateSyncUnit CreateUnit(UnitData data)
        {
            var unit = new StateSyncUnit(data, this);
            if (unit.id == Player.current.userID)
            {
                unit.SetLocalPlayer();
                localUnit = unit;
            }

            return unit;
        }
        
        public void UnitEnter(UnitInfo info)
        {
            var unit = CreateUnit(info.data);
            unit.OnUnitState(info.state);
            SyncViewManager.CreateView(unit);
            units.Add(unit);
        }
        
        public void UnitLeave(int id)
        {
            var count = units.Count;
            for (var i = 0; i < count; i++)
            {
                var unit = units[i];
                if (unit.id == id)
                {
                    units.RemoveAt(i);
                    SyncViewManager.RemoveView(unit);
                    Destroy(unit);
                    break;
                }
            }
        }

        public StateSyncUnit FindUnit(int id)
        {
            var count = units.Count;
            for (var i = 0; i < count; i++)
            {
                var unit = units[i];
                if (unit.id == id)
                {
                    return unit;
                }
            }
            
            return null;
        }
        
        public void OnUnitState(List<UnitState> states)
        {
            var count = states.Count;
            for (var i = 0; i < count; i++)
            {
                var state = states[i];
                if (state.id == localUnit.id)
                {
                    continue;
                }
                
                var unit = FindUnit(state.id);
                unit.OnUnitState(state);
            }
        }

        public void Update()
        {
            fixedUpdate.Update();
        }

        private void Tick(float _)
        {
            sequence += 1;
            
            TickWorldComponent();

            var count = units.Count;
            for (var i = 0; i < count; i++)
            {
                var unit = units[i];
                unit.Tick();
            }
        }

        public void Exit()
        {
            SyncViewManager.RemoveAll();
            units.Clear();
        }

        public void ApplySnapshot(List<UnitInfo> infos)
        {
            Exit();
            sequence = 0;
            if (infos != null)
            {
                Enter(infos);
            }
        }

        public override void Dispose()
        {
            fixedUpdate.onTick -= Tick;
            base.Dispose();
        }
    }

    public class LobbyComponent : ComponentBase, IAwakeSystem, IUpdateSystem, IDestroySystem
    {
        private Lobby lobby;
        
        public void Awake()
        {
            lobby = (Lobby)entity;
        }
        
        public void Update()
        {
            lobby.Update();
        }

        public void OnDestroy()
        {
            lobby.Dispose();
        }
    }
}