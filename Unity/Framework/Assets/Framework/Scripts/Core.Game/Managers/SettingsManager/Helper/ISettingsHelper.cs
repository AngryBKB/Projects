using System;

namespace Framework.Core.Game
{
    public interface ISettingsHelper
    {
        public void SetPath(string path);
        public void Init();
        public void Save();
        public void SetInt(string key, int value);
        public int GetInt(string key, int defaultValue = 0);
        public bool TryGetInt(string key, out int value);
        public void SetFloat(string key, float value);
        public float GetFloat(string key, float defaultValue = 0);
        public bool TryGetFloat(string key, out float value);
        public void SetString(string key, string value);
        public string GetString(string key, string defaultValue = "");
        public bool TryGetString(string key, out string value);
        public void SetObject(string key, object value);
        public object GetObject(string key, Type type, object defaultValue = null);
        public bool TryGetObject(string key, Type type, out object value);
        public bool HasKey(string key);
        public void DeleteKey(string key);
        public void DeleteAll();
        public void Dispose();
        
#if UNITY_EDITOR
        public void ToString(System.Text.StringBuilder builder);
#endif
    }
}