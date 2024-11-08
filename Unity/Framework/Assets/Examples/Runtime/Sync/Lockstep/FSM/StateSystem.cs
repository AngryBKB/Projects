using System.Collections.Generic;
using Framework.ECS;

namespace Examples.Lockstep.FSM
{
    public class StateSystem : ComponentBase, IAwakeSystem, IDestroySystem
    {
        public Unit unit { get; private set; }
        private IState currState;
        private readonly Dictionary<StateType, IState> states = new Dictionary<StateType, IState>();

        public void Awake()
        {
            unit = (Unit) entity;
            var world = (LockstepWorld) unit.world;
            var stateSystemManager = world.GetComponent<StateSystemManager>();
            stateSystemManager.AddSystem(this);
        }

        public void AddState(IState state)
        {
            states.Add(state.type, state);
            state.system = this;
        }

        public void ChangeState(StateType type)
        {
            if (states.TryGetValue(type, out var state))
            {
                if (currState != null)
                {
                    currState.Exit();
                }

                currState = state;
                if (currState != null)
                {
                    currState.Enter();
                }
            }
        }

        public void Update(float deltaTime)
        {
            if (currState != null)
            {
                currState.Update(deltaTime);
            }
        }

        public void OnDestroy()
        {
            var world = (LockstepWorld) unit.world;
            var stateSystemManager = world.GetComponent<StateSystemManager>();
            stateSystemManager.RemoveSystem(this);
        }
    }
}