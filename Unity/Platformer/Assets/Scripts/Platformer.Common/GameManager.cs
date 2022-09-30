using UnityEngine;

namespace Platformer.Common
{
    public class GameManager : MonoBehaviour
    {
        [Range(0, 10)] public float timeScale = 1;
        
        private static GameManager instance;
        public static GameManager Instance => instance;

        public int frame;
        private void Awake()
        {
            instance = this;
            Time.timeScale = timeScale;
        }

        private void Update()
        {
            frame++;
        }
    }
}