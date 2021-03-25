using UnityEngine;

namespace Framework.Battle
{
    public class BattleTimer
    {
        public float left;
        public float duration;
        public Callback onFinished;

        public bool finished { get; private set; }

        public float left01
        {
            get
            {
                if (duration <= 0)
                {
                    return 0;
                }
                
                return left / duration;
            }
        }

        public BattleTimer(float duration, Callback onFinished)
        {
            this.duration = duration;
            this.onFinished = onFinished;

            finished = duration <= 0;
            left = duration;
        }

        public void Restart(float? dur = null)
        {
            finished = false;
            if (dur != null)
            {
                duration = dur.Value;
            }
            
            left = duration;
        }

        public void OnUpdate()
        {
            if (finished)
            {
                return;
            }
            
            if (left > 0)
            {
                var delta = Time.deltaTime;
                left -= delta;
            }
            else
            {
                left = 0;
                finished = true;
                onFinished.SInvoke();
            }
        }

        public void Clear()
        {
            finished = true;
            left = 0;
            duration = 0;
            onFinished = null;
        }
    }
}