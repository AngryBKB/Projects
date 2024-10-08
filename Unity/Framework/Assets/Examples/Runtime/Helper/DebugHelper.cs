using UnityEngine;

namespace Examples
{
    public static class DebugHelper
    {
        public static void DrawBounds(Bounds2D bounds)
        {
            var point2 = bounds.Min;
            var point4 = bounds.Max;
            var point1 = new Vector2(point2.x, point4.y);
            var point3 = new Vector2(point4.x, point2.y);
            
            Gizmos.DrawLine(point1, point2);
            Gizmos.DrawLine(point2, point3);
            Gizmos.DrawLine(point3, point4);
            Gizmos.DrawLine(point4, point1);
        }
    }
}