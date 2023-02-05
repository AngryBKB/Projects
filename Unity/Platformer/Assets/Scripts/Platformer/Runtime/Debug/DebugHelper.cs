using UnityEngine;

namespace Platformer
{
    public static class DebugHelper
    {
        public static void DrawArrow(Vector3 start, Vector3 direction, Color color, float arrowLength, float arrowAngle = 30)
        {
    #if UNITY_EDITOR
            var length = direction.normalized;
            var end = start + length;
            Debug.DrawRay(start, length, color);
    
            var right = Quaternion.LookRotation(direction) * Quaternion.Euler(arrowAngle, 0, 0) * Vector3.back;
            var left = Quaternion.LookRotation(direction) * Quaternion.Euler(-arrowAngle, 0, 0) * Vector3.back;
            var up = Quaternion.LookRotation(direction) * Quaternion.Euler(0, arrowAngle, 0) * Vector3.back;
            var down = Quaternion.LookRotation(direction) * Quaternion.Euler(0, -arrowAngle, 0) * Vector3.back;
            Debug.DrawRay(end, right * arrowLength, color);
            Debug.DrawRay(end, left * arrowLength, color);
            Debug.DrawRay(end, up * arrowLength, color);
            Debug.DrawRay(end, down * arrowLength, color);
    #endif
        }
    }
}
