using UnityEngine;

namespace Platformer2D
{
    public static class Physics2DHelper
    {
        public static RaycastHit2D Raycast(Vector2 origin, Vector2 direction, float distance, int layerMask, bool drawDebug = false)
        {
            var hit = Physics2D.Raycast(origin, direction, distance, layerMask);
            if (drawDebug)
            {
                var color = hit ? Color.red : Color.green;
                Debug.DrawRay(origin, direction * distance, color);
            }

            return hit;
        }
    }
}