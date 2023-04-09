using UnityEngine;

namespace Platformer
{
    public class GameState : MonoBehaviour
    {
        private float time;

        private void Update()
        {
            time += Time.deltaTime;
        }
        
        public float GetTime()
        {
            return time;
        }
    }
}