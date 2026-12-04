using System;
using System.Collections;
using System.Collections.Generic;
using Framework.Logger;

namespace Framework.Core.Game
{
    public class GameContext : IDisposable
    {
        public static GameContext current { get; private set; }

        private readonly Dictionary<string, Manager> managers = new Dictionary<string, Manager>();

        public static PoolManager pool
        {
            get { return current.GetManager<PoolManager>(nameof(PoolManager)); }
        }

        public static ConfigManager config
        {
            get { return current.GetManager<ConfigManager>(nameof(ConfigManager)); }
        }

        public static LocalizationManager localization
        {
            get { return current.GetManager<LocalizationManager>(nameof(LocalizationManager)); }
        }

        public static SoundManager sound
        {
            get
            {
                return current.GetManager<SoundManager>(nameof(SoundManager));
            }
        }

        public static TimerManager timer
        {
            get
            {
                return current.GetManager<TimerManager>(nameof(TimerManager));
            }
        }
        public static UIManager ui
        {
            get
            {
                return current.GetManager<UIManager>(nameof(UIManager));
            }
        }

        public static ProcedureManager procedure
        {
            get
            {
                return current.GetManager<ProcedureManager>(nameof(ProcedureManager));
            }
        }

        public static SettingsManager settings
        {
            get
            {
                return current.GetManager<SettingsManager>(nameof(SettingsManager));
            }
        }
        public static FileManager file
        {
            get
            {
                return current.GetManager<FileManager>(nameof(FileManager));
            }
        }

        public static NetManager net
        {
            get
            {
                return current.GetManager<NetManager>(nameof(NetManager));
            }
        }

        public static SDKManager sdk
        {
            get
            {
                return current.GetManager<SDKManager>(nameof(SDKManager));
            }
        }
        
        public static void SetCurrent(GameContext context)
        {
            if (current != null)
            {
                current.Dispose();
            }
            
            current = context;
        }
        
        public static void ResetCurrent()
        {
            if (current != null)
            {
                current.Dispose();
                current = null;
            }
        }

        public static GameContext CreateContext()
        {
            return new GameContext();
        }

        public void CreateManagers(Manager[] ms)
        {
            Log.Debug("GameContext CreateManagers");

            foreach (var manager in ms)
            {
                var key = manager.GetType().Name;
                if (managers.ContainsKey(key))
                {
                    Log.WarningFormat("[GameContext.CreateManagers] manager {0} already exists", key);
                    continue;
                }
                
                managers[key] = manager;
            }
        }
        
        public virtual IEnumerator InitManagers()
        {
            Log.Debug("GameContext InitManagers");
            
            foreach (var manager in managers.Values)
            {
                yield return manager.OnInit();
            }

            foreach (var manager in managers.Values)
            {
                yield return manager.OnStart();
            }
        }

        public T GetManager<T>(string name) where T : Manager
        {
            if (managers.TryGetValue(name, out var manager))
            {
                return (T) manager;
            }
            
            return null;
        }
        
        private void ReleaseManagers()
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
        
        public void Dispose()
        {
            ReleaseManagers();
        }
    }
}