using UnityEngine;

namespace Platformer.Example
{
    public struct PathPipingInfo
    {
        public PathPiping pathPiping;
        public int index;
        public PathPoint point;
        private float length;
        private float totalLength;
        private float speed;

        public void Init()
        {
            pathPiping.GetPathSystem().Evaluate(index, 1, out totalLength);
        }

        public void Update(float distance) 
        {
            var pathSystem = pathPiping.GetPathSystem();
            
            length += distance;
            var t = length / totalLength;
            if (t > 1)
            {
                length -= totalLength;
                index += 1;
                
                if (!pathPiping.IsReacheEnd(index))
                {
                    index %= pathSystem.GetCount();
                }
                
                pathSystem.Evaluate(index, 1, out totalLength);
                
                t = length / totalLength;
            }

            pathSystem.Evaluate(index, t, out point, Space.World);
        }
    }
}