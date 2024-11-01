namespace Examples.Lockstep
{
    public class MoveCommand : CommandBase
    {
        public override int type
        {
            get
            {
                return (int) CommandType.Move;
            }
        }

        public LVector2 move { get; set; }

        public MoveCommand(int id, LVector2 move) : base(id)
        {
            this.move = move;
        }
    }
}