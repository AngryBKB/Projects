using Framework.Gameplay;

namespace Examples
{
    public class MotionActorInfo
    {
        public Movement movement;
        public float motionTime;
        public float motionDistance;

        public void Reset()
        {
            motionTime = 0;
            motionDistance = 0;
        }
    }
}