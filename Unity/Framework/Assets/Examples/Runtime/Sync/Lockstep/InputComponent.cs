using System.Collections.Generic;
using Framework.ECS;
using Framework.Pool;

namespace Examples.Lockstep
{
    public class InputComponent : ComponentBase, IAwakeSystem
    {
        private Unit unit;
        private LVector2 moveInput = LVector2.zero;
        private StateInput sprintInput = StateInput.None;
        private bool spawn = false;
        private LVector3 spawnPosition = LVector3.zero;

        public void Awake()
        {
            unit = (Unit) entity;
            unit.onBeforeTick += OnBeforeTick;
        }

        private void OnBeforeTick()
        {
            SendCommand();
        }
        
        private void SendCommand()
        {
            var lockstepWorld = (LockstepWorld) unit.world;
            if (lockstepWorld.frame < lockstepWorld.serverFrame - 5)
            {
                return;
            }

            var commands = ListPool<CommandJson>.Get();
            Consume(commands);
            if (commands.Count > 0)
            {
                var c_unitCmd = new C_UnitCmd()
                {
                    frame = lockstepWorld.frame + 1,
                    cmds = new UnitCmds()
                    {
                        id = unit.id,
                        commands = commands,
                    }
                };

                lockstepWorld.session.Send(c_unitCmd);
            }

            ListPool<CommandJson>.Release(commands);
        }
        
        public void Move(LVector2 move)
        {
            moveInput.x = LMath.AbsMax(move.x, moveInput.x);
            moveInput.y = LMath.AbsMax(move.y, moveInput.y);
        }

        public void Sprint(StateInput sprint)
        {
            sprintInput = sprint;
        }

        public void Consume(List<CommandJson> commands)
        {
            if (LVector2.SqrMagnitude(moveInput) > 0)
            {
                var moveCommand = new MoveCommand(moveInput);
                commands.Add(moveCommand.ToJson());
                moveInput = LVector2.zero;
            }

            if (sprintInput != StateInput.None)
            {
                var sprintCommand = new SprintCommand(sprintInput);
                commands.Add(sprintCommand.ToJson());
                sprintInput = StateInput.None;
            }

            if (spawn)
            {
                var spawnCommand = new SpawnCommand(spawnPosition);
                commands.Add(spawnCommand.ToJson());
                spawn = false;
            }
        }

        public void Spawn(LVector3 inSpawnPosition)
        {
            spawnPosition = inSpawnPosition;
            spawn = true;
        }

        public void ClearInput()
        {
            moveInput = LVector2.zero;
            sprintInput = StateInput.None;
            spawn = false;
        }
    }

    public enum StateInput
    {
        None,
        Enter,
        Leave,
    }
}