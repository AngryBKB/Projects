namespace Framework.Core.Game
{
    internal struct TimerInfo
    {
        public int id { get; }

        public float delay { get; }

        public float rate { get; }

        public float startTime { get; }

        public Callback action { get; }

        public float nextTime { get; private set; }

        public TimerInfo(Callback action, float startTime, float delay, float rate)
        {
            this.action = action;
            this.startTime = startTime;
            this.delay = delay;
            this.rate = rate;

            id = action.GetHashCode();
            nextTime = this.startTime + delay;
        }

        public (bool, bool) TryAction(float time)
        {
            var actioned = false;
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
        public void ToString(System.Text.StringBuilder builder)
        {
            builder.AppendFormat("name:{0}   id:{1}   delay:{2}   rate:{3}   startTime:{4}   nextTime:{5}\n", action.Method.Name, id, delay, rate, startTime, nextTime);
        }
#endif
    }
}