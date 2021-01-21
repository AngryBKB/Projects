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

        public override void Start() {
            var asset = ResourceManager.Instance.LoadAsset<TextAsset>("ConfigBytes/ConfigRecorder");
            ParseConfig(asset.bytes);
            ResourceManager.Instance.UnloadAsset(asset);
        }

        private void ParseConfig(byte[] recorderBytes) {
            var recorderBuffer = new BinaryBuffer(recorderBytes);
            while (recorderBuffer.CanRead()) {
                string name = recorderBuffer.ReadString();
                if (!configBuffers.ContainsKey(name)) {
                    var asset = ResourceManager.Instance.LoadAsset<TextAsset>("ConfigBytes/" + name);
                    var buffer = new BinaryBuffer(asset.bytes);
                    configBuffers.Add(name, buffer);

                    ResourceManager.Instance.UnloadAsset(asset);
                }
                else {
                    Log.Warning($"[Config Manager:ParseConfig] already exist same config({name})");
                }
            }
        }

        public T GetConfigByID<T>(int id) where T : Config {
            Type type = typeof(T);
            if (!configWraps.TryGetValue(type, out var configWrap)) {
                if (!configBuffers.TryGetValue(type.Name, out var buffer)) {
                    Log.Warning($"[Config Manager:GeConfigByID] not exist config for {type.Name}");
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
                if (!configBuffers.TryGetValue(type.Name, out var buffer)) {
                    Log.Warning($"[Config Manager:GetConfigs] not exist config for {type.Name}");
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
            PoolManager.Instance.ReleaseAllClass<ConfigWrap>();
            configBuffers.Clear();
            configWraps.Clear();
            
            base.Dispose();
        }

#if UNITY_EDITOR
        public override string ToString() {
            System.Text.StringBuilder stringBuilder = new System.Text.StringBuilder();
            stringBuilder.AppendLine($"[Config Manager:Configs] total: {configBuffers.Count}");
            foreach (var namePos in configBuffers) {
                stringBuilder.AppendLine($"name: {namePos.Key}   pos: {namePos.Value.count}");
            }

            stringBuilder.AppendLine("-------------------------------------------------");
            stringBuilder.AppendLine($"[Config Manager:ConfigWraps] total: {configWraps.Count}");
            foreach (var wrap in configWraps) {
                stringBuilder.AppendLine($"type: {wrap.Key}   count: {wrap.Value.Count}");
            }

            return stringBuilder.ToString().TrimEnd('\n');
        }
#endif
    }
}
