using UnityEngine;

[DisallowMultipleComponent]
public class Character : MonoBehaviour
{
    [SerializeField]
    private FollowCameraController cameraController;

    [SerializeField]
    private bool overrideInput;

    [SerializeField]
    private Vector3 overrideInputValue;

    private CharacterMovement movement;
    private bool pressedJump;
    private bool releasedJump;
    private Transform model;

    private void Awake()
    {
        movement = GetComponent<CharacterMovement>();
        model = transform.Find("Model");
        movement.onMovementModeChangeEvent += OnMovementModeChangeEvent;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            pressedJump = true;
        }

        if (Input.GetKeyUp(KeyCode.Space))
        {
            releasedJump = true;
        }

        var inputValue = new Vector3(Input.GetAxis("Horizontal"), 0, Input.GetAxis("Vertical"));
        if (overrideInput)
        {
            inputValue = overrideInputValue;
        }

        if (cameraController != null)
        {
            var rotation = cameraController.GetOrbitLateralRotation();
            // var euler = cameraController.transform.eulerAngles;
            // var rotation = Quaternion.Euler(euler.x, euler.y, 0);
            inputValue = rotation * inputValue;
        }
        
        inputValue.y = Input.GetAxis("RiseAndFall");

        movement.SetMovementInput(inputValue);

        if (Input.GetKeyDown(KeyCode.M))
        {
            SwitchScale();
        }
    }

    private void FixedUpdate()
    {
        CheckJumpInput();
    }

    private void CheckJumpInput()
    {
        if (pressedJump)
        {
            movement.DoJump();
            pressedJump = false;
        }
        
        if (releasedJump)
        {
            movement.StopJumping();
            releasedJump = false;
        }
    }

    private void SwitchScale()
    {
        var targetScale = 1f;
        if (Mathf.Approximately(model.localScale.x, 1))
        {
            targetScale = 0.1f;
        }

        model.transform.localScale = new Vector3(targetScale, targetScale, targetScale);
        if (Mathf.Approximately(targetScale, 1))
        {
            movement.SetCapsuleDimensions(0.5f, 2f);
        }
        else
        {
            movement.SetCapsuleDimensions(0.05f, 0.2f);
        }
        
        cameraController.SetFollowScale(targetScale);
    }

    private static void OnMovementModeChangeEvent(MovementMode newMovementMode, MovementMode oldMovementMode)
    {
        //Debug.LogError(nowMovementMode + "   " + oldMovementMode);
    }

    private void OnDestroy()
    {
        movement.onMovementModeChangeEvent -= OnMovementModeChangeEvent;
    }
}