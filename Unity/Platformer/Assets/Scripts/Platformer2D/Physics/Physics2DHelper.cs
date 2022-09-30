using UnityEngine;

namespace Platformer2D
{
    public static class Physics2DHelper
    {
        public static RaycastHit2D Raycast(Vector2 origin, Vector2 direction, float distance, int layerMask, bool drawDebug = false, bool useHitDistanceDraw = false)
        {
            var hit = Physics2D.Raycast(origin, direction, distance, layerMask);
            if (drawDebug)
            {
                var color = hit ? Color.red : Color.green;
                var dir = useHitDistanceDraw ? direction * hit.distance : direction * distance;
                Debug.DrawRay(origin, dir, color);
            }

            return hit;
        }
    }
}