using Framework.ECS;
using UnityEngine;

namespace Examples
{
    public class NetTimeComponent : ComponentBase, IAwakeSystem, IUpdateSystem
    {
        private NetTime time;
        
        public void Awake()
        {
            time = ((Player)entity).time;
        }
        
        public void Update()
        {
            time.Update(Time.deltaTime);
        }
    }
}