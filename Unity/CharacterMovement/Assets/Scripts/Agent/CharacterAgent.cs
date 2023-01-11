// using UnityEngine;
//
// [DefaultExecutionOrder(-101)]
// [DisallowMultipleComponent]
// public class CharacterAgent : MonoBehaviour
// {
//     [SerializeField]
//     private OverheadCamera overheadCamera;
//
//     [SerializeField]
//     private LayerMask walkableLayer;
//     private CharacterMovement movement;
//     private Gravity gravity;
//
//     private RaycastHit[] hits;
//
//     private void Awake()
//     {
//         movement = GetComponent<CharacterMovement>();
//         gravity = GetComponent<Gravity>();
//         movement.OnMovementModeChangeEvent += OnMovementModeChangeEvent;
//         hits = new RaycastHit[4];
//     }
//
//     private void Update()
//     {
//         if (Input.GetMouseButtonDown(1))
//         {
//             overheadCamera.ScreenPointToWorld(Input.mousePosition, hits, walkableLayer, out var point);
//             
//         }
//     }
//
//     private void FixedUpdate()
//     {
//         if (gravity != null)
//         {
//             var g = gravity.GetGravity(movement.GetPosition());
//             movement.SetGravity(g);
//         }
//     }
//
//     private static void OnMovementModeChangeEvent(MovementMode newMovementMode, MovementMode oldMovementMode)
//     {
//         //Debug.LogError(nowMovementMode + "   " + oldMovementMode);
//     }
//
//     private void OnDestroy()
//     {
//         movement.OnMovementModeChangeEvent -= OnMovementModeChangeEvent;
//     }
// }