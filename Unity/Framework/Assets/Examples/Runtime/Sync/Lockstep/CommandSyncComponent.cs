using System.Collections.Generic;
using Framework.ECS;
using Framework.Pool;
using Newtonsoft.Json;

namespace Examples.Lockstep
{
    public class CommandSyncComponent : ComponentBase, IAwakeSystem
    {
        private LockstepWorld world;
        public readonly Dictionary<int, List<ICommand>> commands = new Dictionary<int, List<ICommand>>();

        public void Awake()
        {
            world = (LockstepWorld) entity;
        }

        public void AddCommand(int frame, List<UnitCmds> cmds)
        {
            if (cmds != null)
            {
                foreach (var cmd in cmds)
                {
                    AddCommand(frame, cmd.commands);
                }
            }
        }
        
        public void AddCommand(int frame, List<CommandJson> cmds)
        {
            if (cmds == null)
            {
                return;
            }
            
            if (!commands.TryGetValue(frame, out var lists))
            {
                lists = ListPool<ICommand>.Get();
                commands.Add(frame, lists);
            }

            foreach (var cmd in cmds)
            {
                var type = cmd.type;
                var json = cmd.json;
                if (type == (int) CommandType.Move)
                {
                    var moveCommand = JsonConvert.DeserializeObject<MoveCommand>(json);
                    lists.Add(moveCommand);
                }
                else if (type == (int) CommandType.Sprint)
                {
                    var sprintCommand = JsonConvert.DeserializeObject<SprintCommand>(json);
                    lists.Add(sprintCommand);
                }
            }
        }
        public void Execute(int frame)
        {
            if (commands.TryGetValue(frame, out var cmds))
            {
                foreach (var cmd in cmds)
                {
                    if (cmd is MoveCommand moveCommand)
                    {
                        ExecuteMoveCommand(moveCommand);
                    }
                    else if (cmd is SprintCommand sprintCommand)
                    {
                        ExecuteSprintCommand(sprintCommand);
                    }
                }
                
                ListPool<ICommand>.Release(cmds);
                commands.Remove(frame);
            }
        }

        private void ExecuteMoveCommand(MoveCommand command)
        {
            var move = LVector2.Normalize(command.move);//LVector2.ClampMagnitude(command.move, LFloat.one);
            var direction = new LVector3(move.x, 0, move.y);
            
            var unit = world.FindUnit(command.id);
            unit.transform.direction = direction;
            unit.transform.Move(direction * (world.deltaTime * unit.GetSpeed()));
        }

        private void ExecuteSprintCommand(SprintCommand command)
        {
            var unit = world.FindUnit(command.id);
            if (command.stateInput == StateInput.Enter)
            {
                unit.isSprint = true;
            }
            else if (command.stateInput == StateInput.Leave)
            {
                unit.isSprint = false;
            }
        }
    }
}