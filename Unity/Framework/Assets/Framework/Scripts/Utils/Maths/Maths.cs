using System.Runtime.CompilerServices;
using UnityEngine;

namespace Framework.Mathematics
{
    public static class Maths
    {
        public static Vector2 Reflect(Vector2 vector, Vector2 normal)
        {
            normal = Normalize(normal);
            var temp = new Vector2(normal.y, -normal.x);
            var xDir = temp * Vector2.Dot(vector, temp);
            var yDir = normal * Vector2.Dot(-vector, normal);

            return xDir + yDir;
        }

        public static Vector3 Reflect(Vector3 vector, Vector3 normal)
        {
            normal = Vector3.Normalize(normal);
            var xDir = Vector3.ProjectOnPlane(vector, normal);
            var yDir = normal * Vector3.Dot(-vector, normal);

            return xDir + yDir;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector2 Normalize(Vector2 vector2)
        {
            return vector2.normalized;
        }
        
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool IsNotZero(float value)
        {
            const double min = 9.999999747378752E-06;
            return value <= -min || value >= min;
        }
    }
}