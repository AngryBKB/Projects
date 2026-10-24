using System;
using System.Collections.Generic;
using System.Globalization;
using Newtonsoft.Json;

namespace Framework.Core.Game
{
    public class FileSettingsHelper : ISettingsHelper
    {
        private string filePath;
        private Dictionary<string, string> settings;// = new Dictionary<string, string>();
        
        public void SetPath(string path)
        {
            filePath = path;
        }

        public void Init()
        {
            if (IOUtility.TryReadAllBytes(filePath, out var bytes))
            {
                using var buffer = BinaryBufferPool.Get(bytes);
                buffer.Read(out int count);
                settings = new Dictionary<string, string>(count);
                for (var i = 0; i < count; i++)
                {
                    buffer.Read(out string k);
                    buffer.Read(out string v);
                    settings.Add(k, v);    
                }
            }
            else
            {
                settings = new Dictionary<string, string>(16);
            }
        }

        public void Save()
        {
            if (settings == null)
            {
                return;
            }
            
            using var buffer = BinaryBufferPool.Get();
            buffer.Write(settings.Count);
            foreach (var setting in settings)
            {
                buffer.Write(setting.Key);
                buffer.Write(setting.Value);
            }

            IOUtility.WriteAllBytes(filePath, buffer);
        }

        public void SetInt(string key, int value)
        {
            settings[key] = value.ToString(CultureInfo.InvariantCulture);
        }

        public int GetInt(string key, int defaultValue = 0)
        {
            if (settings.TryGetValue(key, out var s))
            {
                if (int.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out var value))
                {
                    return value;
                }
            }

            return defaultValue;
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
            settings[key] = value.ToString(CultureInfo.InvariantCulture);
        }

        public float GetFloat(string key, float defaultValue = 0)
        {
            if (settings.TryGetValue(key, out var s))
            {
                if (float.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out var value))
                {
                    return value;
                }
            }

            return defaultValue;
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
            settings[key] = value;
        }

        public string GetString(string key, string defaultValue = "")
        {
            if (settings.TryGetValue(key, out var value))
            {
                return value;
            }

            return defaultValue;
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
            if (value == null)
            {
                throw new NullReferenceException("value is null");
            }

            settings[key] = JsonConvert.SerializeObject(value); //JsonMapper.ToJson(value);
        }

        public object GetObject(string key, Type type, object defaultValue = null)
        {
            if (settings.TryGetValue(key, out var str))
            {
                return JsonConvert.DeserializeObject(str, type); //JsonMapper.ToObject(str, type);
            }

            return defaultValue;
        }
        
        public bool TryGetObject(string key, Type type, out object value)
        {
            if (HasKey(key))
            {
                value = GetObject(key, type);
                return true;
            }

            value = null;
            return false;
        }

        public bool HasKey(string key)
        {
            return settings.ContainsKey(key);
        }

        public void DeleteKey(string key)
        {
            settings.Remove(key);
        }

        public void DeleteAll()
        {
            settings.Clear();
        }

        public void Dispose()
        {
            if (settings != null)
            {
                settings.Clear();
                settings = null;
            }
        }

#if UNITY_EDITOR
        public void ToString(System.Text.StringBuilder builder)
        {
            if (settings != null)
            {
                builder.AppendFormat("filePath:{0}\n", filePath);
                foreach (var setting in settings)
                {
                    builder.AppendFormat("key:{0}   value:{1}\n", setting.Key, setting.Value);
                }
            }
        }
#endif
    }
}