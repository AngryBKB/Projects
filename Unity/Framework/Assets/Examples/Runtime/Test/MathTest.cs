using Framework.Mathematics;
using UnityEngine;

namespace Examples
{
    public class MathTest : MonoBehaviour
    {
        public Transform transform0;
        public Transform transformNormal;
        public Transform transformIn;

        private void OnDrawGizmos()
        {
            var position0 = transform0.position;
            var positionNormal = transformNormal.position;
            var positionIn = transformIn.position;
            
            var normal = (Vector2)(positionNormal - position0);
            var vector2 = (Vector2)(position0 - positionIn);
            var reflect = Maths.Reflect(vector2, normal);

            Gizmos.DrawRay(position0, normal);
            
            Gizmos.color = Color.green;
            Gizmos.DrawRay(positionIn, vector2);
            
            Gizmos.color = Color.red;
            Gizmos.DrawRay(position0, reflect);
        }
    }
}