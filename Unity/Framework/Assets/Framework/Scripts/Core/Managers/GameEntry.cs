using System.Collections;
using UnityEngine;

namespace Framework.Core
{
    public sealed class GameEntry : MonoBehaviour
    {
        public static PoolManager pool { get; private set; }
        public static Assets assets { get; internal set; }
        public static ConfigManager config { get; private set; }
        public static LocalizationManager localization { get; private set; }
        public static SoundManager sound { get; private set; }
        public static TimerManager timer { get; private set; }
        public static UIManager ui { get; private set; }
        public static ProcedureManager procedure { get; private set; }
        public static SettingsManager settings { get; private set; }
        public static FileManager file { get; private set; }
        public static Downloader downloader { get; internal set; }
        public static NetManager net { get; private set; }

        private void Awake()
        {
            Log.Debug("GameEntry Awake");
            pool = transform.Find("Pool").GetComponent<PoolManager>();
            config = transform.Find("Config").GetComponent<ConfigManager>();
            localization = transform.Find("Localization").GetComponent<LocalizationManager>();
            timer = transform.Find("Timer").GetComponent<TimerManager>();
            sound = transform.Find("Sound").GetComponent<SoundManager>();
            ui = transform.Find("UI").GetComponent<UIManager>();
            //assets = transform.Find("Assets").GetComponent<Assets>();
            procedure = transform.Find("Procedure").GetComponent<ProcedureManager>();
            settings = transform.Find("Settings").GetComponent<SettingsManager>();
            file = transform.Find("File").GetComponent<FileManager>();
            net = transform.Find("Net").GetComponent<NetManager>();
        }

        internal IEnumerator Init()
        {
            gameObject.SetActive(true);

            Log.Debug("GameEntry Init");
            yield return config.Init();
            yield return settings.Init();
            yield return sound.Init();
            yield return ui.Init();
            yield return procedure.Init();
            yield return localization.Init();
            yield return net.Init();
        }
    }
}