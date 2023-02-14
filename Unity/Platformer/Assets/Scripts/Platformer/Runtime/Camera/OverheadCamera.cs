using UnityEngine;

namespace Platformer
{
    // public class OverheadCamera : PlayerCamera
    // {
    //     private Camera cachedCamera;
    //
    //     private void Start()
    //     {
    //         cachedCamera = GetComponent<Camera>();
    //     }
    //
    //     public bool ScreenPointToWorld(Vector3 screenPoint, RaycastHit[] hits, LayerMask layerMask, out Vector3 point, float maxDistance = 1000)
    //     {
    //         var ray = cachedCamera.ScreenPointToRay(screenPoint);
    //         var num = Physics.RaycastNonAlloc(ray, hits, maxDistance, layerMask.value);
    //         if (num > 0)
    //         {
    //             var hit = new RaycastHit();
    //             for (var i = 0; i < num; i++)
    //             {
    //                 if (hits[i].distance == 0)
    //                 {
    //                     continue;
    //                 }
    //             
    //                 if (hit.distance == 0 || hits[i].distance < hit.distance)
    //                 {
    //                     hit = hits[i];
    //                 }
    //             }
    //
    //             point = hit.point;
    //             return true;
    //         }
    //         
    //         point = Vector3.zero;
    //         return false;
    //     }
    // }
}
