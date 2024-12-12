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
        private readonly List<UnitCmds> receivedUnitCmds = new List<UnitCmds>();
        private readonly List<FrameCmd> historyCmds = new List<FrameCmd>();

        public void Init()
        {
            
        }

        public void FixedUpdate()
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
    }
}