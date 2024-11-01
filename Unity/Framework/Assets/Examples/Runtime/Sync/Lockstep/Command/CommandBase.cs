using System;

namespace Examples.Lockstep
{
    [Serializable]
    public abstract class CommandBase : ICommand
    {
        public int id
        {
            get;
            set;
        }

        public virtual int type
        {
            get;
        }

        public CommandBase(int id)
        {
            this.id = id;
        }
    }
}