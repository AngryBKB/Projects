using System.Collections.Generic;
using Framework.Logger;
using Framework.Pool;
using UnityEngine;
using UnityEngine.InputSystem;
using Random = UnityEngine.Random;
using Framework.Core.Game;
using Framework.Core.Extension;

namespace Examples.Lockstep
{
    public class PlayerInputComponent : MonoBehaviour
    {
        private Unit unit;
        private Joystick joystick;

        private LVector2 moveInput = LVector2.zero;
        private StateInput sprintInput = StateInput.None;
        private bool spawn;
        private LVector3 spawnPosition = LVector3.zero;

        private readonly C_UnitCmd c_unitCmd = new C_UnitCmd() {cmds = new UnitCmds() {commands = new List<CommandJson>(10)}};

        private void Awake()
        {
            var unitView = GetComponent<UnitView>();
            unit = unitView.unit;
            c_unitCmd.cmds.id = unit.id;

            if (GameContext.ui.GetUI(UIType.Lockstep, out var ui))
            {
                var lockstepUI = (LockstepUI) ui;
                joystick = lockstepUI.joystick;
            }
        }

        private void OnEnable()
        {
            unit.onStep += OnStep;
        }

        private void OnDisable()
        {
            unit.onStep -= OnStep;
        }

        public void Update()
        {
            var move = new LVector2(0, 0);
            if (joystick != null)
            {
                var input = joystick.GetInput();
                move = new LVector2(input.x, input.y);
            }
            
            if (ExampleInput.KeyHeld(Key.A))
            {
                move.x -= 1;
            }
            
            if (ExampleInput.KeyHeld(Key.D))
            {
                move.x += 1;
            }
            
            if (ExampleInput.KeyHeld(Key.W))
            {
                move.y += 1;
            }
            
            if (ExampleInput.KeyHeld(Key.S))
            {
                move.y -= 1;
            }
            
            Move(move);

            if (ExampleInput.KeyPressed(Key.LeftShift))
            {
                Sprint(StateInput.Enter);
            }
            
            if (ExampleInput.KeyReleased(Key.LeftShift))
            {
                Sprint(StateInput.Leave);
            }

            if (ExampleInput.KeyPressed(Key.Space))
            {
                var x = Random.Range(-20000, 20000);
                var y = Random.Range(-20000, 20000);
                Spawn(new LVector3(new LFloat(x), 0, new LFloat(y)));
            }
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
        
        public void Spawn(LVector3 inSpawnPosition)
        {
            spawnPosition = inSpawnPosition;
            spawn = true;
        }
        
        private void OnStep()
        {
            SendCommand();
        }
        
        private void SendCommand()
        {
            if (LockstepManager.Instance.isInChasingFrame)
            {
                return;
            }

            var commands = ListPool.Get<CommandJson>();
            Consume(commands);
            if (commands.Count > 0)
            {
                var lockstepWorld = (LockstepWorld) unit.world;
                c_unitCmd.frame = lockstepWorld.serverFrame + 1;
                c_unitCmd.cmds.commands.AddRange(commands);

                LockstepManager.Instance.Send(c_unitCmd);
                
                Log.WarningFormat("sendCommand:{0}", c_unitCmd.frame);
                c_unitCmd.cmds.commands.Clear();
            }

            ListPool.Release(commands);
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
    }
    
    public enum StateInput
    {
        None,
        Enter,
        Leave,
    }
}