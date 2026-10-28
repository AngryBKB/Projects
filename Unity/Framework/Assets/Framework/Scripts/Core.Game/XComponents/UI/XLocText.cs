using UnityEngine;

namespace Framework.Core.Game
{
    public class XLocText : XText
    {
        [SerializeField]
        private string key;

        public string Key
        {
            get { return key; }
            set
            {
                SetKey(value);
            }
        }

        protected override void OnEnable()
        {
            base.OnEnable();
#if UNITY_EDITOR
            if (Application.isPlaying)
            {
                GameApplication.events.Add(LanguageEventType.LanguageChanged, LanguageChanged);
            }
#else
            GameApplication.events.Add(LanguageEventType.LanguageChanged, LanguageChanged);
#endif
            
            UpdateValue();
        }

        private void LanguageChanged(params object[] args)
        {
            UpdateValue();
        }

        protected override void OnDisable()
        {
#if UNITY_EDITOR
            if (Application.isPlaying)
            {
                GameApplication.events.Remove(LanguageEventType.LanguageChanged, LanguageChanged);

            }
#else
            GameApplication.events.Remove(LanguageEventType.LanguageChanged, LanguageChanged);
#endif
            
            base.OnDisable();
        }

        public void SetKey(string newKey)
        {
            if (newKey == key)
            {
                return;
            }

            key = newKey;
            UpdateValue(false);
        }

        private void UpdateValue(bool ignoreEmpty = true)
        {
            if (string.IsNullOrEmpty(key))
            {
                if (ignoreEmpty)
                {
                    return;
                }
                
                text = "";
            }
            else
            {
#if UNITY_EDITOR
                if (Application.isPlaying)
                {
                    text = GameEntry.localization.Get(key);
                }
#else
                text = GameEntry.localization.Get(key);
#endif
            }
        }
    }
}