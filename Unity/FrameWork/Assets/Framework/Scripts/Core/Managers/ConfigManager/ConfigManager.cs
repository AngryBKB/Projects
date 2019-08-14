using System;
using System.Linq;
using UnityEngine;
using System.Collections.Generic;
using System.Reflection;

public sealed class ConfigManager : Manager<ConfigManager> {
    private readonly Dictionary<Type, ConfigWrap> configWraps = new Dictionary<Type, ConfigWrap>();

    private ConfigManager() {

    }
    
#if UNITY_EDITOR
    private Coroutine coroutineContent;
    private System.Collections.IEnumerator UpdateContent() {
        while (true) {
            System.Text.StringBuilder stringBuilder = new System.Text.StringBuilder();
            stringBuilder.Append("[Config Manager:ConfigWrap] total: " + configWraps.Count + "\n");
            foreach (var wrap in configWraps) {
                stringBuilder.Append("type: " + wrap.Key + "   count: " + wrap.Value.Count + "\n");
            }

            GameManager.Instance.configManagerContent = stringBuilder.ToString().TrimEnd('\n');
            yield return null;
        }
    }
#endif
    
    public override void Init() {
        var asset = ResourcesManager.LoadAsset<TextAsset>("ConfigBytes/ConfigRecorder");
        ParseConfig(asset.bytes);
        ResourcesManager.Unload(asset);
        
#if UNITY_EDITOR
        coroutineContent = GameManager.Instance.AddCoroutine(UpdateContent());
#endif
    }

    private void ParseConfig(byte[] recorder) {
        var buffer = new BinaryBuffer(recorder);

        Assembly assembly = GetType().Assembly;
        while (buffer.CanRead()) {
            string name = buffer.ReadString();
            Type type = assembly.GetType(name);
            if (type != null) {
                if (!configWraps.ContainsKey(type)) {
                    TextAsset textAsset = ResourcesManager.LoadAsset<TextAsset>("ConfigBytes/" + name);
                    var configWrap = new ConfigWrap(type, textAsset.bytes);
                    configWraps.Add(type, configWrap);
                }
                else {
                    Log.Warning($"[Config Manager:ParseConfig] already exist same config({name})");
                }
            }
            else {
                Log.Warning($"[Config Manager:ParseConfig] not find suitable type for config({name})");
            }
        }
    }

    public T GetConfigByID<T>(int id) where T : Config {
        if (configWraps.TryGetValue(typeof(T), out var configWrap)) {
            return configWrap.GetConfigByID(id) as T;
        }
        
        Log.Warning($"[Config Manager:GeConfigByID] not exist config for type:{typeof(T)}, id: {id}");
        return null;
    }

    public T[] GetConfigs<T>() where T : Config {
        if (configWraps.TryGetValue(typeof(T), out var configWrap)) {
            Config[] res = configWrap.GetConfigs();
            return Array.ConvertAll(res, config => config as T);
        }

        Log.Warning($"[Config Manager:GeConfigByID] not exist config for type:{typeof(T)}");
        return null;
    }

    public override void Dispose() {
#if UNITY_EDITOR
        GameManager.Instance.RemoveCoroutine(coroutineContent);
        coroutineContent = null;
#endif
        
        configWraps.Clear();
    }

    private class ConfigWrap {
        private readonly Type type;
        private readonly BinaryBuffer buffer;
        private readonly Dictionary<int, int> idPosMaps = new Dictionary<int, int>();
        private readonly Dictionary<int, Config> configs = new Dictionary<int, Config>();
        
#if UNITY_EDITOR
        public int Count {
            get { return configs.Count; }
        }
#endif

        public ConfigWrap(Type type, byte[] bytes) {
            this.type = type;
            buffer = new BinaryBuffer(bytes);
            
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
                else {
                    Log.Warning($"[Config Wrap:ParseIDPos] already exist same id in {type}! id: {id}");
                }
            }
        }

        public Config GetConfigByID(int id) {
            if (!configs.TryGetValue(id, out var config)) {
                if (!idPosMaps.TryGetValue(id, out var pos)) {
                    Log.Warning($"[Config Wrap:GetConfigByID] not exist config for {id} in {type}");
                    return null;
                }                    
                
                buffer.Position = pos;
                config = Activator.CreateInstance(type, id, buffer) as Config;
                if (config != null) {
                    configs.Add(id, config);
                }
                else {
                    Log.Warning($"[Config Wrap:GetConfigByID]: create config({type}) failed!");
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
                    else {
                        Log.Warning($"[Config Wrap:GetConfigs]: create config({type}) failed!");
                    }
                }
            }
            
            return configs.Values.ToArray();
        }
    }
}
