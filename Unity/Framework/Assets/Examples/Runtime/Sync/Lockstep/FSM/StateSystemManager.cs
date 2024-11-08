using System.Collections.Generic;

namespace Examples.Lockstep.FSM
{
    public class StateSystemManager : WorldComponent
    {
        public readonly List<StateSystem> systems = new List<StateSystem>();

        public override void Tick()
        {
            foreach (var system in systems)
            {
                system.Update(world.deltaTime);
            }
        }

        public void AddSystem(StateSystem system)
        {
            systems.Add(system);
        }

        public void RemoveSystem(StateSystem system)
        {
            systems.Remove(system);
        }
    }
}