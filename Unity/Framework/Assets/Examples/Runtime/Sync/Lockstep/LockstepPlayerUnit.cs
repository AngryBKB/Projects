using Framework.Pool;

namespace Examples.Lockstep
{
    public class LockstepPlayerUnit : LockstepUnit
    {
        public LockstepPlayerUnit(GamePlayerData data, LockstepWorld p) : base(data.id, data.name, p)
        {
        }

        protected override void OnBeforeTick()
        {
            SendCmd();
        }
        
        private void SendCmd()
        {
            var lockstepWorld = (LockstepWorld) world;
            if (lockstepWorld.frame < lockstepWorld.serverFrame - 5)
            {
                return;
            }
            
            var inputComponent = GetComponent<InputComponent>();
            var commandJsons = ListPool<CommandJson>.Get();
            inputComponent.Consume(commandJsons);
            if (commandJsons.Count > 0)
            {
                var c_unitCmd = new C_UnitCmd()
                {
                    frame = lockstepWorld.frame + 1,
                    cmds = new UnitCmds()
                    {
                        commands = commandJsons
                    }
                };

                world.session.Send(c_unitCmd);
            }

            ListPool<CommandJson>.Release(commandJsons);
        }
    }
}