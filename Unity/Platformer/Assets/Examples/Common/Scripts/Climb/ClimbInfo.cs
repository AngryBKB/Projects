using UnityEngine;

namespace Platformer.Example
{
    public struct ClimbInfo
    {
        public Climbable climbable;
        public ClimbState state;
        public Vector3 startPosition;
        public Vector3 endPosition;
        public Quaternion startRotation;
        public Quaternion endRotation;
        public float overstep;
        public float time;
        public const float totalTime = 0.2f;

        public void Update(Vector3 point)
        {
            climbable.FindClosestPointOnPath(point, out overstep);
        }

        public Quaternion GetRotation()
        {
            return climbable.GetRotation();
        }
    }
}