namespace Examples.Lockstep
{
    [Command(code = CommandCode.Move)]
    public class MoveCommand : ICommand
    {
        public LVector2 move { get; set; }

        public MoveCommand(LVector2 move)
        {
            this.move = move;
        }
    }
}