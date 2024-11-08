using System.Collections.Generic;
using Framework.ECS;

namespace Examples.Lockstep
{
    public class InputComponent : ComponentBase, IAwakeSystem
    {
        private LVector2 moveInput = LVector2.zero;
        private StateInput sprintInput = StateInput.None;
        private bool spawn = false;
        private LVector3 spawnPosition = LVector3.zero;

        public void Awake()
        {
            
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
            }

            if (sprintInput != StateInput.None)
            {
                var sprintCommand = new SprintCommand(sprintInput);
                commands.Add(sprintCommand.ToJson());
            }

            if (spawn)
            {
                var spawnCommand = new SpawnCommand(spawnPosition);
                commands.Add(spawnCommand.ToJson());
                spawn = false;
            }
            
            ClearAllInput();
        }

        public void Spawn(LVector3 inSpawnPosition)
        {
            spawnPosition = inSpawnPosition;
            spawn = true;
        }

        public void ClearAllInput()
        {
            moveInput = LVector2.zero;
            sprintInput = StateInput.None;
        }
    }

    public enum StateInput
    {
        None,
        Enter,
        Leave,
    }
}