using UnityEngine;
using UnityEngine.SceneManagement;

namespace Platformer
{
    [DefaultExecutionOrder(-20)]
    [DisallowMultipleComponent]
    public class GameInstance : MonoBehaviour
    {
        private static GameInstance instance;
        
        private GameSettings settings;
        private LoadingSceneSystem loadingSceneSystem;
        
        public static GameInstance Get()
        {
            return instance;
        }
        
        public virtual void OnGameLoad()
        {
            
        }

        private void Awake()
        {
            if (instance == null)
            {
                instance = this;
                OnInit();

                
                DontDestroyOnLoad(gameObject);
            }
            else if (instance != this)
            {
                Destroy(gameObject);
            }
        }

        protected virtual void OnInit()
        {
            InitialGameSettings();
            InitialLoadingSceneSystem();
        }

        private void InitialGameSettings()
        {
            settings = SaveSystem.Get().LoadSaveGame<GameSettings>(GameSettings.Path);
            if (settings == null)
            {
                settings = SaveSystem.Get().CreateSaveGame<GameSettings>();
            }
        }

        private void InitialLoadingSceneSystem()
        {
            var prefab = Resources.Load<GameObject>(nameof(LoadingSceneSystem));
            if (prefab != null)
            {
                var go = Instantiate(prefab, transform, true);
                loadingSceneSystem = go.GetComponent<LoadingSceneSystem>();
            }
        }
        
        public virtual void LoadScene(string scene)
        {
            SceneManager.LoadScene(scene);
        }

        public virtual void LoadSceneAsync(string scene)
        {
            if (loadingSceneSystem != null)
            {
                loadingSceneSystem.LoadScene(scene);
            }
            else
            {
                SceneManager.LoadSceneAsync(scene);
            }
        }

        public void SaveGameSettings()
        {
            SaveSystem.Get().SaveGameTo(GameSettings.Path, settings);
        }
        
        public GameSettings GetGameSettings()
        {
            return settings;
        }
    }
}