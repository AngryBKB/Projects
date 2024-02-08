using System.Collections.Generic;
using Framework.ECS;
using Framework.Logger;

namespace Examples.Lockstep
{
    public class Room : Entity
    {
        public int frame { get; private set; }
        public int seed { get; private set; }
        private readonly FixedUpdate fixedUpdate;
        public readonly List<Unit> units = new List<Unit>();
        private readonly FrameCmd frameCmd = new FrameCmd() { roomCmds = new List<RoomCmd>(), unitCmds = new List<UnitCmds>()};
        public readonly List<FrameCmd> historyCmds = new List<FrameCmd>();
        public const float deltaTime = 0.066f;

        public Room(Entity p) : base(nameof(Room), p)
        {
            frame = 0;
            seed = (int)Time.time;
            fixedUpdate = new FixedUpdate(deltaTime);
            fixedUpdate.onTick += Step;

            AddComponent<RoomComponent>();
        }

        public void Update()
        {
            fixedUpdate.Update();
        }

        private void Step(float _)
        {
            frame += 1;
            var sendCmd = new FrameCmd
            {
                frame = frame,
            };

            var count = frameCmd.roomCmds.Count;
            if (count > 0)
            {
                sendCmd.roomCmds = new List<RoomCmd>(count);
                for (var i = 0; i < count; i++)
                {
                    var cmd = frameCmd.roomCmds[i];
                    if (HandleRoomCmd(cmd))
                    {
                        sendCmd.roomCmds.Add(cmd);
                    }
                }
            }
            
            count = frameCmd.unitCmds.Count;
            if (count > 0)
            {
                sendCmd.unitCmds = new List<UnitCmds>(frameCmd.unitCmds);
            }

            if (sendCmd.HasAnyCmd())
            {
                historyCmds.Add(sendCmd);
            }

            var s_stepRoom = new S_StepRoom
            {
                cmd = sendCmd,
            };
            
            count = units.Count;
            for (var i = 0; i < count; i++)
            {
                var unit = units[i];
                unit.player.session.Send(s_stepRoom);
            }

            frameCmd.Clear();

            if (count == 0)
            {
                Destroy(this);
            }
        }

        public bool Enter(Player player)
        {
            if (!units.Exists(u => u.player == player))
            {
                var data = new UnitData()
                {
                    id = player.userID, name = player.userName
                };

                var roomCmd = new RoomCmd()
                {
                    type = RoomCmdType.EnterRoom,
                    unit = data
                };

                roomCmd.SetPlayer(player);

                AddRoomCmd(roomCmd);
                return true;
            }
            
            return false;
        }

        public void Leave(Player player)
        {
            AddRoomCmd(new RoomCmd()
            {
                type = RoomCmdType.LeaveRoom,
                id = player.userID
            });
        }

        public void OnUnitCmd(int id, int f, UnitCmd cmd)
        {
            var t = frame + 1;
            if (f == t)
            {
                frameCmd.unitCmds.Add(new UnitCmds() { id = id, unitCmd = cmd });
            }
            else if (f < t)
            {
                if (t - f <= 3)
                {
                    frameCmd.unitCmds.Add(new UnitCmds() { id = id, unitCmd = cmd });
                }
                else
                {
                    Log.Error("ignore cmd: {0}, {1}", f, t);
                }
            }
            else
            {
                Log.Error("receive cmd: {0}, {1}", f, t);
            }
        }

        public void AddRoomCmd(RoomCmd cmd)
        {
            frameCmd.roomCmds.Add(cmd);
        }

        private bool HandleRoomCmd(RoomCmd cmd)
        {
            switch (cmd.type)
            {
                case RoomCmdType.EnterRoom:
                {
                    var player = cmd.GetPlayer();
                    if (player.isDisposed)
                    {
                        return false;
                    }

                    var unit = new Unit(player, this);
                    unit.onDisconnect += OnUnitDisconnect;
                    units.Add(unit);
                    break;
                }
                case RoomCmdType.LeaveRoom:
                {
                    var id = cmd.id;
                    var count = units.Count;
                    for (var i = 0; i < count; i++)
                    {
                        var unit = units[i];
                        if (unit.player.userID == id)
                        {
                            units.RemoveAt(i);
                            unit.onDisconnect -= OnUnitDisconnect;
                            Destroy(unit);
                            break;
                        }
                    }

                    break;
                }
            }

            return true;
        }

        private void OnUnitDisconnect(Unit unit)
        {
            Leave(unit.player);
        }
    }

    public class RoomComponent : ComponentBase, IAwakeSystem, IUpdateSystem
    {
        private Room room;
        
        public void Awake()
        {
            room = (Room)entity;
        }

        public void Update()
        {
            room.Update();
        }
    }
}