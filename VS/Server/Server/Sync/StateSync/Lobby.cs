using System.Collections.Generic;
using Framework.EntityComponent;

namespace Examples.StateSync
{
    public class Lobby : Entity
    {
        public int frame { get; private set; }
        public int seed { get; }
        public LRandom random { get; }
        private readonly FixedUpdate fixedUpdate;
        public readonly List<StateSyncUnit> units = new List<StateSyncUnit>();
        private readonly List<UnitState> frameStates = new List<UnitState>();
        public static readonly LFloat deltaTime = new LFloat(33);

        public Lobby(Entity p) : base(nameof(Lobby), p)
        {
            seed = (int)Time.time;
            random = new LRandom(seed);
            fixedUpdate = new FixedUpdate(deltaTime.ToFloat());
            fixedUpdate.onTick += Tick;
            
            AddComponent<LobbyComponent>();
        }

        public void Update()
        {
            fixedUpdate.Update();
        }

        private void Tick(float _)
        {
            frame += 1;
            foreach (var unit in units)
            {
                unit.Tick(deltaTime);
                if (unit.CalcCurrState(out var state))
                {
                    frameStates.Add(state);
                }
            }

            if (frameStates.Count > 0)
            {
                var s_unitState = new S_UnitState()
                {
                    states = frameStates
                };
                
                foreach (var unit in units)
                {
                    unit.player.session.Send(s_unitState);
                }
                
                frameStates.Clear();
            }
        }

        public void OnUnitCommand(int id, ReqCommand command)
        {
            var u = FindUnit(id);
            if (u == null)
            {
                return;
            }

            u.OnUnitCommand(command);
        }

        public bool Enter(Player player, out StateSyncUnit unit)
        {
            if (!units.Exists(u => u.player == player))
            {
                unit = new StateSyncUnit(player, this);
                unit.onDisconnect += OnUnitDisconnect;
                unit.transform.position = new LVector3(new LFloat(random.Next(-20000, 20000)), 0, new LFloat(random.Next(-20000, 20000)));
                unit.CalcCurrState(out _);
                units.Add(unit);
                return true;
            }

            unit = null;
            return false;
        }

        private void OnUnitDisconnect(Unit unit)
        {
            var player = unit.player;
            if (Leave(player))
            {
                var count = units.Count;
                if (count > 0)
                {
                    var s_leaveLobby = new S_LeaveLobby()
                    {
                        id = player.userID
                    };

                    for (var i = 0; i < count; i++)
                    {
                        var u = units[i];
                        u.player.session.Send(s_leaveLobby);
                    }
                }
            }
        }

        public bool Leave(Player player)
        {
            var flag = false;
            for (var i = 0; i < units.Count; i++)
            {
                var unit = units[i];
                if (unit.player == player)
                {
                    units.RemoveAt(i);
                    unit.onDisconnect -= OnUnitDisconnect;
                    Destroy(unit);
                    flag = true;
                    break;
                }
            }
            
            if (units.Count == 0)
            {
                Destroy(this);
            }

            return flag;
        }

        public S_LobbySnapshot CreateSnapshot()
        {
            var infos = new List<UnitInfo>(units.Count);
            foreach (var unit in units)
            {
                infos.Add(new UnitInfo
                {
                    data = new UnitData { id = unit.player.userID, name = unit.player.userName },
                    state = unit.GetCurrState()
                });
            }

            return new S_LobbySnapshot
            {
                inLobby = true,
                units = infos
            };
        }

        public StateSyncUnit FindUnit(int id)
        {
            foreach (var unit in units)
            {
                if (unit.player.userID == id)
                {
                    return unit;
                }
            }
            
            return null;
        }
    }

    public class LobbyComponent : ComponentBase, IAwakeSystem, IUpdateSystem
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
    }
}