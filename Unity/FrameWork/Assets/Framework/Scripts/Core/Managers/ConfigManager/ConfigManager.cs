using System;
using System.Linq;
using UnityEngine;
using System.Collections.Generic;

public sealed class ConfigManager : Manager<ConfigManager> {
    private BinaryBuffer buffer;
    private readonly Dictionary<string, int> namePosMaps = new Dictionary<string, int>();
    private readonly Dictionary<Type, ConfigWrap> configWraps = new Dictionary<Type, ConfigWrap>();

    private ConfigManager() {
        
    }

    public override void Init(Callback callback, params object[] args) {
        ResourcesManager.Load<TextAsset>(args[0] as string, obj => {
            ParseConfig(((TextAsset) obj).bytes);
            ResourcesManager.Instance.Unload(obj);
            callback?.Invoke();
        });
    }

    private void ParseConfig(byte[] bytes) {
        buffer = new BinaryBuffer(bytes);

        int count = buffer.ReadInt();
        for (int i = 0; i < count; i++) {
            int currPos = buffer.ReadInt();
            int nextPos = buffer.ReadInt();
            string name = buffer.ReadString();
            if (!namePosMaps.ContainsKey(name)) {
                namePosMaps.Add(name, currPos);
            }

            buffer.Position = nextPos;
        }
    }

    public T GetConfigByID<T>(int id) where T : Config {
        Type type = typeof(T);
        if (!configWraps.TryGetValue(type, out var configWrap)) {
            string name = type.FullName;
            if (string.IsNullOrEmpty(name)
                || !namePosMaps.TryGetValue(name, out var pos)) {
                return null;
            }

            buffer.Position = pos;
            configWrap = new ConfigWrap(buffer, type);
            configWraps.Add(type, configWrap);
        }
        
        return configWrap.GetConfigByID(id) as T;
    }

    public T[] GetConfigs<T>() where T : Config {
        Type type = typeof(T);
        if (!configWraps.TryGetValue(type, out var configWrap)) {
            string name = type.FullName;
            if (string.IsNullOrEmpty(name)
                || !namePosMaps.TryGetValue(name, out var pos)) {
                return null;
            }

            buffer.Position = pos;
            configWrap = new ConfigWrap(buffer, type);
            configWraps.Add(type, configWrap);
        }
        
        Config[] res = configWrap.GetConfigs();
        return Array.ConvertAll(res, config => config as T);
    }

    public void UnloadConfig<T>() where T : Config {
        Type type = typeof(T);
        string name = type.FullName;
        if (name != null) {
            configWraps.Remove(type);
            namePosMaps.Remove(name);
        }
    }

    public override void Dispose() {
        foreach (var configWrap in configWraps.Values) {
            configWrap.Dispose();
        }
        
        namePosMaps.Clear();
        configWraps.Clear();
        buffer = null;
        
        base.Dispose();
    }

    private class ConfigWrap {
        private readonly Type type;
        private readonly BinaryBuffer buffer;
        private readonly Dictionary<int, int> idPosMaps = new Dictionary<int, int>();
        private readonly Dictionary<int, Config> configs = new Dictionary<int, Config>();

        public ConfigWrap(BinaryBuffer buffer, Type type) {
            this.type = type;
            this.buffer = buffer;
            
            ParseIDPos();
        }

        private void ParseIDPos() {
            int count = buffer.ReadInt();
            for (int i = 0; i < count; i++) {
                int id = buffer.ReadInt();
                int pos = buffer.ReadInt();
                if (!idPosMaps.ContainsKey(id)) {
                    idPosMaps.Add(id, pos);
                }
            }
        }

        public Config GetConfigByID(int id) {
            if (!configs.TryGetValue(id, out var config)) {
                if (!idPosMaps.TryGetValue(id, out var pos)) {
                    return null;
                }                    
                
                buffer.Position = pos;
                config = Activator.CreateInstance(type, id, buffer) as Config;
                if (config != null) {
                    configs.Add(id, config);
                }
            }

            return config;
        }

        public Config[] GetConfigs() {
            foreach (var idPos in idPosMaps) {
                if (!configs.ContainsKey(idPos.Key)) {
                    buffer.Position = idPos.Value;
                    if (Activator.CreateInstance(type, idPos.Key, buffer) is Config config) {
                        configs.Add(idPos.Key, config);
                    }
                }
            }
            
            return configs.Values.ToArray();
        }

        public void Dispose() {
            idPosMaps.Clear();
            configs.Clear();
        }
    }
}
