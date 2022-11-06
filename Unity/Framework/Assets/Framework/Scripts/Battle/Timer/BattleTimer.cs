using UnityEngine;
using Framework.Core;

namespace Framework.Battle
{
    public class BattleTimer
    {
        public float left { get; private set; }
        public float duration { get; private set; }
        public Callback onFinished { get; private set; }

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

        public BattleTimer()
        {
            finished = true;
        }

        public BattleTimer(float duration, Callback onFinished)
        {
            this.duration = duration;
            this.onFinished = onFinished;
            
            left = duration;
            finished = duration <= 0;
        }

        public void SetDuration(float duration)
        {
            this.duration = duration;
        }

        public void SetOnFinish(Callback onFinished)
        {
            this.onFinished = onFinished;
        }

        public void Restart()
        {
            left = duration;
            finished = duration <= 0;
        }

        public void Restart(float duration)
        {
            SetDuration(duration);
            Restart();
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
                onFinished.TryInvoke();
            }
        }

        public void Clear()
        {
            left = 0;
            duration = 0;
            onFinished = null;
            finished = true;
        }
    }
}