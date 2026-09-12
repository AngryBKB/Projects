namespace Framework.Core.Game
{
    internal class TimerTask
    {
        public TimerHandle handle;
        public Callback action;
        public long expireTime;
        public long delay;
        public long rate;

        public TimerWheel timerWheel;
        public int rounds;
        public int slotIndex;

        public void Clear()
        {
            handle = TimerHandle.empty;
            action = null;
            expireTime = 0;
            delay = 0;
            rate = 0;

            timerWheel = null;
            rounds = 0;
            slotIndex = 0;
        }

#if UNITY_EDITOR
        public void ToString(System.Text.StringBuilder builder)
        {
            builder.AppendFormat("name:{0}   handle:{1}   delay:{2}   rate:{3}   expireTime:{4}\n", action.Method.Name, handle, delay / 1000.0, rate / 1000.0, expireTime / 1000.0);
        }
#endif
    }
}
