using System.Collections.Generic;
using Framework.EntityComponent;

namespace Examples.StateSync
{
    public class StateSyncUnit : Unit
    {
        private readonly List<UnitCommand> executedCommands = new List<UnitCommand>();
        private readonly List<AckCommand> ackCommands = new List<AckCommand>();
        private int commandSequence;
        public UnitCommand lastCommand { get; private set; }
        public UnitCommand localCommand { get; private set; }

        public StateSyncUnit(UnitData data, Entity p) : base(data.id, data.name, p)
        {
            
        }

        protected override void OnTick()
        {
            if (isLocalPlayer)
            {
                VerifyCommands(world.deltaTime);
                ExecuteLocalCommand(world.deltaTime);
            }
        }

        private void VerifyCommands(LFloat deltaTime)
        {
            for (var i = 0; i < ackCommands.Count; i++)
            {
                var command = ackCommands[i];
                for (var j = 0; j < executedCommands.Count; j++)
                {
                    var cmd = executedCommands[j];
                    if (cmd.sequence == command.sequence)
                    {
                        if (command.position != cmd.positionAfterExecute)
                        {
                            transform.position = command.position;
                            for (var k = j + 1; k < executedCommands.Count; k++)
                            {
                                executedCommands[k].Execute(this, deltaTime);
                            }
                        }

                        executedCommands.RemoveRange(0, j + 1);
                        break;
                    }
                }
            }
            
            ackCommands.Clear();
        }

        private void ExecuteLocalCommand(LFloat deltaTime)
        {
            if (localCommand == null || !localCommand.canExecute)
            {
                return;
            }

            localCommand.Prepare();
            localCommand.Execute(this, deltaTime);
            executedCommands.Add(localCommand);

            var c_unitCommand = new C_UnitCommand
            {
                command = localCommand.GetReqCommand()
            };
            
            Player.current.session.Send(c_unitCommand);
            
            lastCommand = localCommand;
            localCommand = null;
        }

        public void OnAckCommand(List<AckCommand> commands)
        {
            ackCommands.AddRange(commands);
        }
        
        public void OnUnitState(UnitState state)
        {
            transform.position = state.pos;
            if (onStateSync != null)
            {
                onStateSync.Invoke();
            }
        }

        private void CreateLocalCommand()
        {
            if (localCommand == null)
            {
                localCommand = new UnitCommand
                {
                    sequence = commandSequence
                };
                
                commandSequence += 1;
            }
        }
        
        public void SetLocalCommandMove(LVector2 move)
        {
            CreateLocalCommand();
            
            localCommand.move.x = LMath.AbsMax(move.x, localCommand.move.x);
            localCommand.move.y = LMath.AbsMax(move.y, localCommand.move.y);
        }

        public void SetLocalCommandSprint(bool sprint)
        {
            CreateLocalCommand();
            localCommand.sprint |= sprint;
        }
    }

    public class UnitCommand
    {
        public int sequence;
        public LVector2 move = LVector2.zero;
        public bool sprint;

        //public LVector3 positionBeforeExecute;
        public LVector3 positionAfterExecute;

        public bool canExecute
        {
            get
            {
                return move != LVector2.zero;
            }
        }

        public void Prepare()
        {
            move = LVector2.ClampMagnitude(move, LFloat.one);
        }
        
        public void Execute(Unit unit, LFloat deltaTime)
        {
            var transform = unit.transform;
            //positionBeforeExecute = transform.position;

            var speed = sprint ? unit.config.sprintSpeed : unit.config.moveSpeed;
            transform.MovePosition(transform.position + new LVector3(move.x, 0, move.y) * (speed * deltaTime));
            positionAfterExecute = transform.position;
        }

        public ReqCommand GetReqCommand()
        {
            var cmd = new ReqCommand()
            {
                sequence = sequence,
                move = move,
                sprint = sprint,
            };

            return cmd;
        }
    }
}