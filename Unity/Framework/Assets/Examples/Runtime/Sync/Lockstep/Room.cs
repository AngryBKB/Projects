using System.Collections;
using System.Collections.Generic;
using Framework.ECS;

namespace Examples.Lockstep
{
    public class Room : Entity
    {
        public int frame { get; private set; }
        public RoomState state { get; private set; }
        public LRandom random { get; private set; }
        private readonly List<LockstepUnit> units = new List<LockstepUnit>();
        private List<FrameCmd> cmds = new List<FrameCmd>();

        private LockstepUnit localUnit;
        public static readonly LFloat deltaTime = new LFloat(66);

        public Room(Entity p) : base(nameof(Room), p)
        {
            
        }

        public void Enter(RoomData data)
        {
            state = RoomState.Enter;
            frame = data.frame;
            random = new LRandom(data.seed);
            cmds = data.cmds;
 
        }

        private LockstepUnit CreateUnit(UnitData data)
        {
            var unit = new LockstepUnit(data, this);
            if (unit.data.id == Player.current.userID)
            {
                localUnit = unit;
                localUnit.SetLocalPlayer();
            }
            
            return unit;
        }

        public void Start()
        {
            if (cmds.Count > 0)
            {
                SyncViewManager.Instance.StartCoroutine(ChasingFrame());
            }
            else
            {
                state = RoomState.Step;
            }
        }

        private IEnumerator ChasingFrame()
        {
            state = RoomState.Chase;
            var currCmd = 0;
            var serverFrame = frame;
            frame = 0;
            while (true)
            {
                var f = LMath.Max(serverFrame, cmds[cmds.Count - 1].frame);
                var i = frame + 1;
                const int max = 15;
                var e = LMath.Min(i + max, f);
                
                for (; i < e; i++)
                {
                    var cmd = cmds[currCmd];
                    if (cmd.frame == i)
                    {
                        FrameHandleCmd(cmd);
                        currCmd += 1;
                    }
                    
                    FrameTick();
                }

                if (i >= f)
                {
                    break;
                }
                
                yield return null;
            }
            
            state = RoomState.Step;
        }

        public void Step(FrameCmd frameCmd)
        {
            if (state < RoomState.Step)
            {
                cmds.Add(frameCmd);
                return;
            }

            FrameHandleCmd(frameCmd);
            FrameTick();

            localUnit.SendCmd(frame + 1);
        }

        private void FrameHandleCmd(FrameCmd frameCmd)
        {
            if (frameCmd.roomCmds != null)
            {
                var count = frameCmd.roomCmds.Count;
                for (var i = 0; i < count; i++)
                {
                    var cmd = frameCmd.roomCmds[i];
                    HandleRoomCmd(cmd);
                }
            }

            if (frameCmd.unitCmds != null)
            {
                var count = frameCmd.unitCmds.Count;
                for (var i = 0; i < count; i++)
                {
                    var cmd = frameCmd.unitCmds[i];
                    var unit = FindUnit(cmd.id);
                    unit.HandleRemoteCmd(cmd.unitCmd);
                }
            }
        }
        
        private void FrameTick()
        {
            frame += 1;
            var count = units.Count;
            for (var i = 0; i < count; i++)
            {
                var unit = units[i];
                unit.Tick(deltaTime);
            }
        }

        public void UnitEnter(UnitData data)
        {
            var unit = CreateUnit(data);
            SyncViewManager.CreateView(unit, deltaTime);
            units.Add(unit);
        }
        
        public void UnitLeave(int id)
        {
            var count = units.Count;
            for (var i = 0; i < count; i++)
            {
                var unit = units[i];
                if (unit.data.id == id)
                {
                    units.RemoveAt(i);
                    SyncViewManager.RemoveView(unit);
                    Destroy(unit);
                    break;
                }
            }
        }

        public LockstepUnit FindUnit(int id)
        {
            var count = units.Count;
            for (var i = 0; i < count; i++)
            {
                var unit = units[i];
                if (unit.data.id == id)
                {
                    return unit;
                }
            }
            
            return null;
        }
        
        private void HandleRoomCmd(RoomCmd cmd)
        {
            switch (cmd.type)
            {
                case RoomCmdType.EnterRoom:
                    UnitEnter(cmd.unit);
                    break;
                case RoomCmdType.LeaveRoom:
                    UnitLeave(cmd.id);
                    break;
            }
        }
        
        public void Exit()
        {
            SyncViewManager.RemoveAll();
            units.Clear();
        }
    }

    // public class RoomComponent : ComponentBase, IAwakeSystem, IUpdateSystem
    // {
    //     private Room room;
    //     
    //     public void Awake()
    //     {
    //         room = (Room)entity;
    //     }
    //     
    //     public void Update()
    //     {
    //         room.Update();
    //     }
    // }

    public enum RoomState
    {
        None,
        Enter,
        Chase,
        Step,
    }
}