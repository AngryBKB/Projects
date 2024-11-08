using System.Collections.Generic;
using Framework.Pool;

namespace Examples.Lockstep
{
    public class Commands
    {
        public int id;
        public List<ICommand> commands= new List<ICommand>();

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
                commands = ListPool<ICommand>.Get();
            }

            commands.Add(command);
        }

        public void Dispose()
        {
            if (commands != null)
            {
                ListPool<ICommand>.Release(commands);
                commands = null;
            }
        }
    }
}