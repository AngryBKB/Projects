namespace Examples.Lockstep
{
    [Command(code = CommandCode.Spawn)]
    public class SpawnCommand : ICommand
    {
        public LVector3 position;

        public SpawnCommand(LVector3 position)
        {
            this.position = position;
        }
    }
}