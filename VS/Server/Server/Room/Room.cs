using System.Collections.Generic;
using Framework.ECS;

namespace Examples
{
    public class Room : Entity
    {
        public int tick { get; private set; }
        public readonly List<Unit> units = new List<Unit>();

        private Room() : base(nameof(Room))
        {
            tick = 0;
        }
        
        public static Room Create()
        {
            var room = new Room();
            room.AddComponent<RoomComponent>();
            
            return room;
        }

        public void Tick()
        {
            tick += 1;
        }

        public bool Enter(Player player, out Unit unit)
        {
            if (!units.Exists(u => u.player == player))
            {
                unit = Unit.Create(player);
                unit.SetParent(this);
                
                unit.position[0] = 100;
                unit.position[1] = 0;
                unit.position[2] = 100;
                unit.rotation = 0;

                var data = new UnitData()
                {
                    id = player.userID, name = player.userName, tranform = new TranformData()
                    {
                        position = unit.position,
                        rotation = unit.rotation
                    }
                };

                if (units.Count > 0)
                {
                    var s_enterRoom = new S_EnterRoom
                    {
                        unit = data
                    };
                
                    foreach (var u in units)
                    {
                        u.session.Send(s_enterRoom);
                    }
                }

                units.Add(unit);

                return true;
            }
            
            unit = default;
            return false;
        }

        public void Leave(Player player)
        {
            if (!units.Exists(u => u.player == player))
            {
                return;
            }
            
            if (units.Count > 1)
            {
                var s_leaveRoom = new S_LeaveRoom
                {
                    id = player.userID
                };

                for (var i = 0; i < units.Count; i++)
                {
                    var unit = units[i];
                    if (unit.player == player)
                    {
                        units.RemoveAt(i);
                        Destroy(unit);
                        i -= 1;
                    }
                    else
                    {
                        unit.session.Send(s_leaveRoom);
                    }
                }
            }
            else
            {
                foreach (var unit in units)
                {
                    Destroy(unit);
                }
                
                units.Clear();
            }

            if (units.Count == 0)
            {
                Destroy(this);
            }
        }
    }

    public class RoomComponent : ComponentBase, IAwakeSystem, IFixedUpdateSystem
    {
        private Room room;
        
        public void Awake()
        {
            room = (Room)entity;
        }

        public void FixedUpdate()
        {
            room.Tick();
        }
    }
}