using System.Collections.Generic;

namespace Examples.Lockstep.FSM
{
    public class StateSystemManager : WorldComponent
    {
        private readonly List<StateSystem> systems = new List<StateSystem>();
        private readonly List<StateSystem> addSystems = new List<StateSystem>();
        private readonly List<StateSystem> removeSystems = new List<StateSystem>();

        public override void Tick()
        {
            foreach (var system in systems)
            {
                system.Tick();
            }

            if (addSystems.Count > 0)
            {
                foreach (var system in addSystems)
                {
                    systems.Add(system);
                }
                
                addSystems.Clear();
            }

            if (removeSystems.Count > 0)
            {
                foreach (var system in removeSystems)
                {
                    systems.Remove(system);
                }
                
                removeSystems.Clear();
            }
        }

        public void AddSystem(StateSystem system)
        {
            addSystems.Add(system);
        }

        public void RemoveSystem(StateSystem system)
        {
            removeSystems.Add(system);
        }
    }
}