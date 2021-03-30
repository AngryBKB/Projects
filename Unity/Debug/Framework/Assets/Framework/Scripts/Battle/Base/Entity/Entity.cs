using UnityEngine;

namespace Framework.Battle
{
    public class Entity : Object
    {
        private float left;
        private float duration;

        protected void StartIntervalThink(float interval)
        {
            left = interval;
            duration = interval;  
        }

        protected virtual bool OnIntervalThink()
        {
            return false;
        }

        protected override void OnUpdate()
        {
            if (duration <= 0 || left <= 0)
            {
                return;
            }

            left -= Time.deltaTime;
            if (left <= 0)
            {
                if (OnIntervalThink())
                {
                    left = duration;
                }
                else
                {
                    left = 0;
                }
            }
        }
    }
}