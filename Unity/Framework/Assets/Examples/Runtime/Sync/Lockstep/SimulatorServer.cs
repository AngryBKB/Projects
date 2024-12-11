using System.Collections.Generic;
using Framework.Core;
using Framework.Logger;
using Framework.Pool;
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
            
            var count = receivedUnitCmds.Count;
            if (count > 0)
            {
                sendCmd.unitCmds = new List<UnitCmds>(count);

                for (var i = 0; i < count; i++)
                {
                    var unitCmd = receivedUnitCmds[i];
                    
                    var newCmd = new UnitCmds();
                    newCmd.id = unitCmd.id;
                    newCmd.commands = new List<CommandJson>(unitCmd.commands);
                    sendCmd.unitCmds.Add(newCmd);

                    ListPool<CommandJson>.Release(unitCmd.commands);
                }
                
                receivedUnitCmds.Clear();
                
                historyCmds.Add(sendCmd);
            }

            LockstepManager.Instance.Step(sendCmd);
        }

        public void OnUnitCmd(int f, UnitCmds cmd)
        {
            var t = frame + 1;
            if (f == t)
            {
                AddUnitCmd(cmd);
            }
            else if (f < t)
            {
                if (t - f <= 3)
                {
                    AddUnitCmd(cmd);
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

        private void AddUnitCmd(UnitCmds cmd)
        {
            var newCmd = new UnitCmds();
            newCmd.id = cmd.id;
            newCmd.commands = ListPool<CommandJson>.Get();
            newCmd.commands.AddRange(cmd.commands);
            receivedUnitCmds.Add(newCmd);
        }
    }
}