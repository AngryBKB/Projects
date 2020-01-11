using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Framework.Core {
    public sealed class ConfigManager : Manager<ConfigManager> {
        private readonly Dictionary<string, BinaryBuffer> configBuffers = new Dictionary<string, BinaryBuffer>();
        private readonly Dictionary<Type, ConfigWrap> configWraps = new Dictionary<Type, ConfigWrap>();

        private ConfigManager() {

        }
    
#if UNITY_EDITOR
        private Coroutine coroutineContent;
        private System.Collections.IEnumerator UpdateContent() {
            while (true) {
                System.Text.StringBuilder stringBuilder = new System.Text.StringBuilder();
            
                stringBuilder.Append("[Config Manager:Configs] total: " + configBuffers.Count + "\n");
                foreach (var namePos in configBuffers) {
                    stringBuilder.Append("name: " + namePos.Key + "   pos: " + namePos.Value.count + "\n");
                }

                stringBuilder.Append("-------------------------------------------------\n");
                stringBuilder.Append("[Config Manager:ConfigWraps] total: " + configWraps.Count + "\n");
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

        private void ParseConfig(byte[] recorderBytes) {
            var recorderBuffer = new BinaryBuffer(recorderBytes);
            while (recorderBuffer.CanRead()) {
                string name = recorderBuffer.ReadString();
                if (!configBuffers.ContainsKey(name)) {
                    var asset = ResourcesManager.LoadAsset<TextAsset>("ConfigBytes/" + name);
                    var buffer = new BinaryBuffer(asset.bytes);
                    configBuffers.Add(name, buffer);

                    ResourcesManager.Unload(asset);
                }
                else {
                    Log.Warning($"[Config Manager:ParseConfig] already exist same config({name})");
                }
            }
        }

        public T GetConfigByID<T>(int id) where T : Config {
            Type type = typeof(T);
            if (!configWraps.TryGetValue(type, out var configWrap)) {
                string name = type.FullName;
                if (name == null || !configBuffers.TryGetValue(name, out var buffer)) {
                    Log.Warning($"[Config Manager:GeConfigByID] not exist config for {name}");
                    return null;
                }
            
                configWrap = PoolManager.Instance.GetClass<ConfigWrap>(type, buffer);
                configWraps.Add(type, configWrap);
            }
        
            return configWrap.GetConfigByID(id) as T;
        }

        public T[] GetConfigs<T>() where T : Config {
            Type type = typeof(T);
            if (!configWraps.TryGetValue(type, out var configWrap)) {
                string name = type.Name;
                if (!configBuffers.TryGetValue(name, out var buffer)) {
                    Log.Warning($"[Config Manager:GetConfigs] not exist config for {name}");
                    return null;
                }
            
                configWrap = PoolManager.Instance.GetClass<ConfigWrap>(type, buffer);
                configWraps.Add(type, configWrap);
            }
        
            Config[] res = configWrap.GetConfigs();
            return Array.ConvertAll(res, config => config as T);
        }

        public void UnloadConfig<T>() where T : Config {
            Type type = typeof(T);
            if (configWraps.TryGetValue(type, out var configWrap)) {
                configWraps.Remove(type);
                PoolManager.Instance.ReleaseClass(configWrap);
            }
        }

        public override void Dispose() {
#if UNITY_EDITOR
            GameManager.Instance.RemoveCoroutine(coroutineContent);
            coroutineContent = null;
#endif
            PoolManager.Instance.ReleaseAllClass<ConfigWrap>();
            configBuffers.Clear();
            configWraps.Clear();
        }

        private class ConfigWrap : ReusableClass {
            private Type type;
            private BinaryBuffer buffer;
            private readonly Dictionary<int, int> idPosMaps = new Dictionary<int, int>();
            private readonly Dictionary<int, Config> configs = new Dictionary<int, Config>();
        
#if UNITY_EDITOR
            public int Count {
                get { return configs.Count; }
            }
#endif

            private ConfigWrap() {

            }

            protected override void OnSpawn(params object[] args) {
                type = (Type) args[0];
                buffer = (BinaryBuffer) args[1];
            
                ParseIDPos();
            }

            protected override void OnUnspawn() {
                buffer.Position = 0;
            
                type = null;
                buffer = null;
                idPosMaps.Clear();
                configs.Clear();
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
                        Log.Warning($"[Config Wrap:ParseIDPos] already exist same config({id}) in {type}");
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
}
