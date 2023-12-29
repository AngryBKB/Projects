using System.Collections.Generic;
using Framework.ECS;

namespace Examples
{
    public class Room : Entity
    {
        private Unit unit;
        private readonly List<Unit> units = new List<Unit>();

        private int tick;
        
        private Room() : base(nameof(Room))
        {
            
        }

        public static Room Create()
        {
            var room = new Room();
            room.AddComponent<RoomComponent>();
            
            return room;
        }

        public void Enter(RoomData data)
        {
            tick = data.tick;
            var datas = data.units;
            for (var i = 0; i < datas.Count; i++)
            {
                var d = datas[i];
                var u = CreateUnit(d);
                units.Add(u);
            }

            unit = units[0];
            unit.SetLocalPlayer();
        }

        private Unit CreateUnit(UnitData data)
        {
            unit = new Unit(data);
            unit.SetParent(this);

            LockstepManager.Instance.CreateView(unit);
            
            return unit;
        }

        public void Tick()
        {
            foreach (var u in units)
            {
                u.Tick();
            }
        }

        public void UnitEnter(UnitData data)
        {
            var u = CreateUnit(data);
            units.Add(u);
        }
        
        public void UnitLeave(int id)
        {
            for (var i = 0; i < units.Count; i++)
            {
                var u = units[i];
                if (u.data.id == id)
                {
                    units.RemoveAt(i);
                    Destroy(u);
                    LockstepManager.Instance.RemoveView(u);
                    break;
                }
            }
        }

        public void Exit()
        {
            LockstepManager.Instance.RemoveAllView();
            units.Clear();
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