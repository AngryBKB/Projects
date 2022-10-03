using UnityEngine;

namespace Platformer.Common
{
    public class LevelManager : MonoBehaviour
    {
        [Range(0, 10)] public float timeScale = 1;
        [Range(1, 300)] public int frameRate = 120;
        
        private static LevelManager instance;
        public static LevelManager Instance;

        private Collider2D levelBounds;
        public Collider2D LevelBounds => levelBounds;
        
        private void Awake()
        {
            Instance = this;
            Time.timeScale = timeScale;
            Application.targetFrameRate = frameRate;
            levelBounds = GetComponentInChildren<Collider2D>();
        }

        private void OnDestroy()
        {
            Instance = null;
        }
    }
}