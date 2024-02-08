namespace Examples.Lockstep
{
    public class LockstepUnit : Unit
    {
        private UnitCmd remoteCmd;
        private UnitCmd localCmd;
        
        public LockstepUnit(UnitData data, Room room) : base(data, room)
        {
            remoteCmd = default;
            localCmd = default;

            transform.position = new LVector3(new LFloat(room.random.Next(-20000, 20000)), 0, new LFloat(room.random.Next(-20000, 20000)));
        }

        public override void Tick(LFloat deltaTime)
        {
            var move = remoteCmd.move;
            var speed = remoteCmd.sprint ? config.sprintSpeed : config.moveSpeed;
            transform.Move(new LVector3(move.x, 0, move.y) * (deltaTime * speed));

            base.Tick(deltaTime);

            remoteCmd = default;
        }

        public void HandleRemoteCmd(UnitCmd cmd)
        {
            remoteCmd = cmd;
        }

        public void SendCmd(int frame)
        {
            if (localCmd.move != LVector2.zero)
            {
                localCmd.move = LVector2.ClampMagnitude(localCmd.move, LFloat.one);
                var c_unitCmd = new C_UnitCmd()
                {
                    frame = frame,
                    cmd = localCmd
                };

                Player.current.session.Send(c_unitCmd);
                localCmd = default;
            }
        }
        
        public void SetLocalCommandMove(LVector2 move)
        {
            localCmd.move.x = LMath.AbsMax(move.x, localCmd.move.x);
            localCmd.move.y = LMath.AbsMax(move.y, localCmd.move.y);
        }

        public void SetLocalCommandSprint(bool sprint)
        {
            localCmd.sprint |= sprint;
        }
    }
}