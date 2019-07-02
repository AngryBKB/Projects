using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ConfigManager {
    public static readonly ConfigManager Instance = new ConfigManager();
    
    private BinaryBuffer buffer;
    private readonly Dictionary<string, int> namePosMaps = new Dictionary<string, int>();
    private readonly Dictionary<Type, ConfigWrap> configWraps = new Dictionary<Type, ConfigWrap>();

    public void ParseConfig() {
        TextAsset textAsset = Resources.Load<TextAsset>("ConfigBytes/Config"); 
        buffer = new BinaryBuffer(textAsset.bytes);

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

    public T GetConfigByID<T>(int id) where T : IConfig {
        Type type = typeof(T);
        ConfigWrap configWrap;
        if (!configWraps.TryGetValue(type, out configWrap)) {
            string name = type.FullName;
            if (string.IsNullOrEmpty(name)) {
                return null;
            }

            int pos;
            if (!namePosMaps.TryGetValue(name, out pos)) {
                return null;
            }

            buffer.Position = pos;
            configWrap = new ConfigWrap(buffer, type);
            configWraps.Add(type, configWrap);
        }
        
        return configWrap.GetConfigByID(id) as T;
    }

    public T[] GetConfigs<T>() where T : IConfig {
        Type type = typeof(T);
        ConfigWrap configWrap;
        if (!configWraps.TryGetValue(type, out configWrap)) {
            string name = type.FullName;
            if (string.IsNullOrEmpty(name)) {
                return null;
            }
            
            int pos;
            if (!namePosMaps.TryGetValue(name, out pos)) {
                return null;
            }
            
            buffer.Position = pos;
            configWrap = new ConfigWrap(buffer, type);
            configWraps.Add(type, configWrap);
        }
        
        IConfig[] res = configWrap.GetConfigs();
        return Array.ConvertAll(res, config => config as T);
    }

    public void Dispose() {
        foreach (var configWrap in configWraps.Values) {
            configWrap.Dispose();
        }
        
        namePosMaps.Clear();
        configWraps.Clear();
        buffer = null;
    }

    private class ConfigWrap {
        private readonly Type type;
        private readonly BinaryBuffer buffer;
        private readonly Dictionary<int, int> idPosMaps = new Dictionary<int, int>();
        private readonly Dictionary<int, IConfig> configs = new Dictionary<int, IConfig>();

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

        public IConfig GetConfigByID(int id) {
            IConfig config;
            if (!configs.TryGetValue(id, out config)) {
                int pos;
                if (!idPosMaps.TryGetValue(id, out pos)) {
                    return null;
                }                    
                
                buffer.Position = pos;
                config = Activator.CreateInstance(type, id, buffer) as IConfig;
                if (config != null) {
                    configs.Add(id, config);
                }
            }

            return config;
        }

        public IConfig[] GetConfigs() {
            foreach (var idPos in idPosMaps) {
                if (!configs.ContainsKey(idPos.Key)) {
                    buffer.Position = idPos.Value;
                    IConfig config = Activator.CreateInstance(type, idPos.Key, buffer) as IConfig;
                    if (config != null) {
                        configs.Add(idPos.Key, config);
                    }
                }
            }
            
            return configs.Values.OrderBy(config => config.ID).ToArray();
        }

        public void Dispose() {
            idPosMaps.Clear();
            configs.Clear();
        }
    }
}
