using UnityEngine;

namespace Framework.Battle
{
    public class Entity : Object
    {
        private float left;
        private float duration;

        protected void ThinkInterval(float interval)
        {
            left = interval;
            duration = interval;
        }

        protected void StopThink()
        {
            left = 0;
            duration = 0;
        }

        protected virtual bool OnThink()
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
                if (OnThink())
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