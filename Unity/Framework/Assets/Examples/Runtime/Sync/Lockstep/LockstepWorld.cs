using System.Collections.Generic;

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

        public LockstepWorld() : base(nameof(LockstepWorld))
        {
            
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
        }

        public void Init()
        {
            foreach (var playerData in gamePlayerDatas.Values)
            {
                var unit = LockstepUnitCreator.CreateUnit(playerData, this);

                unitIndexMap.Add(unit.id, units.Count);
                units.Add(unit);
                
                SyncViewManager.CreateView(unit);
            }
        }

        public void Start()
        {
            events.Dispatch(LockstepEventType.Start);
        }
        
        public void OnGameLoadings(List<KeyValuePair<int, float>> values)
        {
            foreach (var (key, value) in values)
            {
                if (gamePlayerDatas.TryGetValue(key, out var data))
                {
                    data.loadingPercent = value;
                    gamePlayerDatas[key] = data;
                }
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
            var tickedFrame = 0;
            while (frame < serverFrame && tickedFrame < MaxTickFrameCount)
            {
                frame += 1;
                time += deltaTime;
                tickedFrame += 1;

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