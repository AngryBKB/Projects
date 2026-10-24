using System;
using System.Collections;
using UnityEngine;

namespace Framework.Core.Game
{
    public sealed class SettingsManager : Manager
    {
        [SerializeField]
        private SettingsType settingsType;

        [SerializeField]
        private bool autoSave;

        [SerializeField]
        private string settingsFilePath = "{UnityEngine.Application.persistentDataPath}/Settings/FrameworkSettings.dat";
        
        private string filePath;
        private ISettingsHelper settings;

        private void Awake()
        {
            filePath = StringEvaluator.Evaluate(settingsFilePath);
            switch (settingsType)
            {
                case SettingsType.File:
                    settings = new FileSettingsHelper();
                    break;
                case SettingsType.PlayerPrefs:
                    settings = new PlayerPrefsHelper();
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
            
            settings.SetPath(filePath);
        }

        public override IEnumerator Init()
        {
            settings.Init();
            yield break;
        }

        private void Save()
        {
            settings.Save();
        }
        
        public void SetInt(string key, int value)
        {
            settings.SetInt(key, value);
            if (autoSave)
            {
                settings.Save();
            }
        }

        public int GetInt(string key, int defaultValue = 0)
        {
            return settings.GetInt(key, defaultValue);
        }

        public bool TryGetInt(string key, out int value)
        {
            return settings.TryGetInt(key, out value);
        }

        public void SetFloat(string key, float value)
        {
            settings.SetFloat(key, value);
            if (autoSave)
            {
                settings.Save();
            }
        }

        public float GetFloat(string key, float defaultValue = 0)
        {
            return settings.GetFloat(key, defaultValue);
        }
        
        public bool TryGetFloat(string key, out float value)
        {
            return settings.TryGetFloat(key, out value);
        }

        public void SetString(string key, string value)
        {
            settings.SetString(key, value);
            if (autoSave)
            {
                settings.Save();
            }
        }

        public string GetString(string key, string defaultValue = "")
        {
            return settings.GetString(key, defaultValue);
        }

        public bool TryGetString(string key, out string value)
        {
            return settings.TryGetString(key, out value);
        }
        
        public void SetObject(string key, object value)
        {
            settings.SetObject(key, value);
            if (autoSave)
            {
                settings.Save();
            }
        }

        public object GetObject(string key, Type type, object defaultValue = null)
        {
            return settings.GetObject(key, type, defaultValue);
        }
        
        public bool TryGetObject(string key, Type type, out object value)
        {
            return settings.TryGetObject(key, type, out value);
        }
        
        public bool HasKey(string key)
        {
            return settings.HasKey(key);
        }

        public void DeleteKey(string key)
        {
            settings.DeleteKey(key);
            if (autoSave)
            {
                settings.Save();
            }
        }

        public void DeleteAll()
        {
            settings.DeleteAll();
            if (autoSave)
            {
                settings.Save();
            }
        }

        protected override void OnDispose()
        {
            if (settings != null)
            {
                settings.Save();
                settings.Dispose();
            }
        }

#if UNITY_EDITOR
        public override void ToString(System.Text.StringBuilder builder)
        {
            if (settings != null)
            {
                settings.ToString(builder);
            }
        }
#endif
    }
}