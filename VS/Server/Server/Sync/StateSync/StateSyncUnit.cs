using Framework.EntityComponent;
using System.Collections.Generic;

namespace Examples.StateSync
{
    public class StateSyncUnit : Unit
    {
        public TransformComponent transform { get; private set; }
        public UnitConfig config { get; private set; }

        private readonly List<ReqCommand> reqCommands = new List<ReqCommand>();
        private readonly List<AckCommand> ackCommands = new List<AckCommand>();
        private UnitState lastState;
        private UnitState currState;

        public StateSyncUnit(Player player, Entity p) : base(player, p)
        {
            config = new UnitConfig();
            transform = AddComponent<TransformComponent>();
        }
    
        public void OnUnitCommand(ReqCommand command)
        {
            reqCommands.Add(command);
        }

        public void Tick(LFloat deltaTime)
        {
            var count = reqCommands.Count;
            if (count > 0)
            {
                for (var i = 0; i < count; i++)
                {
                    var reqCmd = reqCommands[i];
                    var speed = reqCmd.sprint ? config.sprintSpeed : config.moveSpeed;
                    transform.MovePosition(transform.position + new LVector3(reqCmd.move.x, 0, reqCmd.move.y) * (speed * deltaTime));

                    var ackCmd = new AckCommand
                    {
                        sequence = reqCmd.sequence,
                        position = transform.position
                    };

                    ackCommands.Add(ackCmd);
                }
            
                reqCommands.Clear();
                
                var s_unitCommand = new S_UnitCommand
                {
                    commands = ackCommands
                };
                
                player.session.Send(s_unitCommand);
                ackCommands.Clear();
            }
        }

        public UnitState GetCurrState()
        {
            return currState;
        }

        public bool CalcCurrState(out UnitState state)
        {
            lastState = currState;
            currState = new UnitState
            {
                id = player.userID,
                pos = transform.position
            };

            state = currState;
            return currState.pos != lastState.pos;
        }
    }
}