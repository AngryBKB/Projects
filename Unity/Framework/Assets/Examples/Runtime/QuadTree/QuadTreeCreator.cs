using UnityEngine;

namespace Examples
{
    public class QuadTreeCreator : MonoBehaviour
    {
        public Vector2 size = Vector2.zero;

        public void OnDrawGizmos()
        {
            var bounds = new Bounds2D(transform.position, size);
            DebugHelper.DrawBounds(bounds);
        }
    }
}