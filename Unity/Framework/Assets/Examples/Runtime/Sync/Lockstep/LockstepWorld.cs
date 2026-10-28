using System;
using System.Collections.Generic;
using Examples.Lockstep.FSM;

namespace Examples.Lockstep
{
    public class LockstepWorld : SyncWorld
    {
        public int serverFrame
        {
            get;
            private set;
        }

        public LRandom random
        {
            get;
            private set;
        }

        public override LFloat time
        {
            get;
            protected set;
        }

        public GameMode gameMode
        {
            get;
            private set;
        }

        private readonly LockstepUpdater updater;
        private readonly CommandSyncComponent commandSyncComponent;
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

        public bool isAllLoadingComplete
        {
            get
            {
                foreach (var data in gamePlayerDatas.Values)
                {
                    if (data.loadingPercent < 1)
                    {
                        return false;
                    }
                }

                return true;
            }
        }

        public float speed
        {
            get
            {
                return updater.speed;
            }
        }

        public LockstepWorld(GameData gameData, GameMode gameMode) : base(nameof(LockstepWorld))
        {
            this.gameMode = gameMode;
            updater = new LockstepUpdater();
            updater.onTick += Tick;
            AddWorldComponent<StateSystemManager>();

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
                var x = random.Next(-20000, 20000);
                var y = random.Next(-20000, 20000);
                CreateUnit(playerData.id, playerData.name, new LVector3(new LFloat(x), LFloat.zero, new LFloat(y)), LVector3.forward);
            }
        }

        public void Start()
        {
            if (worldState == WorldState.Loading)
            {
                worldState = WorldState.Running;
                updater.SetDeltaTime(deltaTime);
                updater.StartTicking();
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

        public void Update(float realDeltaTime)
        {
            var behind = serverFrame - frame - 1;
            updater.Update(realDeltaTime, behind);
        }
        
        private void Tick()
        {
            if (worldState != WorldState.Running || isEnd)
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
            TickWorldComponent();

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

        public Unit CreateUnit(int unitId, string unitName, LVector3 position, LVector3 direction)
        {
            var unit = new LockstepUnit(unitId, unitName, this);
            if (unitId == Player.current.userID && !isReplay)
            {
                unit.SetLocalPlayer();
            }

            unit.transform.TeleportPosition(position);
            unit.transform.TeleportDirection(direction);
            
            AddUnit(unit);
            events.Dispatch(LockstepEventType.SpawnUnit, unit);

            return unit;
        }

        public void DestroyUnit(Unit unit)
        {
            if (worldState == WorldState.Running)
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
            if (worldState == WorldState.Running)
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

        public void ChangeSpeed()
        {
            updater.ChangeSpeed();
        }
        
        public override void Dispose()
        {
            updater.onTick -= Tick;
            updater.StopTicking();
            base.Dispose();
        }
    }

    public enum GameMode
    {
        MultiPlayer,
        SinglePlayer,
        Replay,
    }
}