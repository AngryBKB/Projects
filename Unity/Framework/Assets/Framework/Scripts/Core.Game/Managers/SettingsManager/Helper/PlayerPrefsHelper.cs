using System;
using UnityEngine;

namespace Framework.Core.Game
{
    public class PlayerPrefsHelper : ISettingsHelper
    {
        private string filePath;

        public void SetPath(string path)
        {
            filePath = path;
        }

        public void Init()
        {
            
        }

        public void Save()
        {
            PlayerPrefs.Save();
        }

        public void SetInt(string key, int value)
        {
            PlayerPrefs.SetInt(key, value);
        }

        public int GetInt(string key, int defaultValue = 0)
        {
            return PlayerPrefs.GetInt(key, defaultValue);
        }

        public bool TryGetInt(string key, out int value)
        {
            if (HasKey(key))
            {
                value = GetInt(key);
                return true;
            }

            value = 0;
            return false;
        }

        public void SetFloat(string key, float value)
        {
            PlayerPrefs.SetFloat(key, value);
        }

        public float GetFloat(string key, float defaultValue = 0)
        {
            return PlayerPrefs.GetFloat(key, defaultValue);
        }
        
        public bool TryGetFloat(string key, out float value)
        {
            if (HasKey(key))
            {
                value = GetFloat(key);
                return true;
            }

            value = 0;
            return false;
        }

        public void SetString(string key, string value)
        {
            PlayerPrefs.SetString(key, value);
        }

        public string GetString(string key, string defaultValue = "")
        {
            return PlayerPrefs.GetString(key, defaultValue);
        }
        
        public bool TryGetString(string key, out string value)
        {
            if (HasKey(key))
            {
                value = GetString(key);
                return true;
            }

            value = null;
            return false;
        }

        public void SetObject(string key, object value)
        {
            throw new NotSupportedException("SetObject() is not supported.");
        }

        public object GetObject(string key, Type type, object defaultValue = null)
        {
            throw new NotSupportedException("GetObject() is not supported.");
        }

        public bool TryGetObject(string key, Type type, out object value)
        {
            throw new NotSupportedException("TryGetObject() is not supported.");
        }
        
        public bool HasKey(string key)
        {
            return PlayerPrefs.HasKey(key);
        }

        public void DeleteKey(string key)
        {
            PlayerPrefs.DeleteKey(key);
        }

        public void DeleteAll()
        {
            PlayerPrefs.DeleteAll();
        }

        public void Dispose()
        {
            
        }

#if UNITY_EDITOR
        public void ToString(System.Text.StringBuilder builder)
        {
            
        }
#endif
    }
}