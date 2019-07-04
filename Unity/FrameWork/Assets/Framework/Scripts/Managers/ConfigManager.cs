using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ConfigManager : ManagerBase<ConfigManager> {
    private BinaryBuffer buffer;
    private readonly Dictionary<string, int> namePosMaps = new Dictionary<string, int>();
    private readonly Dictionary<Type, ConfigWrap> configWraps = new Dictionary<Type, ConfigWrap>();

    private ConfigManager() {
        
    }

    public override void Init(Action callback, params object[] args) {
        base.Init(callback, args);

        ParseConfig(args[0].ToString(), callback);
    }

    private void ParseConfig(string path, Action callback) {
        ResourcesManager.Load<TextAsset>(path, asset => {
            buffer = new BinaryBuffer(asset.bytes);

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
        
            callback?.Invoke();
        });
    }

    public T GetConfigByID<T>(int id) where T : IConfig {
        Type type = typeof(T);
        if (!configWraps.TryGetValue(type, out var configWrap)) {
            string name = type.FullName;
            if (string.IsNullOrEmpty(name)) {
                return null;
            }

            if (!namePosMaps.TryGetValue(name, out var pos)) {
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
        if (!configWraps.TryGetValue(type, out var configWrap)) {
            string name = type.FullName;
            if (string.IsNullOrEmpty(name)) {
                return null;
            }

            if (!namePosMaps.TryGetValue(name, out var pos)) {
                return null;
            }
            
            buffer.Position = pos;
            configWrap = new ConfigWrap(buffer, type);
            configWraps.Add(type, configWrap);
        }
        
        IConfig[] res = configWrap.GetConfigs();
        return Array.ConvertAll(res, config => config as T);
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
            if (!configs.TryGetValue(id, out var config)) {
                if (!idPosMaps.TryGetValue(id, out var pos)) {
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
                    if (Activator.CreateInstance(type, idPos.Key, buffer) is IConfig config) {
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
