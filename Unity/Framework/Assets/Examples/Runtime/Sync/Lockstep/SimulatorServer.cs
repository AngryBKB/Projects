using System.Collections.Generic;
using Framework.Core;
using Framework.Logger;
using UnityEngine;

namespace Examples.Lockstep
{
    [DefaultExecutionOrder(-1)]
    public class SimulatorServer : MonoSingleton<SimulatorServer>
    {
        private int frame;
        private float deltaTime;
        private float time;
        private readonly List<UnitCmds> receivedUnitCmds = new List<UnitCmds>();
        private readonly List<FrameCmd> historyCmds = new List<FrameCmd>();
        
        [SerializeField]
        private int updateTick = 10;
        
        private void Update()
        {
            time += Time.unscaledDeltaTime;
            while (time >= deltaTime)
            {
                time -= deltaTime;
                Step();
            }
            
            if (Input.GetKeyDown(KeyCode.P))
            {
                Log.Error("UpdateTick:{0}", updateTick);
                for (var i = 0; i < updateTick; i++)
                {
                    Step();
                }
            }
        }

        private void Step()
        {
            frame += 1;
            var sendCmd = new FrameCmd
            {
                frame = frame,
            };
            
            if (receivedUnitCmds.Count > 0)
            {
                sendCmd.unitCmds = new List<UnitCmds>(receivedUnitCmds);
                historyCmds.Add(sendCmd);
                receivedUnitCmds.Clear();
            }

            LockstepManager.Instance.Step(sendCmd);
        }

        public void OnUnitCmd(int f, UnitCmds cmd)
        {
            var t = frame + 1;
            if (f == t)
            {
                receivedUnitCmds.Add(cmd);
            }
            else if (f < t)
            {
                if (t - f <= 3)
                {
                    receivedUnitCmds.Add(cmd);
                    Log.Error("correct cmd: {0}, {1}", f, t);
                }
                else
                {
                    Log.Error("ignore cmd: {0}, {1}", f, t);
                }
            }
            else
            {
                Log.Error("ignore cmd: {0}, {1}", f, t);
            }
        }

        public void SetDeltaTime(float dt)
        {
            deltaTime = dt;
        }
    }
}