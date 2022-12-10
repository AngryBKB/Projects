using System.Collections;
using UnityEngine;

namespace Framework.Core
{
    public class GameEntry : MonoBehaviour
    {
        public static PoolManager pool { get; private set; }
        public static Assets assets { get; private set; }
        public static ConfigManager config { get; private set; }
        public static LocalizationManager localization { get; private set; }
        public static SoundManager sound { get; private set; }
        public static TimerManager timer { get; private set; }
        public static UIManager ui { get; private set; }
        public static ProcedureManager procedure { get; private set; }
        public static SettingsManager settings { get; private set; }
        public static FileManager file { get; private set; }
        public static Downloader downloader { get; private set; }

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
        }

        internal virtual IEnumerator Entry()
        {
            Log.Debug("GameEntry Entry");
            //gameObject.SetActive(true);
            yield return config.Entry();
            yield return settings.Entry();
            yield return sound.Entry();
            yield return ui.Entry();
            yield return localization.Entry();
        }

        internal static void SetAssets(Assets inAssets)
        {
            assets = inAssets;
        }

        internal static void SetDownloader(Downloader inDownloader)
        {
            downloader = inDownloader;
        }
    }
}