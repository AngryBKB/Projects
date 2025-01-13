using UnityEngine;

namespace Examples.StateSync
{
    public class NetworkManager
    {
        [SerializeField]
        private int tickRate = 30;
        
        private NetworkSystemTime networkSystemTime;

        public void Tick(float deltaTime)
        {
            networkSystemTime.Tick(deltaTime);
        }
    }
}