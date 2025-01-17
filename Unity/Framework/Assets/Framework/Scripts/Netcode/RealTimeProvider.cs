using UnityEngine;

namespace Framework.Netcode
{
    public class RealTimeProvider : IRealTimeProvider
    {
        public float realTimeSinceStartup
        {
            get
            {
                return Time.realtimeSinceStartup;
            }
        }

        public float unscaledTime
        {
            get
            {
                return Time.unscaledTime;
            }
        }

        public float unscaledDeltaTime
        {
            get
            {
                return Time.unscaledDeltaTime;
            }
        }

        public float deltaTime
        {
            get
            {
                return Time.deltaTime;
            }
        }
    }
}