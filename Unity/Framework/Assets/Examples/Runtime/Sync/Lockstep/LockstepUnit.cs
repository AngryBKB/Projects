using System;
using System.Collections.Generic;
using Examples.Lockstep.FSM;
using Framework.ECS;

namespace Examples.Lockstep
{
    public class LockstepUnit : Unit
    {
        private readonly Dictionary<ushort, Action<ICommand>> commandActions = new Dictionary<ushort, Action<ICommand>>(10);

        public LockstepUnit(int id, string name, Entity world) : base(id, name, world)
        {
            commandActions.Add(CommandCode.Move, ExecuteMoveCommand);
            commandActions.Add(CommandCode.Sprint, ExecuteSprintCommand);
            commandActions.Add(CommandCode.Spawn, ExecuteSpawnCommand);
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
            var code = CommandTypeHelper.GetCode(command.GetType());
            if (commandActions.TryGetValue(code, out var action))
            {
                action(command);
            }
        }

        private void ExecuteMoveCommand(ICommand command)
        {
            var moveCommand = (MoveCommand) command;
            var moveInput = LVector2.Normalize(moveCommand.move);
            var direction = new LVector3(moveInput.x, 0, moveInput.y);
            
            transform.MoveDirection(direction);
            transform.MovePosition(transform.position + direction * (world.deltaTime * GetSpeed()));

            var position = transform.position;
            if (LMath.Abs(position.x) >= 30 || LMath.Abs(position.z) >= 30)
            {
                transform.TeleportPosition(LVector3.zero);
            }
        }

        private void ExecuteSprintCommand(ICommand command)
        {
            var sprintCommand = (SprintCommand) command;
            if (sprintCommand.stateInput == StateInput.Enter)
            {
                isSprint = true;
            }
            else if (sprintCommand.stateInput == StateInput.Leave)
            {
                isSprint = false;
            }
        }

        private void ExecuteSpawnCommand(ICommand command)
        {
            var spawnCommand = (SpawnCommand) command;
            
            var w = (LockstepWorld) world;

            var unitId = w.random.Next();
            var unit = w.CreateUnit(unitId, "spawn:" + unitId, spawnCommand.position, LVector3.forward);

            var lifeTimeComponent = unit.AddUnitComponent<UnitLifeTimeComponent>();
            lifeTimeComponent.SetLifeTime(w.random.Next(10, 20));

            var stateSystem = unit.AddComponent<StateSystem>();
            stateSystem.AddState(new IdleState());
            stateSystem.AddState(new MoveState());
            stateSystem.ChangeState(StateType.Idle);
        }
    }
}