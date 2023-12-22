using System;

namespace Examples
{
    public class NetTime
    {
        private static readonly DateTime dt19700101 = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        private DateTime dt = dt19700101;
        
        public float ping;
        public double time;
        
        public void SetClientNow(double now)
        {
            time = now;
        }

        public void Update(float deltaTime)
        {
            time += deltaTime;
        }
        
        public double serverTime
        {
            get
            {
                return time + ping * 0.5f;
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
    }
}