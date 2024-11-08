using System.Collections.Generic;
using Examples.Lockstep.FSM;
using Framework.ECS;

namespace Examples.Lockstep
{
    public class LockstepUnit : Unit
    {
        public LockstepUnit(int id, string name, Entity world) : base(id, name, world)
        {
            
        }

        public void Execute(List<ICommand> commands)
        {
            foreach (var command in commands)
            {
                Execute(command);
            }
        }

        private void Execute(ICommand command)
        {
            if (command is MoveCommand moveCommand)
            {
                ExecuteMoveCommand(moveCommand);
            }
            else if (command is SprintCommand sprintCommand)
            {
                ExecuteSprintCommand(sprintCommand);
            }
            else if (command is SpawnCommand spawnCommand)
            {
                ExecuteSpawnCommand(spawnCommand);
            }
        }
        
        private void ExecuteMoveCommand(MoveCommand command)
        {
            var moveInput = LVector2.Normalize(command.move);
            var direction = new LVector3(moveInput.x, 0, moveInput.y);
            
            transform.MoveDirection(direction);
            transform.MovePosition(transform.position + direction * (world.deltaTime * GetSpeed()));

            var position = transform.position;
            if (LMath.Abs(position.x) >= 10 || LMath.Abs(position.z) >= 10)
            {
                transform.TeleportPosition(LVector3.zero);
            }
        }

        private void ExecuteSprintCommand(SprintCommand command)
        {
            if (command.stateInput == StateInput.Enter)
            {
                isSprint = true;
            }
            else if (command.stateInput == StateInput.Leave)
            {
                isSprint = false;
            }
        }

        private void ExecuteSpawnCommand(SpawnCommand spawnCommand)
        {
            var w = (LockstepWorld) world;

            var unitId = w.random.Next();
            var unit = w.CreateUnit(unitId, nameof(spawnCommand) + unitId);
            var stateSystem = unit.AddComponent<StateSystem>();
            stateSystem.AddState(new IdleState());
            stateSystem.AddState(new MoveState());
            stateSystem.ChangeState(StateType.Idle);
        }
    }
}