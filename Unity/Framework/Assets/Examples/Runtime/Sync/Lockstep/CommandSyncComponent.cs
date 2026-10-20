using System.Collections.Generic;
using Framework.EntityComponent;
using Framework.Pool;
using Newtonsoft.Json;

namespace Examples.Lockstep
{
    public class CommandSyncComponent : ComponentBase, IAwakeSystem
    {
        private LockstepWorld world;
        private readonly Dictionary<int, List<Commands>> frameCommands = new Dictionary<int, List<Commands>>();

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
                    AddCommand(frame, cmd.id, cmd.commands);
                }
            }
        }

        public void AddCommand(int frame, UnitCmds cmd)
        {
            AddCommand(frame, cmd.id, cmd.commands);
        }
        
        private void AddCommand(int frame, int id, List<CommandJson> cmds)
        {
            if (cmds == null || cmds.Count == 0)
            {
                return;
            }
            
            if (!frameCommands.TryGetValue(frame, out var lists))
            {
                lists = ListPool<Commands>.Get();
                frameCommands.Add(frame, lists);
            }

            var commands = new Commands();
            commands.id = id;
            foreach (var cmd in cmds)
            {
                var json = cmd.json;
                var type = CommandTypeHelper.GetType(cmd.code);

                var command = (ICommand) JsonConvert.DeserializeObject(json, type);
                commands.Add(command);
            }

            lists.Add(commands);
        }
        
        public void Execute(int frame)
        {
            if (frameCommands.TryGetValue(frame, out var cmds))
            {
                foreach (var cmd in cmds)
                {
                    var unit = (LockstepUnit) world.FindUnit(cmd.id);
                    LockstepUnit.Execute(unit, cmd.commands);
                    cmd.Dispose();
                }
                
                ListPool<Commands>.Release(cmds);
                frameCommands.Remove(frame);
            }
        }
    }
}