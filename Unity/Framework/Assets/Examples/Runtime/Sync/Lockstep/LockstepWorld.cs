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
        private CommandSyncComponent commandSyncComponent;
        public readonly Dictionary<int, GamePlayerData> gamePlayerDatas = new Dictionary<int, GamePlayerData>();
        private readonly List<WorldComponent> worldComponents = new List<WorldComponent>();
        private readonly Dictionary<int, int> unitIndexMap = new Dictionary<int, int>();
        private readonly List<Unit> units = new List<Unit>();
        public const int MaxTickFrameCount = 15;
        public event Action onBeforeTick;
        public event Action onAfterTick;

        public LockstepWorld() : base(nameof(LockstepWorld))
        {
            var stateSystemManager = AddComponent<StateSystemManager>();
            worldComponents.Add(stateSystemManager);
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

            foreach (var cmd in gameData.cmds)
            {
                commandSyncComponent.AddCommand(cmd.frame, cmd.unitCmds);
            }
        }

        public void Init()
        {
            foreach (var playerData in gamePlayerDatas.Values)
            {
                CreateUnit(playerData.id, playerData.name);
            }
        }

        public Unit CreateUnit(int unitId, string unitName)
        {
            Unit unit;
            if (unitId == Player.current.userID)
            {
                unit = new LockstepPlayerUnit(unitId, unitName, this);
                unit.SetLocalPlayer();
            }
            else
            {
                unit = new LockstepUnit(unitId, unitName, this);
            }

            unitIndexMap.Add(unit.id, units.Count);
            units.Add(unit);
            
            events.Dispatch(LockstepEventType.SpawnUnit, unit);

            return unit;
        }

        public void Start()
        {
            if (state == WorldState.Loading)
            {
                state = WorldState.Game;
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
        
        public void TickGame(FrameCmd cmd)
        {
            serverFrame = cmd.frame;
            commandSyncComponent.AddCommand(cmd.frame, cmd.unitCmds);
        }

        public override void LateUpdate()
        {
            Tick();
        }

        private void Tick()
        {
            if (state != WorldState.Game)
            {
                return;
            }
            
            var tickedFrame = 0;
            while (frame < serverFrame && tickedFrame < MaxTickFrameCount)
            {
                frame += 1;
                time += deltaTime;
                tickedFrame += 1;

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
            }
        }

        public Unit FindUnit(int id)
        {
            if (unitIndexMap.TryGetValue(id, out var index))
            {
                return units[index];
            }

            return null;
        }
    }
}