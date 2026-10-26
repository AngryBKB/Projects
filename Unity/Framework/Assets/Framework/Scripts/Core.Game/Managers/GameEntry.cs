using System.Collections;
using Framework.Logger;
using UnityEngine;

namespace Framework.Core.Game
{
    public class GameEntry : MonoBehaviour
    {
        public static PoolManager pool { get; private set; }
        public static ConfigManager config { get; private set; }
        public static LocalizationManager localization { get; private set; }
        public static SoundManager sound { get; private set; }
        public static TimerManager timer { get; private set; }
        public static UIManager ui { get; private set; }
        public static ProcedureManager procedure { get; private set; }
        public static SettingsManager settings { get; private set; }
        public static FileManager file { get; private set; }
        public static NetManager net { get; private set; }
        public static SDKManager sdk { get; private set; }

        private bool shutdown;
        private bool disposed;

        private void Awake()
        {
            Log.Debug("GameEntry Awake");
            pool = transform.Find("Pool").GetComponent<PoolManager>();
            config = transform.Find("Config").GetComponent<ConfigManager>();
            localization = transform.Find("Localization").GetComponent<LocalizationManager>();
            timer = transform.Find("Timer").GetComponent<TimerManager>();
            sound = transform.Find("Sound").GetComponent<SoundManager>();
            ui = transform.Find("UI").GetComponent<UIManager>();
            procedure = transform.Find("Procedure").GetComponent<ProcedureManager>();
            settings = transform.Find("Settings").GetComponent<SettingsManager>();
            file = transform.Find("File").GetComponent<FileManager>();
            net = transform.Find("Net").GetComponent<NetManager>();
            var sdkTransform = transform.Find("SDK");
            if (sdkTransform != null)
            {
                sdk = sdkTransform.GetComponent<SDKManager>();
            }
            
            GameApplication.onBeforeQuit += Release;
        }

        protected virtual IEnumerator Start()
        {
            Log.Debug("GameEntry Init");
            yield return timer.Init();
            yield return config.Init();
            yield return settings.Init();
            yield return sound.Init();
            yield return ui.Init();
            yield return procedure.Init();
            yield return localization.Init();
            yield return net.Init();
            if (sdk != null)
            {
                yield return sdk.Init();
            }
        }

        private void OnDestroy()
        {
            GameApplication.onBeforeQuit -= Release;
            Release();
        }

        private void Release()
        {
            ShutdownManagers();
            DisposeManagers();

            pool = null;
            config = null;
            localization = null;
            timer = null;
            sound = null;
            ui = null;
            procedure = null;
            settings = null;
            file = null;
            net = null;
            sdk = null;
        }

        private void ShutdownManagers()
        {
            if (shutdown)
            {
                return;
            }

            shutdown = true;
            Shutdown(timer);
            Shutdown(sdk);
            Shutdown(localization);
            Shutdown(procedure);
            Shutdown(ui);
            Shutdown(sound);
            Shutdown(settings);
            Shutdown(config);
            Shutdown(file);
            Shutdown(pool);
            Shutdown(net);
        }

        private void DisposeManagers()
        {
            if (disposed)
            {
                return;
            }

            disposed = true;
            Dispose(timer);
            Dispose(sdk);
            Dispose(localization);
            Dispose(procedure);
            Dispose(ui);
            Dispose(sound);
            Dispose(settings);
            Dispose(config);
            Dispose(file);
            Dispose(pool);
            Dispose(net);
        }

        private static void Shutdown(Manager manager)
        {
            if (manager != null)
            {
                manager.Shutdown();
            }
        }

        private static void Dispose(Manager manager)
        {
            if (manager != null)
            {
                manager.Dispose();
            }
        }
    }
}