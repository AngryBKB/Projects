using System.Collections.Generic;
using Framework.ECS;

namespace Examples.Lockstep
{
    public class InputComponent : ComponentBase, IAwakeSystem
    {
        private Unit unit;
        private LVector2 moveInput = LVector2.zero;
        private StateInput sprintInput = StateInput.None;

        public void Awake()
        {
            unit = (Unit) entity;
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

        public void Consume(List<CommandJson> commandJsons)
        {
            if (LVector2.SqrMagnitude(moveInput) > 0)
            {
                var moveCommand = new MoveCommand(unit.id, moveInput);
                commandJsons.Add(moveCommand.ToJson());
            }

            if (sprintInput != StateInput.None)
            {
                var sprintCommand = new SprintCommand(unit.id, sprintInput);
                commandJsons.Add(sprintCommand.ToJson());
            }
            
            ClearAllInput();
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