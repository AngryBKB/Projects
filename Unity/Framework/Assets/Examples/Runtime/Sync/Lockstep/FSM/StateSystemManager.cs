using System.Collections.Generic;

namespace Examples.Lockstep.FSM
{
    public class StateSystemManager : WorldComponent
    {
        private readonly List<StateSystem> systems = new List<StateSystem>();
        private readonly List<StateSystem> addSystems = new List<StateSystem>();
        private readonly List<StateSystem> removeSystems = new List<StateSystem>();

        private bool isTicking;

        public override void Tick()
        {
            isTicking = true;
            foreach (var system in systems)
            {
                system.Tick();
            }

            isTicking = false;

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
            if (isTicking)
            {
                addSystems.Add(system);
            }
            else
            {
                systems.Add(system);
            }
        }

        public void RemoveSystem(StateSystem system)
        {
            if (isTicking)
            {
                removeSystems.Add(system);
            }
            else
            {
                systems.Remove(system);
            }
        }
    }
}