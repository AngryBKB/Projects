using System.Collections;
using System.Collections.Generic;
using Framework.Logger;
using UnityEngine;

namespace Framework.Core.Game
{
    public class GameEntry : MonoBehaviour
    {
        public static PoolManager pool
        {
            get
            {
                return Get<PoolManager>(nameof(PoolManager));
            }
        }

        public static ConfigManager config
        {
            get
            {
                return Get<ConfigManager>(nameof(ConfigManager));
            }
        }

        public static LocalizationManager localization
        {
            get
            {
                return Get<LocalizationManager>(nameof(LocalizationManager));
            }
        }

        public static SoundManager sound
        {
            get
            {
                return Get<SoundManager>(nameof(SoundManager));
            }
        }

        public static TimerManager timer
        {
            get
            {
                return Get<TimerManager>(nameof(TimerManager));
            }
        }
        public static UIManager ui
        {
            get
            {
                return Get<UIManager>(nameof(UIManager));
            }
        }

        public static ProcedureManager procedure
        {
            get
            {
                return Get<ProcedureManager>(nameof(ProcedureManager));
            }
        }

        public static SettingsManager settings
        {
            get
            {
                return Get<SettingsManager>(nameof(SettingsManager));
            }
        }
        public static FileManager file
        {
            get
            {
                return Get<FileManager>(nameof(FileManager));
            }
        }

        public static NetManager net
        {
            get
            {
                return Get<NetManager>(nameof(NetManager));
            }
        }

        public static SDKManager sdk
        {
            get
            {
                return Get<SDKManager>(nameof(SDKManager));
            }
        }

        private static readonly Dictionary<string, Manager> managers = new Dictionary<string, Manager>();

        private void Awake()
        {
            Log.Debug("GameEntry Awake");
            GameApplication.quitAction.Add(Release);
            CreateManagers();
        }
        
        private void CreateManagers()
        {
            var ms = transform.GetComponentsInChildren<Manager>();
            foreach (var manager in ms)
            {
                managers[manager.GetType().Name] = manager;
            }
        }

        public static T Get<T>() where T : Manager
        {
            return Get<T>(typeof(T).Name);
        }

        public static T Get<T>(string name) where T : Manager
        {
            if (managers.TryGetValue(name, out var manager))
            {
                return (T) manager;
            }
            
            return null;
        }

        protected virtual IEnumerator Start()
        {
            Log.Debug("GameEntry Init");
            foreach (var manager in managers.Values)
            {
                yield return manager.OnInit();
            }

            foreach (var manager in managers.Values)
            {
                yield return manager.OnStart();
            }
        }

        private void OnDestroy()
        {
            GameApplication.quitAction.Remove(Release);
            Release();
        }

        private void Release()
        {
            foreach (var manager in managers.Values)
            {
                manager.OnShutdown();
            }
            
            foreach (var manager in managers.Values)
            {
                manager.OnDispose();
            }

            managers.Clear();
        }
    }
}