using Framework.ECS;
using UnityEngine.Events;

namespace Examples
{
    public class Unit : Entity
    {
        public UnitData data { get; private set; }
        public bool isLocalPlayer { get; private set; }
        public bool isRemovePlayer { get; private set; }
        
        public event UnityAction onTick;

        public Unit(UnitData data)
        {
            this.data = data;
            isLocalPlayer = false;
            isRemovePlayer = true;
        }

        public void Tick()
        {
            onTick?.Invoke();
        }

        public void SetLocalPlayer()
        {
            isLocalPlayer = true;
            isRemovePlayer = false;
        }
    }
}