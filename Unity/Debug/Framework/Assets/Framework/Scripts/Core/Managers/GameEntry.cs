using System.Collections;
using UnityEngine;

namespace Framework.Core
{
    public class GameEntry : MonoBehaviour
    {
        public static PoolManager pool { get; private set; }
        public static ResourceManager resource { get; private set; }
        public static ConfigManager config { get; private set; }
        public static Localization localization { get; private set; }
        public static SoundManager sound { get; private set; }
        public static TimerManager timer { get; private set; }
        public static UIManager ui { get; private set; }
        public static SceneManager scene { get; private set; }

        private void Awake()
        {
            pool = transform.Find("Pool").GetComponent<PoolManager>();
            config = transform.Find("Config").GetComponent<ConfigManager>();
            localization = transform.Find("Localization").GetComponent<Localization>();
            timer = transform.Find("Timer").GetComponent<TimerManager>();
            sound = transform.Find("Sound").GetComponent<SoundManager>();
            ui = transform.Find("UI").GetComponent<UIManager>();
            resource = transform.Find("Resource").GetComponent<ResourceManager>();
            scene = transform.Find("Scene").GetComponent<SceneManager>();
        }

        public IEnumerator Entry()
        {
            gameObject.SetActive(true);
            yield return config.LoadAll();
        }
    }
}