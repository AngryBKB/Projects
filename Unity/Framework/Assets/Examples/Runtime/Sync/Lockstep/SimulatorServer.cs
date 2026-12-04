using System.Collections.Generic;
using Framework.Core;
using Framework.Logger;
using Framework.Pool;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Examples.Lockstep
{
    [DefaultExecutionOrder(-1)]
    public class SimulatorServer : MonoSingleton<SimulatorServer>
    {
        private int frame;
        private float deltaTime;
        private float time;
        private int inputDelay = 0;
        private Dictionary<int, List<UnitCmds>> receivedUnitCmds = new Dictionary<int, List<UnitCmds>>(16);
        private readonly List<FrameCmd> historyCmds = new List<FrameCmd>();
        
        [SerializeField]
        private int updateTick = 10;
        
        private void Update()
        {
            if (deltaTime <= 0)
            {
                return;
            }
            
            time += Time.unscaledDeltaTime;
            while (time >= deltaTime)
            {
                time -= deltaTime;
                Step();
            }
            
            if (ExampleInput.KeyPressed(Key.P))
            {
                Log.ErrorFormat("UpdateTick:{0}", updateTick);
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

            var inputFrame = GetInputFrame();
            if (receivedUnitCmds.TryGetValue(inputFrame, out var list))
            {
                sendCmd.unitCmds = new List<UnitCmds>(list);
                historyCmds.Add(sendCmd);
                
                receivedUnitCmds.Remove(inputFrame);
                ListPool.Release(list);
            }

            LockstepManager.Instance.Step(sendCmd);
        }

        public void OnUnitCmd(int f, UnitCmds cmd)
        {
            var inputFrame = GetInputFrame();
            if (f <= inputFrame)
            {
                Log.WarningFormat("ignore cmd:{0}", f);
                return;
            }
            
            if (!receivedUnitCmds.TryGetValue(f, out var list))
            {
                list = ListPool.Get<UnitCmds>();
                receivedUnitCmds.Add(f, list);
            }

            list.Add(cmd);
        }

        private int GetInputFrame()
        {
            return frame - inputDelay;
        }
        
        public void SetDeltaTime(float dt)
        {
            deltaTime = dt;
        }
    }
}