using System;

namespace Examples
{
    public class NetTime
    {
        private static readonly DateTime dt19700101 = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        private DateTime dt = dt19700101;
        
        private float rtt;
        private double time;

        private double desiredTimeOffset;
        private double currentTimeOffset;

        public void Update(float deltaTime)
        {
            time += deltaTime;

            var dif = desiredTimeOffset - currentTimeOffset;
            var difAbs = Math.Abs(dif);
            if (difAbs > 0)
            {
                if (difAbs > 0.2f)
                {
                    time += desiredTimeOffset;
                    desiredTimeOffset = 0;
                    currentTimeOffset = 0;
                }
                else
                {
                    var deltaDif = deltaTime * 0.01f;
                    if (deltaDif >= difAbs)
                    {
                        currentTimeOffset = desiredTimeOffset;
                    }
                    else
                    {
                        currentTimeOffset += deltaDif * Math.Sign(dif);
                    }
                }
            }
        }

        public float ping
        {
            get
            {
                return rtt;
            }
            set
            {
                rtt = value;
            }
        }

        public double clientTime
        {
            get
            {
                return time + currentTimeOffset;
            }
            set
            {
                desiredTimeOffset = value - time;
            }
        }
        
        public double serverTime
        {
            get
            {
                return clientTime + rtt * 0.5f;
            }
        }

        public int timeZone
        {
            get
            {
                return (dt - dt19700101).Hours;
            }
            set
            {
                dt = dt19700101.AddHours(value);
            }
        }

        public DateTime dateTime
        {
            get
            {
                return dt.AddSeconds(time);
            }
        }
        
        public DateTime serverDateTime
        {
            get
            {
                return dt.AddSeconds(serverTime);
            }
        }

        public DateTime GetDateTime(uint seconds)
        {
            return dt.AddSeconds(seconds);
        }
        
        public DateTime GetDateTime(double seconds)
        {
            return dt.AddSeconds(seconds);
        }
    }
}