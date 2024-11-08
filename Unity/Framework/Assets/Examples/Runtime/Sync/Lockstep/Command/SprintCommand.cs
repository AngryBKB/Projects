namespace Examples.Lockstep
{
    [Command(CommandCode.Sprint)]
    public class SprintCommand : ICommand
    {
        public StateInput stateInput
        {
            get;
            set;
        }
        
        public SprintCommand(StateInput stateInput)
        {
            this.stateInput = stateInput;
        }
    }
}