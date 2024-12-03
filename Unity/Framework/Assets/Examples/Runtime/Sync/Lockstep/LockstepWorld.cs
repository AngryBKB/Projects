using System;
using System.Collections.Generic;
using Examples.Lockstep.FSM;

namespace Examples.Lockstep
{
    public class LockstepWorld : SyncWorld
    {
        public int serverFrame { get; private set; }
        public LRandom random { get; private set; }
        public override LFloat time { get; protected set; }
        public GameMode gameMode { get; private set; }

        private CommandSyncComponent commandSyncComponent;
        public readonly Dictionary<int, GamePlayerData> gamePlayerDatas = new Dictionary<int, GamePlayerData>();
        private readonly FastList<int, Unit> units = new FastList<int, Unit>();
        private readonly List<Unit> addUnits = new List<Unit>();
        private readonly List<Unit> removeUnits = new List<Unit>();
        
        public event Action onStartTick;
        public event Action onBeforeTick;
        public event Action onAfterTick;

        public bool isMultiPlayer
        {
            get
            {
                return gameMode == GameMode.MultiPlayer;
            }
        }

        public bool isSinglePlayer
        {
            get
            {
                return gameMode == GameMode.SinglePlayer;
            }
        }

        public bool isReplay
        {
            get
            {
                return gameMode == GameMode.Replay;
            }
        }

        public bool isEnd
        {
            get
            {
                return frame >= serverFrame;
            }
        }

        public static LockstepWorld Create(GameMode gameMode)
        {
            var world = new LockstepWorld(gameMode);
            return world;
        }

        private LockstepWorld(GameMode gameMode) : base(nameof(LockstepWorld))
        {
            this.gameMode = gameMode;
            AddWorldComponent<StateSystemManager>();
        }

        public void Enter(GameData gameData)
        {
            commandSyncComponent = AddComponent<CommandSyncComponent>();

            serverFrame = gameData.frame;
            deltaTime = gameData.deltaTime;
            random = new LRandom(gameData.seed);

            foreach (var data in gameData.playerDatas)
            {
                gamePlayerDatas.Add(data.id, data);
            }

            if (gameData.cmds != null)
            {
                foreach (var cmd in gameData.cmds)
                {
                    commandSyncComponent.AddCommand(cmd.frame, cmd.unitCmds);
                }
            }
        }

        public void Init()
        {
            foreach (var playerData in gamePlayerDatas.Values)
            {
                CreateUnit(playerData.id, playerData.name, LVector3.zero);
            }
        }

        public void Start()
        {
            if (state == WorldState.Loading)
            {
                state = WorldState.Game;
                if (isSinglePlayer)
                {
                    AddComponent<SimulatorServer>();
                }
                
                events.Dispatch(LockstepEventType.Start);
            }
        }
        
        public void SetGameLoadings(List<PlayerLoadingData> datas)
        {
            foreach (var data in datas)
            {
                SetGameLoading(data);
            }
        }

        public void SetGameLoading(PlayerLoadingData data)
        {
            if (gamePlayerDatas.TryGetValue(data.userID, out var playerData))
            {
                playerData.loadingPercent = data.percent;
                gamePlayerDatas[data.userID] = playerData;
            }
        }
        
        public void Step(FrameCmd cmd)
        {
            serverFrame = cmd.frame;
            commandSyncComponent.AddCommand(cmd.frame, cmd.unitCmds);

            foreach (var unit in units)
            {
                unit.Step();
            }
        }

        public void Tick()
        {
            if (state != WorldState.Game || isEnd)
            {
                return;
            }

            if (frame == 0)
            {
                if (onStartTick != null)
                {
                    onStartTick();
                }
            }
            
            frame += 1;
            time += deltaTime;
                
            if (onBeforeTick != null)
            {
                onBeforeTick();
            }

            foreach (var unit in units)
            {
                unit.BeforeTick();
            }
                
            commandSyncComponent.Execute(frame);
            foreach (var worldComponent in worldComponents)
            {
                worldComponent.Tick();
            }
                
            foreach (var unit in units)
            {
                unit.Tick();
            }
            
            foreach (var unit in units)
            {
                unit.AfterTick();
            }

            if (onAfterTick != null)
            {
                onAfterTick();
            }

            if (addUnits.Count > 0)
            {
                foreach (var unit in addUnits)
                {
                    units.Add(unit.id, unit);
                }
                    
                addUnits.Clear();
            }

            if (removeUnits.Count > 0)
            {
                foreach (var unit in removeUnits)
                {
                    DestroyUnitInternal(unit);
                }
                    
                removeUnits.Clear();
            }
        }

        public void SendCommand(C_UnitCmd cmd)
        {
            if (state != WorldState.Game)
            {
                return;
            }
            
            if (isMultiPlayer)
            {
                session.Send(cmd);
            }
            else if (isSinglePlayer)
            {
                GetComponent<SimulatorServer>().OnUnitCmd(cmd.frame, cmd.cmds);
            }
        }
        
        public T AddWorldComponent<T>() where T : WorldComponent, new()
        {
            var t = AddComponent<T>();
            worldComponents.Add(t);
            
            return t;
        }
        
        public Unit CreateUnit(int unitId, string unitName, LVector3 position)
        {
            var unit = new LockstepUnit(unitId, unitName, this);
            if (unitId == Player.current.userID && !isReplay)
            {
                unit.AddComponent<InputComponent>();
                unit.SetLocalPlayer();
            }

            unit.transform.TeleportPosition(position);
            AddUnit(unit);
            events.Dispatch(LockstepEventType.SpawnUnit, unit);

            return unit;
        }

        public void DestroyUnit(Unit unit)
        {
            if (state == WorldState.Game)
            {
                removeUnits.Add(unit);
            }
            else
            {
                DestroyUnitInternal(unit);
            }
        }

        private void DestroyUnitInternal(Unit unit)
        {
            events.Dispatch(LockstepEventType.DestroyUnit, unit);
            RemoveUnit(unit);
            Destroy(unit);
        }

        private void AddUnit(Unit unit)
        {
            if (state == WorldState.Game)
            {
                addUnits.Add(unit);
            }
            else
            {
                units.Add(unit.id, unit);
            }
        }

        private void RemoveUnit(Unit unit)
        {
            units.Remove(unit.id);
        }

        public Unit FindUnit(int id)
        {
            units.TryGetValue(id, out var unit);
            return unit;
        }
    }

    public enum GameMode
    {
        MultiPlayer,
        SinglePlayer,
        Replay,
    }
}