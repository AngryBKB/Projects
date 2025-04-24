using UnityEngine;

namespace Examples
{
    public abstract class MotionClip : ScriptableObject
    {
        public abstract bool Tick(MotionActorInfo actorInfo, float deltaTime);
    }
}