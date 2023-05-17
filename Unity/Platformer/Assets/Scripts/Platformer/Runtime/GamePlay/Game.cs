using UnityEngine;

namespace Platformer
{
    public static class Game
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void OnGameLoad()
        {
            OnGameLoad<GameInstance>();
        }

        private static void OnGameLoad<T>() where T : GameInstance
        {
            var instance = Object.FindObjectOfType<T>();
            if (instance == null)
            {
                var go = new GameObject(nameof(GameInstance));
                instance = go.AddComponent<T>();
            }
            
            instance.OnGameLoad();
        }
    }
}