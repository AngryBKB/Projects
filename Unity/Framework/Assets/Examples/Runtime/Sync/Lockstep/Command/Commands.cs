using System.Collections.Generic;
using Framework.Pool;

namespace Examples.Lockstep
{
    public class Commands
    {
        public int id;
        public List<ICommand> commands;

        public int count
        {
            get
            {
                return commands.Count;
            }
        }

        public void Add(ICommand command)
        {
            if (commands == null)
            {
                commands = ListPool.Get<ICommand>();
            }

            commands.Add(command);
        }

        public void Dispose()
        {
            if (commands != null)
            {
                ListPool.Release(commands);
                commands = null;
            }
        }
    }
}