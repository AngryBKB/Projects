namespace Framework.Core
{
    internal struct TimerInfo
    {
        public int id { get; }

        public float delay { get; }

        public float rate { get; }

        public bool timeScale { get; }

        public float startTime { get; }

        public Callback action { get; }

        public float nextTime { get; private set; }

        public TimerInfo(Callback action, float startTime, float delay, float rate, bool timeScale)
        {
            this.action = action;
            this.startTime = startTime;
            this.delay = delay;
            this.rate = rate;
            this.timeScale = timeScale;

            id = action.GetHashCode();
            nextTime = this.startTime + delay;
        }

        public (bool, bool) TryAction(float nowTime, float nowUnscaledTime)
        {
            var actioned = false;
            var time = timeScale ? nowTime : nowUnscaledTime;
            if (time >= nextTime)
            {
                action.TryInvoke();
                actioned = true;
                nextTime += rate;
#if UNITY_EDITOR
                if (rate > 0 && time > nextTime)
                {
                    nextTime = time + rate;
                }
#endif
            }

            return (nextTime > time, actioned);
        }

        public override int GetHashCode()
        {
            return id;
        }

#if UNITY_EDITOR
        public override string ToString()
        {
            return $"name:{action.Method.Name}   id:{id}   delay:{delay}   rate:{rate}   timeScale:{timeScale}   startTime:{startTime}   nextTime:{nextTime}";
        }
#endif
    }
}