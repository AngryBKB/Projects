using UnityEngine;

namespace Platformer
{
    public class GameInstance : MonoBehaviour
    {
        private static GameInstance instance;

        private GameSettings settings;

        private void Awake()
        {
            if (instance == null)
            {
                instance = this;
                InitialGameSettings();
                DontDestroyOnLoad(this);
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void InitialGameSettings()
        {
            settings = new GameSettings();
        }

        public static GameInstance Get()
        {
            return instance;
        }

        public GameSettings GetGameSettings()
        {
            return settings;
        }
    }
}