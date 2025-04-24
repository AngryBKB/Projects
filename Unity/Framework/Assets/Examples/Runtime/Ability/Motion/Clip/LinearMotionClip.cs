using UnityEngine;

namespace Examples
{
    public class LinearMotionClip : MotionClip
    {
        public float speed = 1;
        public float maxDistance = 10;
        public float maxTime = 2;
        public Vector3 direction = Vector3.forward;
        
        public override bool Tick(MotionActorInfo actorInfo, float deltaTime)
        {
            var isComplete = false;
            if (maxTime > 0)
            {
                var leftTime = maxTime - actorInfo.motionTime;
                if (leftTime < deltaTime)
                {
                    deltaTime = leftTime;
                    isComplete = true;
                }
            }
            
            var moveDistance = deltaTime * speed * direction;
            if (maxDistance > 0)
            {
                var leftDistance = maxDistance - actorInfo.motionDistance;
                if (leftDistance * leftDistance < Vector3.SqrMagnitude(moveDistance))
                {
                    moveDistance = direction * leftDistance;
                    isComplete = true;
                }
            }
            
            var movement = actorInfo.movement;
            var position = movement.GetPosition();
            movement.SetPosition(position + moveDistance);

            actorInfo.motionTime += deltaTime;
            actorInfo.motionDistance += Vector3.Magnitude(moveDistance);

            return isComplete;
        }
    }
}