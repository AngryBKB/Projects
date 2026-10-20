using System;
using System.Collections.Generic;
using Examples.Lockstep.FSM;
using Framework.EntityComponent;

namespace Examples.Lockstep
{
    public class LockstepUnit : Unit
    {
        private static readonly Dictionary<ushort, Action<LockstepUnit, ICommand>> commandActions = new Dictionary<ushort, Action<LockstepUnit, ICommand>>(10);

        static LockstepUnit()
        {
            commandActions.Add(CommandCode.Move, ExecuteMoveCommand);
            commandActions.Add(CommandCode.Sprint, ExecuteSprintCommand);
            commandActions.Add(CommandCode.Spawn, ExecuteSpawnCommand);
        }

        public LockstepUnit(int id, string name, Entity world) : base(id, name, world)
        {

        }

        public static void Execute(LockstepUnit self, List<ICommand> commands)
        {
            foreach (var command in commands)
            {
                Execute(self, command);
            }
        }

        private static void Execute(LockstepUnit self, ICommand command)
        {
            var code = CommandTypeHelper.GetCode(command.GetType());
            if (commandActions.TryGetValue(code, out var action))
            {
                action(self, command);
            }
        }

        private static void ExecuteMoveCommand(LockstepUnit self, ICommand command)
        {
            var moveCommand = (MoveCommand) command;
            var moveInput = LVector2.Normalize(moveCommand.move);
            var direction = new LVector3(moveInput.x, 0, moveInput.y);

            var transform = self.transform;
            transform.MoveDirection(direction);
            transform.MovePosition(transform.position + direction * (self.world.deltaTime * self.GetSpeed()));

            var position = transform.position;
            if (LMath.Abs(position.x) >= 30 || LMath.Abs(position.z) >= 30)
            {
                transform.TeleportPosition(LVector3.zero);
            }
        }

        private static void ExecuteSprintCommand(LockstepUnit self, ICommand command)
        {
            var sprintCommand = (SprintCommand) command;
            if (sprintCommand.stateInput == StateInput.Enter)
            {
                self.isSprint = true;
            }
            else if (sprintCommand.stateInput == StateInput.Leave)
            {
                self.isSprint = false;
            }
        }

        private static void ExecuteSpawnCommand(LockstepUnit self, ICommand command)
        {
            var spawnCommand = (SpawnCommand) command;
            
            var world = (LockstepWorld) self.world;

            var unitId = world.random.Next();
            var unit = world.CreateUnit(unitId, "spawn:" + unitId, spawnCommand.position, LVector3.forward);

            var lifeTimeComponent = unit.AddUnitComponent<UnitLifeTimeComponent>();
            lifeTimeComponent.SetLifeTime(world.random.Next(10, 20));

            var stateSystem = unit.AddComponent<StateSystem>();
            stateSystem.AddState(new IdleState());
            stateSystem.AddState(new MoveState());
            stateSystem.ChangeState(StateType.Idle);
        }
    }
}