using System;
using Framework.Netcode;

namespace Examples
{
    public class NetTime
    {
        private  MovingAverage rttMovingAverage = new MovingAverage(15, NetworkTimeSystem.DefaultPingValue);

        private double timeSec;
        private double serverTimeSec;
        private TimeSpan timeZone = TimeSpan.Zero;
        
        private double timeOffset;
        
        public float ping
        {
            get
            {
                return rttMovingAverage.value;
            }
        }
        
        public double time
        {
            get
            {
                return serverTimeSec;
            }
        }

        public DateTimeOffset dateTime
        {
            get
            {
                return GetDateTimeOffset(serverTimeSec);
            }
        }
        
        public void SyncTime(double serverTime)
        {
            timeOffset = serverTime - timeSec;
        }
        
        public void SetTimeZone(TimeSpan span)
        {
            timeZone = span;
        }

        public void AddRtt(float rtt)
        {
            rttMovingAverage.AddValue(rtt);
        }
        
        public void SetTimeZoneFromTicks(long ticks)
        {
            timeZone = TimeSpan.FromTicks(ticks);
        }
        
        public void Update(float deltaTime)
        {
            timeSec += deltaTime;

            var offsetAbs = Math.Abs(timeOffset);
            if (offsetAbs > 0)
            {
                if (offsetAbs > 0.2f)
                {
                    AdvanceOffset(timeOffset);
                }
                else
                {
                    var deltaDif = deltaTime * 0.1f;
                    if (deltaDif >= offsetAbs)
                    {
                        AdvanceOffset(timeOffset);
                    }
                    else
                    {
                        var deltaOffset = deltaDif * Math.Sign(timeOffset);
                        AdvanceOffset(deltaOffset);
                    }
                }
            }

            serverTimeSec = timeSec + rttMovingAverage.value * 0.5f;
        }

        private void AdvanceOffset(double offset)
        {
            timeSec += offset;
            timeOffset -= offset;
        }

        public DateTimeOffset GetDateTimeOffset(uint seconds)
        {
            return GetDateTimeOffset((double)seconds);
        }
        
        public DateTimeOffset GetLocalDateTimeOffset(uint seconds)
        {
            return GetLocalDateTimeOffset((double)seconds);
        }
        
        public DateTimeOffset GetDateTimeOffset(double seconds)
        {
            var dateTimeOffset = DateTimeOffset.UnixEpoch.AddSeconds(seconds).ToOffset(timeZone);
            return dateTimeOffset;
        }
        
        public static DateTimeOffset GetLocalDateTimeOffset(double seconds)
        {
            return DateTimeOffset.UnixEpoch.AddSeconds(seconds).ToLocalTime();
        }
        
#if UNITY_EDITOR
        public void ToString(System.Text.StringBuilder builder)
        {
            builder.AppendFormat("date{0}: time:{1}\n", dateTime, time);
            builder.AppendFormat("timeSec:{0}\n", timeSec);
            builder.AppendFormat("timeOffset:{0}\n", timeOffset);
            builder.AppendFormat("ping:{0}\n", rttMovingAverage.value);

            builder.AppendFormat("timeZone:{0}\n", timeZone.ToString());

        }
#endif
    }
}