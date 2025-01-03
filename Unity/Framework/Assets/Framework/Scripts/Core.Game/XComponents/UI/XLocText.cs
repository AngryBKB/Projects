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
        
        protected override void Awake()
        {
            base.Awake();
            UpdateValue();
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