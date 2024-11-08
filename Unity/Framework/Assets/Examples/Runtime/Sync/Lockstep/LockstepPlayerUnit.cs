using Framework.Pool;

namespace Examples.Lockstep
{
    public class LockstepPlayerUnit : LockstepUnit
    {
        private readonly InputComponent inputComponent;
        
        public LockstepPlayerUnit(int id, string name, LockstepWorld p) : base(id, name, p)
        {
            inputComponent = AddComponent<InputComponent>();
        }

        protected override void OnBeforeTick()
        {
            SendCommand();
        }
        
        private void SendCommand()
        {
            var lockstepWorld = (LockstepWorld) world;
            if (lockstepWorld.frame < lockstepWorld.serverFrame - 5)
            {
                return;
            }

            var commands = ListPool<CommandJson>.Get();
            inputComponent.Consume(commands);
            if (commands.Count > 0)
            {
                var c_unitCmd = new C_UnitCmd()
                {
                    frame = lockstepWorld.frame + 1,
                    cmds = new UnitCmds()
                    {
                        id = id,
                        commands = commands,
                    }
                };

                world.session.Send(c_unitCmd);
            }

            ListPool<CommandJson>.Release(commands);
        }
    }
}