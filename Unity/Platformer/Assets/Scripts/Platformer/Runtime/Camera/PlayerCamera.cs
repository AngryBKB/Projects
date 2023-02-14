// using UnityEngine;
// using Cinemachine;
//
// namespace Platformer
// {
//     [RequireComponent(typeof(CinemachineVirtualCamera))]
//     public class PlayerCamera : MonoBehaviour
//     {
//         protected CinemachineVirtualCamera virtualCamera;
//         protected PlayerController playerController;
//     
//         protected virtual void Awake()
//         {
//             virtualCamera = GetComponent<CinemachineVirtualCamera>();
//         }
//     
//         public void SetPlayerController(PlayerController inPlayerController)
//         {
//             playerController = inPlayerController;
//         }
//     
//         public void SetFollow(Transform follow)
//         {
//             virtualCamera.Follow = follow;
//         }
//     
//         public void SetLookAt(Transform lookAt)
//         {
//             virtualCamera.LookAt = lookAt;
//         }
//     
//         public void SetFollowAndLookAt(Transform tran)
//         {
//             virtualCamera.Follow = tran;
//             virtualCamera.LookAt = tran;
//         }
//     
//         public void SetRotation(Quaternion rotation)
//         {
//             transform.rotation = rotation;
//         }
//     }
// }
