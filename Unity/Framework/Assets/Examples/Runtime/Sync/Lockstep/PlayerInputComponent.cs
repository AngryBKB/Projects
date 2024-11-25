using Framework.Core;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Examples.Lockstep
{
    public class PlayerInputComponent : MonoBehaviour
    {
        private InputComponent inputComponent;
        private Joystick joystick;

        private void Start()
        {
            var unitView = GetComponent<UnitView>();
            inputComponent = unitView.unit.GetComponent<InputComponent>();

            if (GameEntry.ui.GetUI((int) UIType.Lockstep, out var ui))
            {
                var lockstepUI = (LockstepUI) ui;
                joystick = lockstepUI.joystick;
            }
        }

        public void Update()
        {
            if (inputComponent == null)
            {
                return;
            }
            
            var move = new LVector2(0, 0);
            if (joystick != null)
            {
                var input = joystick.GetInput();
                move = new LVector2(input.x, input.y);
            }
            
            if (Input.GetKey(KeyCode.A))
            {
                move.x -= 1;
            }
            
            if (Input.GetKey(KeyCode.D))
            {
                move.x += 1;
            }
            
            if (Input.GetKey(KeyCode.W))
            {
                move.y += 1;
            }
            
            if (Input.GetKey(KeyCode.S))
            {
                move.y -= 1;
            }
            
            inputComponent.Move(move);

            if (Input.GetKeyDown(KeyCode.LeftShift))
            {
                inputComponent.Sprint(StateInput.Enter);
            }
            
            if (Input.GetKeyUp(KeyCode.LeftShift))
            {
                inputComponent.Sprint(StateInput.Leave);
            }

            if (Input.GetKeyDown(KeyCode.Space))
            {
                var x = Random.Range(-20000, 20000);
                var y = Random.Range(-20000, 20000);
                inputComponent.Spawn(new LVector3(new LFloat(x), 0, new LFloat(y)));
            }
        }
    }
}