using UnityEngine;

namespace Framework.Core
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
                if (value == key)
                {
                    return;
                }

                key = value;
                text = GameEntry.localization.Get(key);
            }
        }
        
        protected override void Awake()
        {
            base.Awake();
            if (!string.IsNullOrEmpty(key))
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