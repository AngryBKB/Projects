namespace Examples.Lockstep
{
    [Command(CommandCode.Spawn)]
    public class SpawnCommand : ICommand
    {
        public LVector3 position;

        public SpawnCommand(LVector3 position)
        {
            this.position = position;
        }
    }
}